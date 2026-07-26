using FoxholeCombatSim.Simulation;

namespace FoxholeCombatSim.Reporting;

public sealed record TankComparisonReportRow(
    ArmourComparisonVariant Variant,
    TankCombatLoadout Warden,
    TankCombatLoadout Colonial,
    BatchSimulationResult Result);
