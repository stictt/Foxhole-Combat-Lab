namespace FoxholeCombatSim.Desktop.Settings;

public static class FactionCodes
{
    public const string Warden = "warden";

    public const string Colonial = "colonial";

    public static bool IsSupported(string? code) =>
        code is Warden or Colonial;
}
