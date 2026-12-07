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
        return ApplyModifiers(armourStripped, armourBasedChance, ammunition, shot);
    }

    public static PenetrationBreakdown CalculateForIntactArmour(
        double baseChancePercent, AmmoProfile ammunition, ShotContext shot)
    {
        ammunition.Validate();
        shot.Validate();
        return ApplyModifiers(0, baseChancePercent, ammunition, shot);
    }

    private static PenetrationBreakdown ApplyModifiers(
        double armourStripped, double armourBasedChance, AmmoProfile ammunition, ShotContext shot)
    {
        var modifiedArmourChance = armourBasedChance * ammunition.PenetrationMultiplier;
        var rangeBonus = !ammunition.ReceivesRangeBonus ? 0
            : ammunition.RangeBonusStartMetres == 35
                ? 40 * Math.Pow(Math.Max(0, 1 - (shot.DistanceMetres + 5) / 40), 1.5)
                // Special short-range launchers use their own documented cutoff.
                : Math.Max(0, ammunition.RangeBonusStartMetres - shot.DistanceMetres);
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

    public static double SideOrRearAngleBonus(double incidenceFromSurfaceDegrees) =>
        40 * Math.Sin(Math.Clamp(incidenceFromSurfaceDegrees, 0, 90) * Math.PI / 180);
}
