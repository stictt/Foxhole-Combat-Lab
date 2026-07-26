using FoxholeCombatSim.Desktop.Localization;
using FoxholeCombatSim.Reporting;

namespace FoxholeCombatSim.Desktop.ViewModels;

public sealed record SimulationResultViewModel(
    string Scenario,
    double WardenArmourPercent,
    double ColonialArmourPercent,
    int Iterations,
    int WardenWins,
    double WardenWinPercent,
    int ColonialWins,
    double ColonialWinPercent,
    int MutualDestructions,
    double MutualDestructionPercent,
    int Timeouts,
    double TimeoutPercent,
    double AverageDurationSeconds,
    double AverageShots,
    double AveragePenetrations)
{
    public static SimulationResultViewModel From(TankComparisonReportRow row)
    {
        var result = row.Result;
        return new SimulationResultViewModel(
            LocalizationService.FormatArmourScenario(
                (int)row.Variant.WardenArmourPercent,
                (int)row.Variant.ColonialArmourPercent),
            row.Variant.WardenArmourPercent,
            row.Variant.ColonialArmourPercent,
            result.Stage.Iterations,
            result.FirstWins,
            result.FirstWinPercent,
            result.SecondWins,
            result.SecondWinPercent,
            result.MutualDestructions,
            result.MutualDestructionPercent,
            result.Timeouts,
            result.TimeoutPercent,
            result.AverageDurationSeconds,
            result.AverageShots,
            result.AveragePenetrations);
    }

    public string ArmourCaption => LocalizationService.Format(
        "ArmourCaption",
        WardenArmourPercent,
        ColonialArmourPercent);

    public string WardenWinDisplay => $"{WardenWinPercent:0.00}%";

    public string ColonialWinDisplay => $"{ColonialWinPercent:0.00}%";

    public string MutualDisplay => $"{MutualDestructionPercent:0.00}%";

    public string DurationDisplay =>
        $"{AverageDurationSeconds:0.0}{LocalizationService.Get("SecondsSuffix")}";
}
