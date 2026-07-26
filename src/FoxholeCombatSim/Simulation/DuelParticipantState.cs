using FoxholeCombatSim.Domain;

namespace FoxholeCombatSim.Simulation;

public sealed record DuelParticipantState(
    DuelParticipantSetup Setup,
    VehicleCombatState Vehicle,
    IReadOnlyList<WeaponRuntimeState> Weapons)
{
    // Compatibility shortcut for callers which inspect a single-weapon duel.
    public WeaponRuntimeState Weapon => Weapons[0];

    public bool IsDestroyed => Vehicle.Health <= 0;

    public bool IsDisabled =>
        !IsDestroyed &&
        Vehicle.Health < Setup.Tank.DisabledBelowHealth;
}
