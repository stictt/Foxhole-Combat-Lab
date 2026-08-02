namespace FoxholeCombatSim.Desktop.Settings;

public sealed record DesktopSettings(
    int SchemaVersion,
    int Iterations,
    double DistanceMetres,
    double AngleMaximumPercent,
    bool GrantOpeningShot,
    IReadOnlyList<ArmourScenarioSettings> ArmourScenarios,
    string LanguageCode = "ru",
    string VehicleFilterCode = VehicleFilterCodes.MainBattleTanks,
    string ResearchModeCode = ResearchModeCodes.Duel,
    string MassFactionCode = FactionCodes.Warden,
    string MassVehicleFilterCode = VehicleFilterCodes.MainBattleTanks,
    string? MassSelectedTankName = null)
{
    public const int CurrentSchemaVersion = 6;

    public static DesktopSettings Defaults { get; } = new(
        SchemaVersion: CurrentSchemaVersion,
        Iterations: 10_000,
        DistanceMetres: 30,
        AngleMaximumPercent: 5,
        GrantOpeningShot: true,
        ArmourScenarios:
        [
            new ArmourScenarioSettings(100, 100),
            new ArmourScenarioSettings(100, 60),
            new ArmourScenarioSettings(60, 100),
            new ArmourScenarioSettings(60, 60)
        ],
        LanguageCode: "ru",
        VehicleFilterCode: VehicleFilterCodes.MainBattleTanks,
        ResearchModeCode: ResearchModeCodes.Duel,
        MassFactionCode: FactionCodes.Warden,
        MassVehicleFilterCode: VehicleFilterCodes.MainBattleTanks,
        MassSelectedTankName: null);
}
