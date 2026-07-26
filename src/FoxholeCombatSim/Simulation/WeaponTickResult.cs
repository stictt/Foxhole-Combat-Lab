namespace FoxholeCombatSim.Simulation;

public sealed record WeaponTickResult(
    WeaponRuntimeState State,
    IReadOnlyList<WeaponTimelineEvent> Events)
{
    public IEnumerable<WeaponTimelineEvent> Shots =>
        Events.Where(item => item.Type == WeaponTimelineEventType.ShotFired);
}
