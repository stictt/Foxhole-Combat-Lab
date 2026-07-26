namespace FoxholeCombatSim.Simulation;

public enum DuelOutcome
{
    FirstParticipantWon,
    SecondParticipantWon,
    MutualDestruction,
    Timeout
}

public sealed record DuelResult(
    DuelOutcome Outcome,
    string? WinnerId,
    double DurationSeconds,
    DuelParticipantState First,
    DuelParticipantState Second,
    IReadOnlyList<DuelTickSnapshot> Ticks,
    int FirstShotsFired,
    int FirstPenetrations,
    int SecondShotsFired,
    int SecondPenetrations)
{
    public IEnumerable<DuelShotEvent> Shots => Ticks.SelectMany(tick => tick.Shots);

    public int TotalShotsFired => FirstShotsFired + SecondShotsFired;

    public int TotalPenetrations => FirstPenetrations + SecondPenetrations;
}
