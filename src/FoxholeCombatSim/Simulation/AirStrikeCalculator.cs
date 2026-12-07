using FoxholeCombatSim.Domain;

namespace FoxholeCombatSim.Simulation;

public sealed record AirStrikeResult(
    bool IsInRange,
    double BlastDamageMultiplier,
    double RawDamagePerImpact,
    double DamageAfterResistancePerImpact,
    ResolvedHitResult FirstImpact,
    VehicleCombatState FinalState,
    int? ImpactToDisable,
    int? ImpactToDestroy,
    int? HitsRequiredToDestroy,
    int? HitsRequiredToDisable,
    bool CanTarget,
    double? TimeToDisableSeconds,
    double? TimeToDestroySeconds);

public static class AirStrikeCalculator
{
    /// <summary>
    /// Evaluates a finite payload at a common blast offset. Falloff between
    /// the documented radii is linear in this model; no dispersion, flight
    /// time, reload, or terrain is simulated.
    /// </summary>
    public static AirStrikeResult Calculate(
        AircraftGroundAttack attack,
        ICombatTargetProfile target,
        VehicleCombatState state,
        int payloadSpent,
        double launchDistanceMetres,
        double blastOffsetMetres)
    {
        ArgumentOutOfRangeException.ThrowIfNegativeOrZero(attack.PayloadCapacity);
        ArgumentOutOfRangeException.ThrowIfNegativeOrZero(attack.DamageMultiplier);
        ArgumentOutOfRangeException.ThrowIfNegative(attack.FullDamageRadiusMetres);
        if (!attack.IsDirectFire)
        {
            ArgumentOutOfRangeException.ThrowIfLessThanOrEqual(
                attack.MaximumBlastRadiusMetres, attack.FullDamageRadiusMetres);
        }
        ArgumentOutOfRangeException.ThrowIfLessThan(payloadSpent, 1);
        ArgumentOutOfRangeException.ThrowIfGreaterThan(payloadSpent, attack.PayloadCapacity);
        ArgumentOutOfRangeException.ThrowIfNegative(launchDistanceMetres);
        ArgumentOutOfRangeException.ThrowIfNegative(blastOffsetMetres);
        if (attack.Ammunition.RequiresTankArmourPenetration)
        {
            throw new NotSupportedException("This air-strike model requires a non-deflectable payload.");
        }

        var inRange = attack.MaximumRangeMetres is not { } maxRange ||
            launchDistanceMetres <= maxRange;
        var canTarget = !attack.NavalTargetsOnly || target is SmallShipProfile;
        var multiplier = !inRange || !canTarget ? 0 : attack.IsDirectFire ? 1 :
            Math.Clamp(
                (attack.MaximumBlastRadiusMetres - blastOffsetMetres) /
                (attack.MaximumBlastRadiusMetres - attack.FullDamageRadiusMetres), 0, 1);
        var rawDamage = attack.Ammunition.AverageRawDamage * attack.DamageMultiplier * multiplier;
        var firstImpact = ArmourWearCalculator.ApplyResolvedHit(
            target, state, attack.Ammunition, rawDamage, penetrated: true);
        var final = firstImpact.StateBefore;
        int? impactToDisable = final.Health < target.DisabledBelowHealth ? 0 : null;
        int? impactToDestroy = final.Health == 0 ? 0 : null;
        for (var impact = 1; impact <= payloadSpent && final.Health > 0 &&
            firstImpact.DamageAfterResistance > 0; impact++)
        {
            var hit = impact == 1
                ? firstImpact
                : ArmourWearCalculator.ApplyResolvedHit(
                    target, final, attack.Ammunition, rawDamage, penetrated: true);
            final = hit.StateAfter;
            if (final.Health < target.DisabledBelowHealth)
            {
                impactToDisable ??= impact;
            }
            if (final.Health == 0)
            {
                impactToDestroy = impact;
            }
        }

        var initialHealth = firstImpact.StateBefore.Health;
        var damage = firstImpact.DamageAfterResistance;
        int? hitsToDestroy = initialHealth == 0 ? 0
            : damage > 0 ? ToHitCount(Math.Ceiling(initialHealth / damage)) : null;
        int? hitsToDisable = initialHealth < target.DisabledBelowHealth ? 0
            : damage > 0 && target.DisabledBelowHealth > 0
                ? ToHitCount(Math.Floor((initialHealth - target.DisabledBelowHealth) / damage) + 1) : null;
        return new AirStrikeResult(inRange, multiplier, rawDamage,
            firstImpact.DamageAfterResistance, firstImpact, final,
            impactToDisable, impactToDestroy, hitsToDestroy, hitsToDisable, canTarget,
            TimeToImpact(impactToDisable, attack), TimeToImpact(impactToDestroy, attack));
    }

    private static double? TimeToImpact(int? impact, AircraftGroundAttack attack) =>
        impact switch { 0 => 0, int count when attack.ShotIntervalSeconds is double interval
            => (count - 1) * interval, _ => null };

    private static int? ToHitCount(double count) => count <= int.MaxValue ? (int)count : null;
}
