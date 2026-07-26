namespace FoxholeCombatSim.Domain;

public sealed record ShotContext(
    double DistanceMetres,
    double AngleBonusPercent = 0)
{
    public void Validate()
    {
        ArgumentOutOfRangeException.ThrowIfNegative(DistanceMetres);

        if (AngleBonusPercent is < 0 or > 100)
        {
            throw new ArgumentOutOfRangeException(
                nameof(AngleBonusPercent),
                AngleBonusPercent,
                "Expected 0–100 percentage points.");
        }
    }
}
