namespace FoxholeCombatSim.Simulation;

public enum WeaponTimelineEventType
{
    ShotFired,
    ReloadStarted,
    RoundLoaded,
    MagazineLoaded
}

public sealed record WeaponTimelineEvent(
    double OffsetSeconds,
    WeaponTimelineEventType Type,
    int RoundsInMagazine,
    int RoundsInReserve);
