using FoxholeCombatSim.Desktop.Localization;
using FoxholeCombatSim.Domain;
using FoxholeCombatSim.Reporting;

namespace FoxholeCombatSim.Desktop.ViewModels;

public sealed record MassScenarioResultViewModel(
    string Scenario,
    double SubjectWinPercent,
    double OpponentWinPercent,
    double MutualDestructionPercent,
    double TimeoutPercent,
    double AverageDurationSeconds,
    double AverageShots,
    double AveragePenetrations)
{
    public static MassScenarioResultViewModel From(
        TankComparisonReportRow row,
        Faction subjectFaction)
    {
        var result = row.Result;
        var subjectWinPercent = subjectFaction == Faction.Warden
            ? result.FirstWinPercent
            : result.SecondWinPercent;
        var opponentWinPercent = subjectFaction == Faction.Warden
            ? result.SecondWinPercent
            : result.FirstWinPercent;

        return new MassScenarioResultViewModel(
            LocalizationService.FormatArmourScenario(
                (int)row.Variant.WardenArmourPercent,
                (int)row.Variant.ColonialArmourPercent),
            subjectWinPercent,
            opponentWinPercent,
            result.MutualDestructionPercent,
            result.TimeoutPercent,
            result.AverageDurationSeconds,
            result.AverageShots,
            result.AveragePenetrations);
    }

    public string SubjectWinDisplay => $"{SubjectWinPercent:0.00}%";

    public string OpponentWinDisplay => $"{OpponentWinPercent:0.00}%";

    public string DrawsDisplay =>
        LocalizationService.Format(
            "MassDrawsDisplay",
            MutualDestructionPercent,
            TimeoutPercent);
}
