namespace FoxholeCombatSim.Desktop.Settings;

public static class ResearchModeCodes
{
    public const string Duel = "duel";

    public const string MassComparison = "mass-comparison";

    public static bool IsSupported(string? code) =>
        code is Duel or MassComparison;
}
