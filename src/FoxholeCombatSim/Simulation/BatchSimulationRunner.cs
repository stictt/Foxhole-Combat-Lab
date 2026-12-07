using FoxholeCombatSim.Domain;

namespace FoxholeCombatSim.Simulation;

public static class BatchSimulationRunner
{
    public static BatchSimulationResult Run(SimpleSimulationStage stage)
    {
        stage.Validate();

        var random = new Random(stage.RandomSeed);
        var firstWeapon = stage.FirstWeaponName is null
            ? null
            : stage.FirstTank.InstalledWeapons.Single(
                item => item.Name == stage.FirstWeaponName);
        var secondWeapon = stage.SecondWeaponName is null
            ? null
            : stage.SecondTank.InstalledWeapons.Single(
                item => item.Name == stage.SecondWeaponName);
        var firstWeapons = ResolveWeapons(
            stage.FirstTank,
            firstWeapon,
            stage.FirstAmmunition,
            stage.UseAllTankWeapons,
            stage.FirstArmouredCombatAmmunitionOnly);
        var secondWeapons = ResolveWeapons(
            stage.SecondTank,
            secondWeapon,
            stage.SecondAmmunition,
            stage.UseAllTankWeapons,
            stage.SecondArmouredCombatAmmunitionOnly);
        var engagementDistance = ResolveEngagementDistance(
            stage.CombatDistanceMetres,
            firstWeapons,
            secondWeapons);
        var firstWins = 0;
        var secondWins = 0;
        var mutualDestructions = 0;
        var timeouts = 0;
        var durationSum = 0d;
        var shotsSum = 0L;
        var penetrationsSum = 0L;
        var firstWinnerHealthSum = 0d;
        var firstWinnerArmourSum = 0d;
        var secondWinnerHealthSum = 0d;
        var secondWinnerArmourSum = 0d;

        for (var iteration = 0; iteration < stage.Iterations; iteration++)
        {
            var angleBonus = stage.AngleBonusRangePercent.Sample(random);
            var duelSeed = random.Next();
            var firstSetup = CreateSetup(
                "first",
                stage.FirstTank,
                firstWeapons,
                stage.FirstInitialHealthPercent,
                stage.FirstInitialArmourPercent);
            var secondSetup = CreateSetup(
                "second",
                stage.SecondTank,
                secondWeapons,
                stage.SecondInitialHealthPercent,
                stage.SecondInitialArmourPercent);
            var duel = TankDuelSimulator.Run(new DuelScenario(
                First: firstSetup,
                Second: secondSetup,
                InitialDistanceMetres: engagementDistance,
                RandomSeed: duelSeed,
                TickSeconds: stage.TickSeconds,
                MaximumDurationSeconds: stage.MaximumDuelDurationSeconds,
                FirstAngleBonusPercent: angleBonus,
                SecondAngleBonusPercent: angleBonus,
                GrantLongerRangeOpeningShot: stage.GrantLongerRangeOpeningShot,
                CaptureTimeline: false,
                EncounterStartDistanceMetres: stage.CombatDistanceMetres));

            durationSum += duel.DurationSeconds;
            shotsSum += duel.TotalShotsFired;
            penetrationsSum += duel.TotalPenetrations;

            switch (duel.Outcome)
            {
                case DuelOutcome.FirstParticipantWon:
                    firstWins++;
                    firstWinnerHealthSum += duel.First.Vehicle.Health;
                    firstWinnerArmourSum += duel.First.Vehicle.Armour;
                    break;
                case DuelOutcome.SecondParticipantWon:
                    secondWins++;
                    secondWinnerHealthSum += duel.Second.Vehicle.Health;
                    secondWinnerArmourSum += duel.Second.Vehicle.Armour;
                    break;
                case DuelOutcome.MutualDestruction:
                    mutualDestructions++;
                    break;
                case DuelOutcome.Timeout:
                    timeouts++;
                    break;
                default:
                    throw new ArgumentOutOfRangeException();
            }
        }

        return new BatchSimulationResult(
            stage,
            firstWins,
            secondWins,
            mutualDestructions,
            timeouts,
            durationSum / stage.Iterations,
            (double)shotsSum / stage.Iterations,
            (double)penetrationsSum / stage.Iterations,
            firstWins == 0 ? 0 : firstWinnerHealthSum / firstWins,
            firstWins == 0 ? 0 : firstWinnerArmourSum / firstWins,
            secondWins == 0 ? 0 : secondWinnerHealthSum / secondWins,
            secondWins == 0 ? 0 : secondWinnerArmourSum / secondWins);
    }

    /// <summary>
    /// The distance control represents the start of the encounter. After the
    /// optional free range-advantage shot, a shorter-ranged armed participant
    /// is allowed to close just far enough to use its longest available
    /// weapon. This preserves the original one-free-shot abstraction without
    /// producing a permanent stalemate a few metres outside weapon range.
    /// </summary>
    private static double ResolveEngagementDistance(
        double initialDistanceMetres,
        IReadOnlyList<DuelWeaponSetup> firstWeapons,
        IReadOnlyList<DuelWeaponSetup> secondWeapons)
    {
        var firstMaximumRange = MaximumWeaponRange(firstWeapons);
        var secondMaximumRange = MaximumWeaponRange(secondWeapons);

        var limitingRange = (firstMaximumRange, secondMaximumRange) switch
        {
            (not null, not null) =>
                Math.Min(firstMaximumRange.Value, secondMaximumRange.Value),
            (not null, null) => firstMaximumRange.Value,
            (null, not null) => secondMaximumRange.Value,
            _ => initialDistanceMetres
        };

        return Math.Min(initialDistanceMetres, limitingRange);
    }

    private static double? MaximumWeaponRange(
        IReadOnlyList<DuelWeaponSetup> weapons) =>
        weapons.Count == 0
            ? null
            : weapons.Max(item => item.Weapon.MaximumRangeMetres);

    private static DuelParticipantSetup CreateSetup(
        string id,
        IArmouredCombatVehicleProfile tank,
        IReadOnlyList<DuelWeaponSetup> weapons,
        double healthPercent,
        double armourPercent) =>
        new(
            Id: id,
            Tank: tank,
            Weapons: weapons,
            ApproachSpeedMetresPerSecond: 0,
            InitialVehicleState: new VehicleCombatState(
                Health: tank.Durability.MaximumHealth * healthPercent / 100,
                Armour: tank.Durability.MaximumArmour * armourPercent / 100));

    private static IReadOnlyList<DuelWeaponSetup> ResolveWeapons(
        IArmouredCombatVehicleProfile tank,
        WeaponProfile? selectedWeapon,
        AmmoProfile? selectedAmmunition,
        bool useAllTankWeapons,
        bool armouredCombatAmmunitionOnly)
    {
        if (!useAllTankWeapons)
        {
            ArgumentNullException.ThrowIfNull(selectedWeapon);
            ArgumentNullException.ThrowIfNull(selectedAmmunition);

            if (armouredCombatAmmunitionOnly &&
                !selectedAmmunition.IsArmouredCombatAmmunition)
            {
                return [];
            }

            return
            [
                DuelWeaponSetup.FullyLoaded(
                    selectedWeapon,
                    selectedAmmunition)
            ];
        }

        return tank.InstalledWeapons
            .Select(weapon => new
            {
                Weapon = weapon,
                Ammunition = weapon == selectedWeapon &&
                             selectedAmmunition is not null &&
                             (!armouredCombatAmmunitionOnly ||
                              selectedAmmunition.IsArmouredCombatAmmunition)
                    ? selectedAmmunition
                    : weapon.CompatibleAmmunition.FirstOrDefault(ammunition =>
                        !armouredCombatAmmunitionOnly ||
                        ammunition.IsArmouredCombatAmmunition)
            })
            .Where(item => item.Ammunition is not null)
            .Select(item => DuelWeaponSetup.FullyLoaded(
                item.Weapon,
                item.Ammunition!))
            .ToArray();
    }
}
