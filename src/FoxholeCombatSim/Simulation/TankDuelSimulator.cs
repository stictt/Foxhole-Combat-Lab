using FoxholeCombatSim.Domain;

namespace FoxholeCombatSim.Simulation;

public static class TankDuelSimulator
{
    private const double EventTimeTolerance = 0.000000001;

    public static DuelResult Run(DuelScenario scenario)
    {
        scenario.Validate();

        var random = new Random(scenario.RandomSeed);
        var first = new DuelParticipantState(
            scenario.First,
            scenario.First.InitialVehicleState,
            scenario.First.Weapons.Select(item => item.InitialState).ToArray());
        var second = new DuelParticipantState(
            scenario.Second,
            scenario.Second.InitialVehicleState,
            scenario.Second.Weapons.Select(item => item.InitialState).ToArray());
        var distance = scenario.InitialDistanceMetres;
        var elapsed = 0d;
        var ticks = new List<DuelTickSnapshot>();
        var firstShotsFired = 0;
        var firstPenetrations = 0;
        var secondShotsFired = 0;
        var secondPenetrations = 0;

        if (scenario.GrantLongerRangeOpeningShot)
        {
            var firstRange = first.Setup.Weapons.Count == 0
                ? 0
                : first.Setup.Weapons[0].Weapon.MaximumRangeMetres;
            var secondRange = second.Setup.Weapons.Count == 0
                ? 0
                : second.Setup.Weapons[0].Weapon.MaximumRangeMetres;
            var openingShooterIndex = firstRange > secondRange
                ? 0
                : secondRange > firstRange
                    ? 1
                    : -1;

            if (openingShooterIndex >= 0)
            {
                var shooter = openingShooterIndex == 0 ? first : second;
                var target = openingShooterIndex == 0 ? second : first;
                var openingDistance =
                    shooter.Setup.Weapons[0].Weapon.MaximumRangeMetres;
                var openingWeaponIndexes =
                    shooter.Weapons.Count > 0 &&
                    shooter.Weapons[0].Action == WeaponAction.Ready &&
                    shooter.Weapons[0].RoundsInMagazine > 0
                        ? new[] { 0 }
                        : [];

                if (openingWeaponIndexes.Length > 0)
                {
                    var angleBonus = openingShooterIndex == 0
                        ? scenario.FirstAngleBonusPercent
                        : scenario.SecondAngleBonusPercent;
                    var pendingShots = openingWeaponIndexes
                        .Select(weaponIndex => PrepareShot(
                            shooter,
                            target,
                            openingShooterIndex,
                            weaponIndex,
                            timeSeconds: 0,
                            openingDistance,
                            angleBonus,
                            random))
                        .ToArray();
                    var weaponStates = shooter.Weapons.ToArray();

                    foreach (var weaponIndex in openingWeaponIndexes)
                    {
                        var weapon = shooter.Setup.Weapons[weaponIndex].Weapon;
                        weaponStates[weaponIndex] = weaponStates[weaponIndex] with
                        {
                            RoundsInMagazine =
                                weaponStates[weaponIndex].RoundsInMagazine - 1,
                            Action = WeaponAction.FiringCooldown,
                            ActionRemainingSeconds = weapon.FiringCycleSeconds
                        };
                    }

                    shooter = shooter with { Weapons = weaponStates };
                    var openingShots = new List<DuelShotEvent>(pendingShots.Length);
                    var targetAfterShots = target;

                    foreach (var pendingShot in pendingShots)
                    {
                        var openingShot = ApplyPendingShot(
                            pendingShot,
                            shooter,
                            targetAfterShots,
                            out targetAfterShots);
                        openingShots.Add(openingShot);
                    }

                    if (openingShooterIndex == 0)
                    {
                        first = shooter;
                        second = targetAfterShots;
                        firstShotsFired += openingShots.Count;
                        firstPenetrations += openingShots.Count(
                            shot => shot.Penetrated);
                    }
                    else
                    {
                        second = shooter;
                        first = targetAfterShots;
                        secondShotsFired += openingShots.Count;
                        secondPenetrations += openingShots.Count(
                            shot => shot.Penetrated);
                    }

                    if (scenario.CaptureTimeline)
                    {
                        ticks.Add(new DuelTickSnapshot(
                            TimeSeconds: 0,
                            DistanceMetres: openingDistance,
                            First: Snapshot(first),
                            Second: Snapshot(second),
                            Shots: openingShots));
                    }
                }
            }
        }

        while (elapsed < scenario.MaximumDurationSeconds &&
               !first.IsDestroyed &&
               !second.IsDestroyed)
        {
            var tickDuration = Math.Min(
                scenario.TickSeconds,
                scenario.MaximumDurationSeconds - elapsed);
            var firstSpeed = first.IsDisabled
                ? 0
                : first.Setup.ApproachSpeedMetresPerSecond;
            var secondSpeed = second.IsDisabled
                ? 0
                : second.Setup.ApproachSpeedMetresPerSecond;
            var closingSpeed = firstSpeed + secondSpeed;
            var distanceAtTickStart = distance;

            var firstWeaponTicks = AdvanceWeapons(
                first,
                tickDuration,
                distanceAtTickStart,
                closingSpeed);
            var secondWeaponTicks = AdvanceWeapons(
                second,
                tickDuration,
                distanceAtTickStart,
                closingSpeed);

            first = first with
            {
                Weapons = firstWeaponTicks.Select(item => item.State).ToArray()
            };
            second = second with
            {
                Weapons = secondWeaponTicks.Select(item => item.State).ToArray()
            };

            var scheduledShots = firstWeaponTicks
                .SelectMany((tick, weaponIndex) => tick.Shots.Select(
                    item => new ScheduledShot(
                        0,
                        weaponIndex,
                        item.OffsetSeconds)))
                .Concat(secondWeaponTicks.SelectMany(
                    (tick, weaponIndex) => tick.Shots.Select(
                        item => new ScheduledShot(
                            1,
                            weaponIndex,
                            item.OffsetSeconds))))
                .OrderBy(item => item.OffsetSeconds)
                .ThenBy(item => item.ShooterIndex)
                .ThenBy(item => item.WeaponIndex)
                .ToArray();
            var shotLog = new List<DuelShotEvent>();
            double? destructionTime = null;

            foreach (var group in scheduledShots.GroupBy(
                         item => item.OffsetSeconds,
                         new ApproximateDoubleComparer(EventTimeTolerance)))
            {
                var firstAliveAtEventStart = !first.IsDestroyed;
                var secondAliveAtEventStart = !second.IsDestroyed;
                var pending = new List<PendingShot>();

                foreach (var scheduled in group)
                {
                    var shooterAlive = scheduled.ShooterIndex == 0
                        ? firstAliveAtEventStart
                        : secondAliveAtEventStart;
                    var targetAlive = scheduled.ShooterIndex == 0
                        ? secondAliveAtEventStart
                        : firstAliveAtEventStart;

                    if (!shooterAlive || !targetAlive)
                    {
                        continue;
                    }

                    var shooter = scheduled.ShooterIndex == 0 ? first : second;
                    var target = scheduled.ShooterIndex == 0 ? second : first;
                    var angleBonus = scheduled.ShooterIndex == 0
                        ? scenario.FirstAngleBonusPercent
                        : scenario.SecondAngleBonusPercent;
                    var shotDistance = Math.Max(
                        0,
                        distanceAtTickStart - closingSpeed * scheduled.OffsetSeconds);
                    pending.Add(PrepareShot(
                        shooter,
                        target,
                        scheduled.ShooterIndex,
                        scheduled.WeaponIndex,
                        elapsed + scheduled.OffsetSeconds,
                        shotDistance,
                        angleBonus,
                        random));
                }

                foreach (var pendingShot in pending)
                {
                    var shooter = pendingShot.ShooterIndex == 0 ? first : second;
                    var target = pendingShot.ShooterIndex == 0 ? second : first;
                    var shotEvent = ApplyPendingShot(
                        pendingShot,
                        shooter,
                        target,
                        out var targetAfterShot);

                    if (pendingShot.ShooterIndex == 0)
                    {
                        second = targetAfterShot;
                        firstShotsFired++;
                        firstPenetrations += shotEvent.Penetrated ? 1 : 0;
                    }
                    else
                    {
                        first = targetAfterShot;
                        secondShotsFired++;
                        secondPenetrations += shotEvent.Penetrated ? 1 : 0;
                    }

                    shotLog.Add(shotEvent);

                    if ((first.IsDestroyed || second.IsDestroyed) &&
                        destructionTime is null)
                    {
                        destructionTime = shotEvent.TimeSeconds;
                    }
                }
            }

            var elapsedWithinTick = destructionTime is null
                ? tickDuration
                : Math.Clamp(destructionTime.Value - elapsed, 0, tickDuration);
            distance = Math.Max(
                0,
                distanceAtTickStart - closingSpeed * elapsedWithinTick);
            elapsed += elapsedWithinTick;

            if (scenario.CaptureTimeline)
            {
                ticks.Add(new DuelTickSnapshot(
                    elapsed,
                    distance,
                    Snapshot(first),
                    Snapshot(second),
                    shotLog));
            }

            if (destructionTime is not null)
            {
                break;
            }
        }

        var outcome = GetOutcome(first, second);
        var winner = outcome switch
        {
            DuelOutcome.FirstParticipantWon => first.Setup.Id,
            DuelOutcome.SecondParticipantWon => second.Setup.Id,
            _ => null
        };

        return new DuelResult(
            outcome,
            winner,
            elapsed,
            first,
            second,
            ticks,
            firstShotsFired,
            firstPenetrations,
            secondShotsFired,
            secondPenetrations);
    }

    private static PendingShot PrepareShot(
        DuelParticipantState shooter,
        DuelParticipantState target,
        int shooterIndex,
        int weaponIndex,
        double timeSeconds,
        double distanceMetres,
        double angleBonusPercent,
        Random random)
    {
        var weaponSetup = shooter.Setup.Weapons[weaponIndex];
        var penetration = PenetrationCalculator.Calculate(
            target.Setup.Tank.Durability,
            target.Vehicle,
            weaponSetup.Ammunition,
            new ShotContext(distanceMetres, angleBonusPercent));
        var roll = random.NextDouble() * 100;
        var penetrated =
            !weaponSetup.Ammunition.RequiresTankArmourPenetration ||
            roll < penetration.FinalChancePercent;
        var rawDamage =
            RollDamage(weaponSetup.Ammunition, random) *
            weaponSetup.Weapon.DamageMultiplier;

        return new PendingShot(
            shooterIndex,
            weaponIndex,
            weaponSetup,
            timeSeconds,
            distanceMetres,
            penetration.FinalChancePercent,
            roll,
            penetrated,
            rawDamage);
    }

    private static DuelShotEvent ApplyPendingShot(
        PendingShot pendingShot,
        DuelParticipantState shooter,
        DuelParticipantState target,
        out DuelParticipantState targetAfterShot)
    {
        var hit = ArmourWearCalculator.ApplyResolvedHit(
            target.Setup.Tank,
            target.Vehicle,
            pendingShot.WeaponSetup.Ammunition,
            pendingShot.RawDamage,
            pendingShot.Penetrated);
        targetAfterShot = target with { Vehicle = hit.StateAfter };

        return new DuelShotEvent(
            pendingShot.TimeSeconds,
            shooter.Setup.Id,
            target.Setup.Id,
            pendingShot.WeaponSetup.Weapon.Name,
            pendingShot.WeaponSetup.Ammunition.Name,
            pendingShot.DistanceMetres,
            pendingShot.PenetrationChancePercent,
            pendingShot.PenetrationRollPercent,
            pendingShot.Penetrated,
            pendingShot.RawDamage,
            hit.HealthDamageApplied,
            hit.ArmourDamageApplied,
            hit.StateAfter.Health,
            hit.StateAfter.Armour);
    }

    private static IReadOnlyList<WeaponTickResult> AdvanceWeapons(
        DuelParticipantState participant,
        double tickDuration,
        double distanceAtTickStart,
        double closingSpeed)
    {
        var results = new WeaponTickResult[participant.Setup.Weapons.Count];

        for (var weaponIndex = 0;
             weaponIndex < participant.Setup.Weapons.Count;
             weaponIndex++)
        {
            var weapon = participant.Setup.Weapons[weaponIndex].Weapon;
            results[weaponIndex] = AdvanceWeaponWithinRangeBand(
                weapon,
                participant.Weapons[weaponIndex],
                tickDuration,
                distanceAtTickStart,
                closingSpeed);
        }

        return results;
    }

    private static WeaponTickResult AdvanceWeaponWithinRangeBand(
        WeaponProfile weapon,
        WeaponRuntimeState state,
        double tickDuration,
        double distanceAtTickStart,
        double closingSpeed)
    {
        var boundaries = new List<double> { 0, tickDuration };

        if (closingSpeed > 0)
        {
            AddCrossingBoundary(weapon.MaximumRangeMetres);
            AddCrossingBoundary(weapon.MinimumRangeMetres);
        }

        boundaries.Sort();
        var currentState = state;
        var events = new List<WeaponTimelineEvent>();

        for (var index = 0; index < boundaries.Count - 1; index++)
        {
            var segmentStart = boundaries[index];
            var segmentEnd = boundaries[index + 1];
            var segmentDuration = segmentEnd - segmentStart;
            if (segmentDuration <= EventTimeTolerance)
            {
                continue;
            }

            var midpoint = (segmentStart + segmentEnd) / 2;
            var midpointDistance = Math.Max(
                0,
                distanceAtTickStart - closingSpeed * midpoint);
            var isWithinRange =
                midpointDistance >= weapon.MinimumRangeMetres &&
                midpointDistance <= weapon.MaximumRangeMetres;
            var segment = MagazineWeaponController.Advance(
                weapon,
                currentState,
                segmentDuration,
                shouldFire: isWithinRange);
            events.AddRange(segment.Events.Select(item => item with
            {
                OffsetSeconds = item.OffsetSeconds + segmentStart
            }));
            currentState = segment.State;
        }

        return new WeaponTickResult(currentState, events);

        void AddCrossingBoundary(double range)
        {
            var crossing = (distanceAtTickStart - range) / closingSpeed;
            if (crossing > EventTimeTolerance &&
                crossing < tickDuration - EventTimeTolerance)
            {
                boundaries.Add(crossing);
            }
        }
    }

    private static double RollDamage(AmmoProfile ammunition, Random random)
    {
        if (ammunition.MinimumRawDamage == ammunition.MaximumRawDamage)
        {
            return ammunition.MinimumRawDamage;
        }

        return ammunition.MinimumRawDamage +
               random.NextDouble() *
               (ammunition.MaximumRawDamage - ammunition.MinimumRawDamage);
    }

    private static DuelParticipantSnapshot Snapshot(DuelParticipantState participant) =>
        new(
            participant.Setup.Id,
            participant.Vehicle.Health,
            participant.Vehicle.Armour,
            participant.IsDisabled,
            participant.IsDestroyed,
            participant.Weapons);

    private static DuelOutcome GetOutcome(
        DuelParticipantState first,
        DuelParticipantState second)
    {
        if (first.IsDestroyed && second.IsDestroyed)
        {
            return DuelOutcome.MutualDestruction;
        }

        if (second.IsDestroyed)
        {
            return DuelOutcome.FirstParticipantWon;
        }

        if (first.IsDestroyed)
        {
            return DuelOutcome.SecondParticipantWon;
        }

        return DuelOutcome.Timeout;
    }

    private sealed record ScheduledShot(
        int ShooterIndex,
        int WeaponIndex,
        double OffsetSeconds);

    private sealed record PendingShot(
        int ShooterIndex,
        int WeaponIndex,
        DuelWeaponSetup WeaponSetup,
        double TimeSeconds,
        double DistanceMetres,
        double PenetrationChancePercent,
        double PenetrationRollPercent,
        bool Penetrated,
        double RawDamage);

    private sealed class ApproximateDoubleComparer(double tolerance) : IEqualityComparer<double>
    {
        public bool Equals(double x, double y) => Math.Abs(x - y) <= tolerance;

        public int GetHashCode(double value) => 0;
    }
}
