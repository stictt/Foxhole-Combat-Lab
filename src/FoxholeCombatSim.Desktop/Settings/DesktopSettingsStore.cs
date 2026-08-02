using System.IO;
using System.Text.Json;
using FoxholeCombatSim.Desktop.Localization;

namespace FoxholeCombatSim.Desktop.Settings;

public sealed class DesktopSettingsStore
{
    private const int ScenarioCount = 4;

    private static readonly JsonSerializerOptions JsonOptions = new()
    {
        PropertyNameCaseInsensitive = true,
        WriteIndented = true
    };

    public DesktopSettingsStore(string? path = null)
    {
        SettingsPath = Path.GetFullPath(path ?? DefaultSettingsPath());
    }

    public string SettingsPath { get; }

    public DesktopSettings Load()
    {
        if (!File.Exists(SettingsPath))
        {
            return DesktopSettings.Defaults;
        }

        try
        {
            var json = File.ReadAllText(SettingsPath);
            var settings = JsonSerializer.Deserialize<DesktopSettings>(
                json,
                JsonOptions);
            return settings is null
                ? DesktopSettings.Defaults
                : Normalize(settings);
        }
        catch (JsonException)
        {
            return DesktopSettings.Defaults;
        }
        catch (IOException)
        {
            return DesktopSettings.Defaults;
        }
        catch (UnauthorizedAccessException)
        {
            return DesktopSettings.Defaults;
        }
    }

    public void Save(DesktopSettings settings)
    {
        ArgumentNullException.ThrowIfNull(settings);

        var normalized = Normalize(settings);
        var directory = Path.GetDirectoryName(SettingsPath)
            ?? throw new InvalidOperationException(
                "Settings path does not contain a directory.");
        Directory.CreateDirectory(directory);

        var temporaryPath = SettingsPath + ".tmp";
        var json = JsonSerializer.Serialize(normalized, JsonOptions);
        File.WriteAllText(temporaryPath, json);
        File.Move(temporaryPath, SettingsPath, overwrite: true);
    }

    private static DesktopSettings Normalize(DesktopSettings settings)
    {
        var scenarios = (settings.ArmourScenarios ?? [])
            .Take(ScenarioCount)
            .Select(item => new ArmourScenarioSettings(
                ClampPercent(item.WardenArmourPercent),
                ClampPercent(item.ColonialArmourPercent)))
            .ToList();

        foreach (var defaultScenario in DesktopSettings.Defaults.ArmourScenarios
                     .Skip(scenarios.Count))
        {
            scenarios.Add(defaultScenario);
        }

        var validIterations = settings.Iterations > 0
            ? settings.Iterations
            : DesktopSettings.Defaults.Iterations;

        return new DesktopSettings(
            DesktopSettings.CurrentSchemaVersion,
            validIterations,
            Math.Clamp(settings.DistanceMetres, 0, 250),
            Math.Clamp(settings.AngleMaximumPercent, 0, 100),
            settings.GrantOpeningShot,
            scenarios,
            LocalizationService.IsSupported(settings.LanguageCode)
                ? settings.LanguageCode
                : DesktopSettings.Defaults.LanguageCode,
            VehicleFilterCodes.IsTankRosterSupported(
                settings.VehicleFilterCode)
                ? settings.VehicleFilterCode
                : DesktopSettings.Defaults.VehicleFilterCode,
            ResearchModeCodes.IsSupported(settings.ResearchModeCode)
                ? settings.ResearchModeCode
                : DesktopSettings.Defaults.ResearchModeCode,
            FactionCodes.IsSupported(settings.MassFactionCode)
                ? settings.MassFactionCode
                : DesktopSettings.Defaults.MassFactionCode,
            VehicleFilterCodes.IsSupported(settings.MassVehicleFilterCode)
                ? settings.MassVehicleFilterCode
                : DesktopSettings.Defaults.MassVehicleFilterCode,
            string.IsNullOrWhiteSpace(settings.MassSelectedTankName)
                ? null
                : settings.MassSelectedTankName);
    }

    private static int ClampPercent(int value) => Math.Clamp(value, 0, 100);

    private static string DefaultSettingsPath() =>
        Path.Combine(
            Environment.GetFolderPath(
                Environment.SpecialFolder.LocalApplicationData),
            "FoxholeCombatResearch",
            "desktop-settings.json");
}
