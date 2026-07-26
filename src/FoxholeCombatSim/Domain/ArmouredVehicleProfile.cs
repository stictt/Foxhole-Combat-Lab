namespace FoxholeCombatSim.Domain;

public sealed record ArmouredVehicleProfile(
    string Name,
    double MaximumHealth,
    double MaximumArmour,
    double BasePenetrationChancePercent,
    double MaximumPenetrationChancePercent)
{
    public void Validate()
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(Name);
        ArgumentOutOfRangeException.ThrowIfNegativeOrZero(MaximumHealth);
        ArgumentOutOfRangeException.ThrowIfNegativeOrZero(MaximumArmour);
        ValidatePercent(BasePenetrationChancePercent);
        ValidatePercent(MaximumPenetrationChancePercent);

        if (MaximumPenetrationChancePercent < BasePenetrationChancePercent)
        {
            throw new ArgumentException(
                "Maximum penetration chance cannot be lower than the base chance.");
        }
    }

    private static void ValidatePercent(double value)
    {
        if (value is < 0 or > 100)
        {
            throw new ArgumentOutOfRangeException(nameof(value), value, "Expected 0–100%.");
        }
    }
}
