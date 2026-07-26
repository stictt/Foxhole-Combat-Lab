namespace FoxholeCombatSim.Reporting;

public sealed record ArmourComparisonVariant(
    string Name,
    double WardenArmourPercent,
    double ColonialArmourPercent)
{
    public void Validate()
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(Name);
        ValidatePercent(WardenArmourPercent, nameof(WardenArmourPercent));
        ValidatePercent(ColonialArmourPercent, nameof(ColonialArmourPercent));
    }

    private static void ValidatePercent(double value, string parameterName)
    {
        if (value is < 0 or > 100)
        {
            throw new ArgumentOutOfRangeException(
                parameterName,
                value,
                "Expected 0-100%.");
        }
    }
}
