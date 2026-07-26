namespace FoxholeCombatSim.Simulation;

public sealed record BatchSimulationResult(
    SimpleSimulationStage Stage,
    int FirstWins,
    int SecondWins,
    int MutualDestructions,
    int Timeouts,
    double AverageDurationSeconds,
    double AverageShots,
    double AveragePenetrations,
    double AverageFirstWinnerHealth,
    double AverageFirstWinnerArmour,
    double AverageSecondWinnerHealth,
    double AverageSecondWinnerArmour)
{
    public double FirstWinPercent => 100d * FirstWins / Stage.Iterations;

    public double SecondWinPercent => 100d * SecondWins / Stage.Iterations;

    public double MutualDestructionPercent =>
        100d * MutualDestructions / Stage.Iterations;

    public double TimeoutPercent => 100d * Timeouts / Stage.Iterations;
}
