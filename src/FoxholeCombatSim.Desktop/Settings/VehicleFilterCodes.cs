namespace FoxholeCombatSim.Desktop.Settings;

public static class VehicleFilterCodes
{
    public const string MainBattleTanks = "main-battle-tanks";

    public const string BattleAndSuperTanks = "battle-and-super-tanks";

    public const string AllVehicles = "all-vehicles";

    public const string ArmouredFightingVehicles =
        "armoured-fighting-vehicles";

    public static bool IsTankRosterSupported(string? code) =>
        code is MainBattleTanks or
            BattleAndSuperTanks or
            AllVehicles or
            ArmouredFightingVehicles;

    public static bool IsSupported(string? code) =>
        IsTankRosterSupported(code) ||
        code == ArmouredFightingVehicles;
}
