using FoxholeCombatSim.Domain;

namespace FoxholeCombatSim.Simulation;

public static class PenetrationCalculator
{
    public static PenetrationBreakdown Calculate(
        ArmouredVehicleProfile vehicle,
        VehicleCombatState targetState,
        AmmoProfile ammunition,
        ShotContext shot)
    {
        vehicle.Validate();
        ammunition.Validate();
        shot.Validate();

        var armourStripped = targetState.ArmourStrippedPercent(vehicle);
        var armourBasedChance = Math.Max(
            vehicle.BasePenetrationChancePercent,
            Math.Min(armourStripped, vehicle.MaximumPenetrationChancePercent));

        var modifiedArmourChance = armourBasedChance * ammunition.PenetrationMultiplier;
        var rangeBonus = ammunition.ReceivesRangeBonus
            ? Math.Max(0, ammunition.RangeBonusStartMetres - shot.DistanceMetres)
            : 0;
        var angleBonus = ammunition.ReceivesAngleBonus ? shot.AngleBonusPercent : 0;
        var finalChance = Math.Clamp(modifiedArmourChance + rangeBonus + angleBonus, 0, 100);

        return new PenetrationBreakdown(
            armourStripped,
            armourBasedChance,
            modifiedArmourChance,
            rangeBonus,
            angleBonus,
            finalChance);
    }
}
