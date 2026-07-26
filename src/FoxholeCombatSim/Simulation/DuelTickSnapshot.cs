namespace FoxholeCombatSim.Simulation;

public sealed record DuelParticipantSnapshot(
    string Id,
    double Health,
    double Armour,
    bool IsDisabled,
    bool IsDestroyed,
    IReadOnlyList<WeaponRuntimeState> Weapons)
{
    public WeaponRuntimeState Weapon => Weapons[0];
}

public sealed record DuelTickSnapshot(
    double TimeSeconds,
    double DistanceMetres,
    DuelParticipantSnapshot First,
    DuelParticipantSnapshot Second,
    IReadOnlyList<DuelShotEvent> Shots);
