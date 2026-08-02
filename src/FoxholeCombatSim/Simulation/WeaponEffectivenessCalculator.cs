using FoxholeCombatSim.Domain;

namespace FoxholeCombatSim.Simulation;

public sealed record WeaponEffectivenessResult(
    bool IsInRange,
    double SustainedRoundsPerMinute,
    double RawDamagePerMinute,
    double ExpectedDamagePerMinute,
    double ExpectedShotsToDisable,
    double ExpectedShotsToDestroy,
    double ExpectedTimeToDisableSeconds,
    double ExpectedTimeToDestroySeconds);

/// <summary>
/// Calculates sustained fire and an expected time-to-result estimate.
/// The estimate advances Tank Armour after every expected penetration, so
/// later shots use the increased penetration chance produced by armour wear.
/// Misses and ricochets consume time but do not alter the target state.
/// </summary>
public static class WeaponEffectivenessCalculator
{
    private const int MaximumPenetratingHits = 10_000;

    public static WeaponEffectivenessResult Calculate(
        IArmouredCombatVehicleProfile target,
        VehicleCombatState initialState,
        WeaponProfile weapon,
        AmmoProfile ammunition,
        ShotContext shot)
    {
        ArgumentNullException.ThrowIfNull(target);
        ArgumentNullException.ThrowIfNull(weapon);
        ArgumentNullException.ThrowIfNull(ammunition);
        switch (target)
        {
            case TankProfile tank:
                tank.Validate();
                break;
            case ArmouredFightingVehicleProfile vehicle:
                vehicle.Validate();
                break;
        }
        weapon.Validate();
        ammunition.Validate();
        ValidateState(initialState, target.Durability);

        var inRange =
            shot.DistanceMetres >= weapon.MinimumRangeMetres &&
            shot.DistanceMetres <= weapon.MaximumRangeMetres;
        var roundsPerMinute = SustainedRoundsPerMinute(weapon);
        var rawDamage =
            ammunition.AverageRawDamage *
            weapon.DamageMultiplier;
        var damageAfterResistance = DamageCalculator.AfterResistance(
            rawDamage,
            ammunition,
            target.Resistances);

        if (!inRange)
        {
            return new WeaponEffectivenessResult(
                IsInRange: false,
                SustainedRoundsPerMinute: roundsPerMinute,
                RawDamagePerMinute: rawDamage * roundsPerMinute,
                ExpectedDamagePerMinute: 0,
                ExpectedShotsToDisable: double.PositiveInfinity,
                ExpectedShotsToDestroy: double.PositiveInfinity,
                ExpectedTimeToDisableSeconds: double.PositiveInfinity,
                ExpectedTimeToDestroySeconds: double.PositiveInfinity);
        }

        var currentChance = PenetrationProbability(
            target,
            initialState,
            ammunition,
            shot);
        var expectedDamagePerMinute =
            damageAfterResistance *
            currentChance *
            roundsPerMinute;

        if (damageAfterResistance <= 0 || currentChance <= 0)
        {
            return new WeaponEffectivenessResult(
                IsInRange: true,
                SustainedRoundsPerMinute: roundsPerMinute,
                RawDamagePerMinute: rawDamage * roundsPerMinute,
                ExpectedDamagePerMinute: expectedDamagePerMinute,
                ExpectedShotsToDisable: double.PositiveInfinity,
                ExpectedShotsToDestroy: double.PositiveInfinity,
                ExpectedTimeToDisableSeconds: double.PositiveInfinity,
                ExpectedTimeToDestroySeconds: double.PositiveInfinity);
        }

        var state = initialState;
        var expectedShots = 0d;
        double? shotsToDisable =
            state.Health < target.DisabledBelowHealth
                ? 0
                : null;

        for (var hitIndex = 0;
             hitIndex < MaximumPenetratingHits && state.Health > 0;
             hitIndex++)
        {
            var probability = PenetrationProbability(
                target,
                state,
                ammunition,
                shot);
            if (probability <= 0)
            {
                break;
            }

            expectedShots += 1 / probability;
            var hit = ArmourWearCalculator.ApplyResolvedHit(
                target,
                state,
                ammunition,
                rawDamage,
                penetrated: true);
            state = hit.StateAfter;

            if (shotsToDisable is null &&
                state.Health < target.DisabledBelowHealth)
            {
                shotsToDisable = expectedShots;
            }
        }

        var shotsToDestroy = state.Health <= 0
            ? expectedShots
            : double.PositiveInfinity;
        var disableShots = shotsToDisable ??
            double.PositiveInfinity;

        return new WeaponEffectivenessResult(
            IsInRange: true,
            SustainedRoundsPerMinute: roundsPerMinute,
            RawDamagePerMinute: rawDamage * roundsPerMinute,
            ExpectedDamagePerMinute: expectedDamagePerMinute,
            ExpectedShotsToDisable: disableShots,
            ExpectedShotsToDestroy: shotsToDestroy,
            ExpectedTimeToDisableSeconds: TimeToFireExpectedShots(
                weapon,
                disableShots),
            ExpectedTimeToDestroySeconds: TimeToFireExpectedShots(
                weapon,
                shotsToDestroy));
    }

    public static double SustainedRoundsPerMinute(WeaponProfile weapon)
    {
        ArgumentNullException.ThrowIfNull(weapon);
        weapon.Validate();

        if (weapon.ReloadIsPerRound)
        {
            return 60 /
                (weapon.FiringCycleSeconds + weapon.ReloadSeconds);
        }

        var magazineCycle =
            weapon.MagazineCapacity *
            weapon.FiringCycleSeconds +
            weapon.ReloadSeconds;
        return magazineCycle <= 0
            ? double.PositiveInfinity
            : weapon.MagazineCapacity * 60 / magazineCycle;
    }

    public static double TimeToFireExpectedShots(
        WeaponProfile weapon,
        double expectedShots)
    {
        ArgumentNullException.ThrowIfNull(weapon);
        weapon.Validate();

        if (double.IsPositiveInfinity(expectedShots))
        {
            return double.PositiveInfinity;
        }

        if (expectedShots <= 1)
        {
            return 0;
        }

        var lowerShots = Math.Max(1, (int)Math.Floor(expectedShots));
        var upperShots = Math.Max(1, (int)Math.Ceiling(expectedShots));
        var lowerTime = TimeToFireWholeShots(weapon, lowerShots);
        if (lowerShots == upperShots)
        {
            return lowerTime;
        }

        var upperTime = TimeToFireWholeShots(weapon, upperShots);
        return lowerTime +
            (upperTime - lowerTime) *
            (expectedShots - lowerShots);
    }

    private static double PenetrationProbability(
        IArmouredCombatVehicleProfile target,
        VehicleCombatState state,
        AmmoProfile ammunition,
        ShotContext shot)
    {
        if (!ammunition.RequiresTankArmourPenetration)
        {
            return 1;
        }

        return PenetrationCalculator.Calculate(
            target.Durability,
            state,
            ammunition,
            shot).FinalChancePercent / 100;
    }

    private static double TimeToFireWholeShots(
        WeaponProfile weapon,
        int shots)
    {
        if (shots <= 1)
        {
            return 0;
        }

        var cooldownTime =
            (shots - 1) *
            weapon.FiringCycleSeconds;
        var reloadTime = weapon.ReloadIsPerRound
            ? Math.Max(0, shots - weapon.MagazineCapacity) *
              weapon.ReloadSeconds
            : ((shots - 1) / weapon.MagazineCapacity) *
              weapon.ReloadSeconds;
        return cooldownTime + reloadTime;
    }

    private static void ValidateState(
        VehicleCombatState state,
        ArmouredVehicleProfile target)
    {
        ArgumentOutOfRangeException.ThrowIfNegative(state.Health);
        ArgumentOutOfRangeException.ThrowIfNegative(state.Armour);

        if (state.Health > target.MaximumHealth)
        {
            throw new ArgumentOutOfRangeException(
                nameof(state),
                state.Health,
                "Current health cannot exceed maximum health.");
        }

        if (state.Armour > target.MaximumArmour)
        {
            throw new ArgumentOutOfRangeException(
                nameof(state),
                state.Armour,
                "Current Tank Armour cannot exceed maximum Tank Armour.");
        }
    }
}
