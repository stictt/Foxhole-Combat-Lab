namespace FoxholeCombatSim.Domain;

public sealed record VehicleCombatState(double Health, double Armour)
{
    public static VehicleCombatState Intact(ArmouredVehicleProfile vehicle)
    {
        vehicle.Validate();
        return new VehicleCombatState(vehicle.MaximumHealth, vehicle.MaximumArmour);
    }

    public double ArmourStrippedPercent(ArmouredVehicleProfile vehicle)
    {
        vehicle.Validate();
        var currentArmour = Math.Clamp(Armour, 0, vehicle.MaximumArmour);
        return 100 * (1 - currentArmour / vehicle.MaximumArmour);
    }
}
