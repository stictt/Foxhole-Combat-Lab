using FoxholeCombatSim.Desktop.Localization;
using FoxholeCombatSim.Domain;

namespace FoxholeCombatSim.Desktop.ViewModels;

public sealed record MassOpponentResultViewModel(
    int Rank,
    IArmouredCombatVehicleProfile Opponent,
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

    public string OpponentClassDisplay => Opponent switch
    {
        TankProfile tank =>
            LocalizationService.Get($"TankClass{tank.Class}"),
        ArmouredFightingVehicleProfile vehicle =>
            LocalizationService.Get(
                $"ArmouredFightingVehicleClass{vehicle.Class}"),
        _ => Opponent.GetType().Name
    };

    public string OpponentSummary =>
        $"{Opponent.Durability.MaximumHealth:0} HP  ·  " +
        $"{Opponent.Durability.MaximumArmour:0} " +
        LocalizationService.Get("Armour");
}
