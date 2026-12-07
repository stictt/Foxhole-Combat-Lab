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
        PriorityQueue<PendingShot, (double Arrival, long Sequence)>? delayedImpacts = null;
        long nextImpactSequence = 0;
        double? destructionTime = null;

        void EnqueueImpact(PendingShot shot) =>
            (delayedImpacts ??= new()).Enqueue(shot, (shot.TimeSeconds, nextImpactSequence++));

        bool IsRelevant(PendingShot shot) => shot.ShooterIndex == 0 ? !second.IsDestroyed : !first.IsDestroyed;

        if (scenario.GrantLongerRangeOpeningShot)
        {
            var startDistance = scenario.EncounterStartDistanceMetres ?? distance;
            var firstCandidate = FindOpeningWeapon(first, startDistance);
            var secondCandidate = FindOpeningWeapon(second, startDistance);
            var firstRange = firstCandidate?.Reach ?? -1;
            var secondRange = secondCandidate?.Reach ?? -1;
            var openingShooterIndex = firstRange > secondRange + EventTimeTolerance
                ? 0
                : secondRange > firstRange + EventTimeTolerance
                    ? 1
                    : -1;

            if (openingShooterIndex >= 0 &&
                Math.Max(firstRange, secondRange) > distance + EventTimeTolerance)
            {
                var shooter = openingShooterIndex == 0 ? first : second;
                var target = openingShooterIndex == 0 ? second : first;
                var candidate = (openingShooterIndex == 0 ? firstCandidate : secondCandidate)!.Value;
                var angleBonus = openingShooterIndex == 0
                    ? scenario.FirstAngleBonusPercent
                    : scenario.SecondAngleBonusPercent;
                var shot = PrepareShot(shooter, target, openingShooterIndex, candidate.Index,
                    timeSeconds: 0, candidate.Reach, angleBonus, random);
                var weaponStates = shooter.Weapons.ToArray();
                var openingWeapon = shooter.Setup.Weapons[candidate.Index].Weapon;
                weaponStates[candidate.Index] = weaponStates[candidate.Index] with
                {
                    RoundsInMagazine = weaponStates[candidate.Index].RoundsInMagazine - 1,
                    Action = WeaponAction.FiringCooldown,
                    ActionRemainingSeconds = openingWeapon.FiringCycleSeconds
                };
                shooter = shooter with { Weapons = weaponStates };
                DuelShotEvent? openingHit = null;
                if (shot.FiredAtSeconds.HasValue)
                    EnqueueImpact(shot);
                else
                    openingHit = ApplyPendingShot(shot, shooter, target, out target);

                if (openingShooterIndex == 0)
                {
                    first = shooter;
                    second = target;
                    firstShotsFired++;
                    if (openingHit?.Penetrated == true) firstPenetrations++;
                }
                else
                {
                    second = shooter;
                    first = target;
                    secondShotsFired++;
                    if (openingHit?.Penetrated == true) secondPenetrations++;
                }

                if (target.IsDestroyed) destructionTime = 0;
                if (scenario.CaptureTimeline)
                    ticks.Add(new DuelTickSnapshot(0, candidate.Reach, Snapshot(first),
                        Snapshot(second), openingHit is null ? [] : [openingHit]));
            }
        }

        bool CanContinue() => !first.IsDestroyed && !second.IsDestroyed ||
            delayedImpacts is not null && delayedImpacts.UnorderedItems.Any(entry => IsRelevant(entry.Element));
        while (elapsed < scenario.MaximumDurationSeconds && CanContinue())
        {
            var tickDuration = Math.Min(
                scenario.TickSeconds,
                scenario.MaximumDurationSeconds - elapsed);
            if (first.IsDestroyed || second.IsDestroyed)
            {
                var lastRelevantImpact = delayedImpacts!.UnorderedItems
                    .Where(entry => IsRelevant(entry.Element))
                    .Max(entry => entry.Element.TimeSeconds);
                tickDuration = Math.Min(tickDuration, Math.Max(0, lastRelevantImpact - elapsed));
            }
            var firstSpeed = first.IsDisabled
                ? 0
                : first.Setup.ApproachSpeedMetresPerSecond;
            var secondSpeed = second.IsDisabled
                ? 0
                : second.Setup.ApproachSpeedMetresPerSecond;
            var closingSpeed = firstSpeed + secondSpeed;
            var distanceAtTickStart = distance;

            var firstWeaponTicks = first.IsDestroyed || second.IsDestroyed
                ? IdleWeapons(first) : AdvanceWeapons(
                first,
                tickDuration,
                distanceAtTickStart,
                closingSpeed);
            var secondWeaponTicks = first.IsDestroyed || second.IsDestroyed
                ? IdleWeapons(second) : AdvanceWeapons(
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
            var shotIndex = 0;
            while (shotIndex < scheduledShots.Length ||
                   delayedImpacts is not null && delayedImpacts.TryPeek(out var queued, out _) &&
                   queued.TimeSeconds <= elapsed + tickDuration + EventTimeTolerance)
            {
                var nextLaunch = shotIndex < scheduledShots.Length
                    ? elapsed + scheduledShots[shotIndex].OffsetSeconds : double.PositiveInfinity;
                var impactTime = delayedImpacts is not null && delayedImpacts.TryPeek(out var nextImpact, out _)
                    ? nextImpact.TimeSeconds : double.PositiveInfinity;
                var eventTime = Math.Min(nextLaunch, impactTime);
                var firstAliveAtEventStart = !first.IsDestroyed;
                var secondAliveAtEventStart = !second.IsDestroyed;
                var pending = new List<PendingShot>();

                while (delayedImpacts is not null && delayedImpacts.TryPeek(out var arriving, out _) &&
                       arriving.TimeSeconds <= eventTime + EventTimeTolerance)
                {
                    delayedImpacts.Dequeue();
                    if (arriving.ShooterIndex == 0 ? secondAliveAtEventStart : firstAliveAtEventStart)
                        pending.Add(arriving);
                }

                while (shotIndex < scheduledShots.Length &&
                       elapsed + scheduledShots[shotIndex].OffsetSeconds <= eventTime + EventTimeTolerance)
                {
                    var scheduled = scheduledShots[shotIndex++];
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
                    var shot = PrepareShot(
                        shooter,
                        target,
                        scheduled.ShooterIndex,
                        scheduled.WeaponIndex,
                        elapsed + scheduled.OffsetSeconds,
                        shotDistance,
                        angleBonus,
                        random);
                    if (scheduled.ShooterIndex == 0) firstShotsFired++;
                    else secondShotsFired++;
                    if (shot.FiredAtSeconds.HasValue) EnqueueImpact(shot);
                    else pending.Add(shot);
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
                        firstPenetrations += shotEvent.Penetrated ? 1 : 0;
                    }
                    else
                    {
                        first = targetAfterShot;
                        secondPenetrations += shotEvent.Penetrated ? 1 : 0;
                    }

                    shotLog.Add(shotEvent);

                    if (first.IsDestroyed || second.IsDestroyed)
                    {
                        if (destructionTime is null || first.IsDestroyed && second.IsDestroyed)
                            destructionTime = shotEvent.TimeSeconds;
                    }
                }
                if (!CanContinue()) break;
            }

            var elapsedWithinTick = destructionTime is null || CanContinue()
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

            if (!CanContinue())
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
            destructionTime ?? elapsed,
            first,
            second,
            ticks,
            firstShotsFired,
            firstPenetrations,
            secondShotsFired,
            secondPenetrations);
    }

    private static WeaponTickResult[] IdleWeapons(DuelParticipantState participant) =>
        participant.Weapons.Select(state => new WeaponTickResult(state, [])).ToArray();

    private static (int Index, double Reach)? FindOpeningWeapon(
        DuelParticipantState participant, double encounterDistance)
    {
        (int Index, double Reach)? best = null;
        for (var index = 0; index < participant.Weapons.Count; index++)
        {
            var runtime = participant.Weapons[index];
            var setup = participant.Setup.Weapons[index];
            var reach = Math.Min(encounterDistance, setup.Weapon.MaximumRangeMetres);
            if (runtime.Action != WeaponAction.Ready || runtime.RoundsInMagazine == 0 ||
                setup.Ammunition.MaximumRawDamage <= 0 ||
                reach < setup.Weapon.MinimumRangeMetres)
            {
                continue;
            }

            if (best is null || reach > best.Value.Reach + EventTimeTolerance ||
                (Math.Abs(reach - best.Value.Reach) <= EventTimeTolerance &&
                 setup.Weapon.MaximumRangeMetres > participant.Setup.Weapons[best.Value.Index].Weapon.MaximumRangeMetres))
            {
                best = (index, reach);
            }
        }
        return best;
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
            timeSeconds + weaponSetup.Ammunition.ImpactDelaySeconds,
            distanceMetres,
            penetration.FinalChancePercent,
            roll,
            penetrated,
            rawDamage,
            weaponSetup.Ammunition.ImpactDelaySeconds > 0 ? timeSeconds : null);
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
            hit.StateAfter.Armour,
            pendingShot.FiredAtSeconds);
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
        double RawDamage,
        double? FiredAtSeconds);
}
