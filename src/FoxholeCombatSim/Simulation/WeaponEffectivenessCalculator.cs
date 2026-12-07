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

public sealed record ShotEstimate(double ToDisable, double ToDestroy);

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
        ICombatTargetProfile target,
        VehicleCombatState initialState,
        WeaponProfile weapon,
        AmmoProfile ammunition,
        ShotContext shot)
    {
        ArgumentNullException.ThrowIfNull(target);
        ArgumentNullException.ThrowIfNull(weapon);
        ArgumentNullException.ThrowIfNull(ammunition);
        if (target.HasUnquantifiedTankArmour && ammunition.RequiresTankArmourPenetration)
        {
            throw new NotSupportedException("The target's Tank Armour is not quantified.");
        }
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
        ValidateState(initialState, target);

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

        var estimate = Estimate(target, initialState, ammunition, shot, weapon.DamageMultiplier, weapon);
        return new WeaponEffectivenessResult(
            IsInRange: true,
            SustainedRoundsPerMinute: roundsPerMinute,
            RawDamagePerMinute: rawDamage * roundsPerMinute,
            ExpectedDamagePerMinute: expectedDamagePerMinute,
            ExpectedShotsToDisable: estimate.Shots.ToDisable,
            ExpectedShotsToDestroy: estimate.Shots.ToDestroy,
            ExpectedTimeToDisableSeconds: estimate.DisableTime,
            ExpectedTimeToDestroySeconds: estimate.DestroyTime);
    }

    public static ShotEstimate EstimateShots(
        ICombatTargetProfile target, VehicleCombatState initialState, AmmoProfile ammunition,
        ShotContext shot, double damageMultiplier = 1)
    {
        ValidateState(initialState, target);
        if (target.HasUnquantifiedTankArmour && ammunition.RequiresTankArmourPenetration)
            return new(double.PositiveInfinity, double.PositiveInfinity);
        return Estimate(target, initialState, ammunition, shot, damageMultiplier, null).Shots;
    }

    private static (ShotEstimate Shots, double DisableTime, double DestroyTime) Estimate(
        ICombatTargetProfile target, VehicleCombatState initialState, AmmoProfile ammunition,
        ShotContext shot, double damageMultiplier, WeaponProfile? weapon)
    {
        var rawDamage = ammunition.AverageRawDamage * damageMultiplier;
        var state = initialState;
        var expectedShots = 0d;
        var timing = weapon is { MagazineCapacity: > 1, ReloadSeconds: > 0 }
            ? new ReloadDistribution(weapon.MagazineCapacity, weapon.ReloadIsPerRound) : null;
        var shotsToDisable = state.Health < target.DisabledBelowHealth ? 0d : double.PositiveInfinity;
        var disableTime = shotsToDisable;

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

            var hit = ArmourWearCalculator.ApplyResolvedHit(
                target,
                state,
                ammunition,
                rawDamage,
                penetrated: true);
            if (hit.HealthDamageApplied <= 0) break;
            expectedShots += 1 / probability;
            timing?.AddPenetration(probability);
            state = hit.StateAfter;

            if (double.IsPositiveInfinity(shotsToDisable) &&
                state.Health < target.DisabledBelowHealth)
            {
                shotsToDisable = expectedShots;
                disableTime = TimeForImpact();
            }
        }

        return (new(shotsToDisable, state.Health <= 0 ? expectedShots : double.PositiveInfinity),
            disableTime, state.Health <= 0 ? TimeForImpact() : double.PositiveInfinity);

        double TimeForImpact()
        {
            if (expectedShots == 0 || weapon is null) return 0;
            var intervals = expectedShots - 1;
            var reloads = timing?.ExpectedReloads(expectedShots) ?? intervals;
            return intervals * weapon.FiringCycleSeconds + reloads * weapon.ReloadSeconds
                + ammunition.ImpactDelaySeconds;
        }
    }

    // Shot count for each successful hit has a geometric distribution. Track
    // just the part needed for reloads, not an unbounded total-shot count.
    private sealed class ReloadDistribution
    {
        private readonly bool _perRound;
        private double[] _current;
        private double[] _next;

        public ReloadDistribution(int capacity, bool perRound)
        {
            _perRound = perRound;
            _current = new double[capacity];
            _next = new double[capacity];
            _current[perRound ? 0 : capacity - 1] = 1;
        }

        public void AddPenetration(double probability)
        {
            var size = _current.Length;
            var miss = 1 - probability;
            if (_perRound)
            {
                // Probability that total shots are still below initial capacity.
                for (var n = 1; n < size; n++)
                    _next[n] = probability * _current[n - 1] + miss * _next[n - 1];
            }
            else
            {
                // Distribution of (total shots - 1) modulo magazine capacity.
                var weight = 1d;
                var normalizer = 0d;
                var wrapped = 0d;
                for (var i = 0; i < size; i++)
                {
                    wrapped += weight * _current[size - 1 - i];
                    normalizer += weight;
                    weight *= miss;
                }
                _next[0] = wrapped / normalizer;
                for (var i = 1; i < size; i++)
                    _next[i] = miss * _next[i - 1] + probability * _current[i - 1];
            }
            (_current, _next) = (_next, _current);
            if (_perRound) _next[0] = 0;
        }

        public double ExpectedReloads(double expectedShots)
        {
            var size = _current.Length;
            double correction = 0;
            for (var i = 0; i < size; i++)
                correction += _current[i] * (_perRound ? size - i : i);
            return Math.Max(0, _perRound ? expectedShots - size + correction
                : (expectedShots - 1 - correction) / size);
        }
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
        ICombatTargetProfile target,
        VehicleCombatState state,
        AmmoProfile ammunition,
        ShotContext shot)
    {
        if (!ammunition.RequiresTankArmourPenetration || target.TankArmour is not { } armour)
        {
            return 1;
        }

        return PenetrationCalculator.Calculate(
            armour,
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
        ICombatTargetProfile target)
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

        if (state.Armour > (target.TankArmour?.MaximumArmour ?? 0))
        {
            throw new ArgumentOutOfRangeException(
                nameof(state),
                state.Armour,
                "Current Tank Armour cannot exceed maximum Tank Armour.");
        }
    }
}
