namespace FoxholeCombatSim.Simulation;

public sealed record PenetrationBreakdown(
    double ArmourStrippedPercent,
    double ArmourBasedChancePercent,
    double ModifiedArmourChancePercent,
    double RangeBonusPercent,
    double AngleBonusPercent,
    double FinalChancePercent);
