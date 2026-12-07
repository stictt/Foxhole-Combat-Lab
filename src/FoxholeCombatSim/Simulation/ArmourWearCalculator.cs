using FoxholeCombatSim.Domain;

namespace FoxholeCombatSim.Simulation;

/// <summary>
/// Applies an already resolved hit to health and Tank Armour.
/// Penetration probability and random rolls are intentionally handled elsewhere.
/// </summary>
public static class ArmourWearCalculator
{
    public static ResolvedHitResult ApplyResolvedHit(
        ICombatTargetProfile target,
        VehicleCombatState state,
        AmmoProfile ammunition,
        double rawDamage,
        bool penetrated)
    {
        ArgumentNullException.ThrowIfNull(target);
        switch (target)
        {
            case TankProfile tank:
                tank.Validate();
                break;
            case ArmouredFightingVehicleProfile vehicle:
                vehicle.Validate();
                break;
        }
        ammunition.Validate();
        ArgumentOutOfRangeException.ThrowIfNegative(rawDamage);

        var healthBefore = Math.Clamp(
            state.Health,
            0,
            target.MaximumHealth);
        var armourBefore = Math.Clamp(
            state.Armour,
            0,
            target.TankArmour?.MaximumArmour ?? 0);
        var stateBefore = new VehicleCombatState(healthBefore, armourBefore);

        var damageWasApplied =
            !ammunition.RequiresTankArmourPenetration || penetrated ||
            (!target.HasTankArmour && !target.HasUnquantifiedTankArmour);

        if (!damageWasApplied)
        {
            return new ResolvedHitResult(
                Penetrated: false,
                DamageWasApplied: false,
                RawDamage: rawDamage,
                DamageAfterResistance: 0,
                HealthDamageApplied: 0,
                ArmourDamageApplied: 0,
                StateBefore: stateBefore,
                StateAfter: stateBefore);
        }

        var damageAfterResistance = DamageCalculator.AfterResistance(
            rawDamage,
            ammunition,
            target.Resistances);
        var healthAfter = Math.Max(0, healthBefore - damageAfterResistance);

        var requestedArmourDamage = ammunition.DegradesTankArmour
            ? damageAfterResistance * ammunition.ArmourDamageMultiplier
            : 0;
        var armourAfter = Math.Max(0, armourBefore - requestedArmourDamage);

        var stateAfter = new VehicleCombatState(healthAfter, armourAfter);

        return new ResolvedHitResult(
            Penetrated: penetrated,
            DamageWasApplied: true,
            RawDamage: rawDamage,
            DamageAfterResistance: damageAfterResistance,
            HealthDamageApplied: healthBefore - healthAfter,
            ArmourDamageApplied: armourBefore - armourAfter,
            StateBefore: stateBefore,
            StateAfter: stateAfter);
    }
}
