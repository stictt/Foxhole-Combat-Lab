namespace FoxholeCombatSim.Domain;

public sealed record AircraftProfile(
    string Name,
    string GameVersion,
    Faction Faction,
    double MaximumHealth,
    Uri Source,
    AircraftGroundAttack GroundAttack,
    IReadOnlyList<AircraftGroundAttack>? AuxiliaryWeapons = null)
{
    public IEnumerable<AircraftGroundAttack> AttackOptions =>
        new[] { GroundAttack }.Concat(AuxiliaryWeapons ?? []);
}

public sealed record AircraftGroundAttack(
    AmmoProfile Ammunition,
    int PayloadCapacity,
    double FullDamageRadiusMetres,
    double MaximumBlastRadiusMetres,
    double? EffectiveRangeMetres = null,
    double? MaximumRangeMetres = null,
    bool HasVerifiedSubsystemChances = false,
    string? MountName = null,
    double DamageMultiplier = 1,
    double? ShotIntervalSeconds = null,
    double? ReloadSeconds = null,
    bool NavalTargetsOnly = false,
    bool SingleImpactSample = false)
{
    public bool IsDirectFire => MaximumBlastRadiusMetres == 0;
    public string Name => MountName ?? Ammunition.Name;
}
