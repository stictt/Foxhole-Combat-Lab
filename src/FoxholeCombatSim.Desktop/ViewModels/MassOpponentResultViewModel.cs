using FoxholeCombatSim.Desktop.Localization;
using FoxholeCombatSim.Domain;

namespace FoxholeCombatSim.Desktop.ViewModels;

public sealed record MassOpponentResultViewModel(
    int Rank,
    TankProfile Opponent,
    IReadOnlyList<MassScenarioResultViewModel> Scenarios)
{
    public double SubjectAverageWinPercent =>
        Scenarios.Average(item => item.SubjectWinPercent);

    public double OpponentAverageWinPercent =>
        Scenarios.Average(item => item.OpponentWinPercent);

    public double AverageDrawPercent =>
        Scenarios.Average(item =>
            item.MutualDestructionPercent + item.TimeoutPercent);

    public string RankDisplay => $"#{Rank}";

    public string SubjectAverageDisplay =>
        $"{SubjectAverageWinPercent:0.00}%";

    public string OpponentAverageDisplay =>
        $"{OpponentAverageWinPercent:0.00}%";

    public string OpponentClassDisplay => LocalizationService.Get(
        $"TankClass{Opponent.Class}");

    public string OpponentSummary =>
        $"{Opponent.Durability.MaximumHealth:0} HP  ·  " +
        $"{Opponent.Durability.MaximumArmour:0} " +
        LocalizationService.Get("Armour");
}
