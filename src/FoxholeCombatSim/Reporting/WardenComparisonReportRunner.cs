using FoxholeCombatSim.Domain;
using FoxholeCombatSim.Simulation;

namespace FoxholeCombatSim.Reporting;

public static class WardenComparisonReportRunner
{
    public static IReadOnlyList<TankComparisonReportRow> Run(
        TankCombatLoadout warden,
        IReadOnlyList<TankCombatLoadout> colonials,
        IReadOnlyList<ArmourComparisonVariant> variants,
        int iterations = 10_000,
        double distanceMetres = 30,
        DoubleRange? angleBonusRangePercent = null,
        bool grantLongerRangeOpeningShot = true,
        double tickSeconds = 1,
        double maximumDuelDurationSeconds = 300,
        int baseRandomSeed = 26_072_026)
    {
        ArgumentNullException.ThrowIfNull(warden);
        ArgumentNullException.ThrowIfNull(colonials);
        ArgumentNullException.ThrowIfNull(variants);
        ArgumentOutOfRangeException.ThrowIfNegativeOrZero(iterations);
        ArgumentOutOfRangeException.ThrowIfNegative(distanceMetres);
        ArgumentOutOfRangeException.ThrowIfNegativeOrZero(tickSeconds);
        ArgumentOutOfRangeException.ThrowIfNegativeOrZero(maximumDuelDurationSeconds);

        warden.Validate();
        if (warden.Tank.Faction != Faction.Warden)
        {
            throw new ArgumentException(
                $"{warden.Tank.Name} is not a Warden tank.",
                nameof(warden));
        }

        if (colonials.Count == 0)
        {
            throw new ArgumentException(
                "At least one Colonial loadout is required.",
                nameof(colonials));
        }

        if (variants.Count == 0)
        {
            throw new ArgumentException(
                "At least one armour variant is required.",
                nameof(variants));
        }

        var angleRange = angleBonusRangePercent ?? new DoubleRange(0, 5);
        angleRange.Validate(nameof(angleBonusRangePercent));
        var rows = new List<TankComparisonReportRow>(
            colonials.Count * variants.Count);

        for (var colonialIndex = 0; colonialIndex < colonials.Count; colonialIndex++)
        {
            var colonial = colonials[colonialIndex];
            colonial.Validate();
            if (colonial.Tank.Faction != Faction.Colonial)
            {
                throw new ArgumentException(
                    $"{colonial.Tank.Name} is not a Colonial tank.",
                    nameof(colonials));
            }

            for (var variantIndex = 0; variantIndex < variants.Count; variantIndex++)
            {
                var variant = variants[variantIndex];
                variant.Validate();
                var stage = new SimpleSimulationStage
                {
                    Name = variant.Name,
                    FirstTank = warden.Tank,
                    FirstWeaponName = warden.Weapon!.Name,
                    FirstAmmunition = warden.Ammunition,
                    SecondTank = colonial.Tank,
                    SecondWeaponName = colonial.Weapon!.Name,
                    SecondAmmunition = colonial.Ammunition,
                    CombatDistanceMetres = distanceMetres,
                    FirstInitialHealthPercent = 100,
                    FirstInitialArmourPercent = variant.WardenArmourPercent,
                    SecondInitialHealthPercent = 100,
                    SecondInitialArmourPercent = variant.ColonialArmourPercent,
                    UseAllTankWeapons = true,
                    AngleBonusRangePercent = angleRange,
                    GrantLongerRangeOpeningShot = grantLongerRangeOpeningShot,
                    Iterations = iterations,
                    RandomSeed =
                        baseRandomSeed +
                        colonialIndex * variants.Count +
                        variantIndex,
                    TickSeconds = tickSeconds,
                    MaximumDuelDurationSeconds = maximumDuelDurationSeconds
                };

                rows.Add(new TankComparisonReportRow(
                    variant,
                    warden,
                    colonial,
                    BatchSimulationRunner.Run(stage)));
            }
        }

        return rows;
    }
}
