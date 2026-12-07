namespace FoxholeCombatSim.Simulation;

public sealed record DuelScenario(
    DuelParticipantSetup First,
    DuelParticipantSetup Second,
    double InitialDistanceMetres,
    int RandomSeed,
    double TickSeconds = 1,
    double MaximumDurationSeconds = 300,
    double FirstAngleBonusPercent = 0,
    double SecondAngleBonusPercent = 0,
    bool GrantLongerRangeOpeningShot = false,
    bool CaptureTimeline = true,
    double? EncounterStartDistanceMetres = null)
{
    public void Validate()
    {
        ArgumentNullException.ThrowIfNull(First);
        ArgumentNullException.ThrowIfNull(Second);
        First.Validate();
        Second.Validate();
        ArgumentOutOfRangeException.ThrowIfNegative(InitialDistanceMetres);
        if (EncounterStartDistanceMetres is { } start)
        {
            ArgumentOutOfRangeException.ThrowIfLessThan(start, InitialDistanceMetres);
        }
        ArgumentOutOfRangeException.ThrowIfNegativeOrZero(TickSeconds);
        ArgumentOutOfRangeException.ThrowIfNegativeOrZero(MaximumDurationSeconds);

        ValidatePercent(FirstAngleBonusPercent, nameof(FirstAngleBonusPercent));
        ValidatePercent(SecondAngleBonusPercent, nameof(SecondAngleBonusPercent));

        if (First.Id == Second.Id)
        {
            throw new ArgumentException("Duel participant IDs must be unique.");
        }

        if (First.Tank.Faction == Second.Tank.Faction)
        {
            throw new ArgumentException(
                "Only Colonial-versus-Warden duels are allowed.");
        }
    }

    private static void ValidatePercent(double value, string name)
    {
        if (value is < 0 or > 100)
        {
            throw new ArgumentOutOfRangeException(name, value, "Expected 0-100%.");
        }
    }
}
