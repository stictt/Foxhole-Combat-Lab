using FoxholeCombatSim.Domain;

namespace FoxholeCombatSim.Simulation;

public static class BatchSimulationRunner
{
    public static BatchSimulationResult Run(SimpleSimulationStage stage)
    {
        stage.Validate();

        var random = new Random(stage.RandomSeed);
        var firstWeapon = stage.FirstTank.Weapons
            .Single(item => item.Name == stage.FirstWeaponName);
        var secondWeapon = stage.SecondTank.Weapons
            .Single(item => item.Name == stage.SecondWeaponName);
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
                InitialDistanceMetres: stage.CombatDistanceMetres,
                RandomSeed: duelSeed,
                TickSeconds: stage.TickSeconds,
                MaximumDurationSeconds: stage.MaximumDuelDurationSeconds,
                FirstAngleBonusPercent: angleBonus,
                SecondAngleBonusPercent: angleBonus,
                GrantLongerRangeOpeningShot: stage.GrantLongerRangeOpeningShot,
                CaptureTimeline: false));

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

    private static DuelParticipantSetup CreateSetup(
        string id,
        TankProfile tank,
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
        TankProfile tank,
        WeaponProfile selectedWeapon,
        AmmoProfile selectedAmmunition,
        bool useAllTankWeapons,
        bool armouredCombatAmmunitionOnly)
    {
        if (!useAllTankWeapons)
        {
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

        return tank.Weapons
            .Select(weapon => new
            {
                Weapon = weapon,
                Ammunition = weapon == selectedWeapon &&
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
