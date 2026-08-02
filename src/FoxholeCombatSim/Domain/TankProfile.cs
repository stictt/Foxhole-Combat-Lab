namespace FoxholeCombatSim.Domain;

public enum Faction
{
    Colonial,
    Warden
}

public enum TankClass
{
    AssaultTank,
    BattleTank,
    CruiserTank,
    DestroyerTank,
    LightInfantryTank,
    LightTank,
    ScoutTank,
    SiegeTank,
    SuperTank
}

public enum VehicleSubsystem
{
    Tracks,
    FuelTank,
    TurretOrCannon
}

[Flags]
public enum VehicleCatalogTag
{
    None = 0,
    MainBattleTank = 1 << 0,
    BattleOrSuperTank = 1 << 1
}

[Flags]
public enum VehicleSubsystemTargets
{
    None = 0,
    Tracks = 1 << 0,
    FuelTank = 1 << 1,
    TurretOrCannon = 1 << 2,
    All = Tracks | FuelTank | TurretOrCannon
}

public sealed record FuelProfile(
    double CapacityLitres,
    double ConsumptionLitresPerMinute,
    double? BoostConsumptionLitresPerMinute = null);

public sealed record MobilityProfile(
    double RoadSpeedMetresPerSecond,
    double OffRoadSpeedMetresPerSecond,
    double? BoostRoadSpeedMetresPerSecond = null,
    double? BoostOffRoadSpeedMetresPerSecond = null,
    bool CanCrossTrenches = false);

public sealed record RepairProfile(
    int BasicMaterialsForFullFieldRepair,
    double HealthPerHammerHit);

public sealed record TankProfile(
    string Name,
    string CommonName,
    string GameVersion,
    DateOnly VerifiedOn,
    Uri Source,
    Faction Faction,
    TankClass Class,
    ArmouredVehicleProfile Durability,
    double DisableThresholdPercent,
    DamageResistanceProfile Resistances,
    IReadOnlyDictionary<VehicleSubsystem, double> SubsystemDisableChances,
    int CrewSize,
    FuelProfile Fuel,
    MobilityProfile Mobility,
    RepairProfile Repair,
    IReadOnlyList<WeaponProfile> Weapons,
    VehicleCatalogTag CatalogTags = VehicleCatalogTag.MainBattleTank)
    : IArmouredCombatVehicleProfile
{
    public double MaximumHealth => Durability.MaximumHealth;

    public ArmouredVehicleProfile? TankArmour => Durability;

    public bool HasTankArmour => true;

    public VehicleResistanceType ResistanceType => Resistances.Type;

    public IReadOnlyList<WeaponProfile> InstalledWeapons => Weapons;

    public void Validate()
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(Name);
        ArgumentException.ThrowIfNullOrWhiteSpace(CommonName);
        ArgumentException.ThrowIfNullOrWhiteSpace(GameVersion);
        ArgumentNullException.ThrowIfNull(Source);
        ArgumentNullException.ThrowIfNull(Resistances);
        ArgumentNullException.ThrowIfNull(SubsystemDisableChances);
        ArgumentNullException.ThrowIfNull(Fuel);
        ArgumentNullException.ThrowIfNull(Mobility);
        ArgumentNullException.ThrowIfNull(Repair);
        ArgumentNullException.ThrowIfNull(Weapons);

        const VehicleCatalogTag knownCatalogTags =
            VehicleCatalogTag.MainBattleTank |
            VehicleCatalogTag.BattleOrSuperTank;
        if ((CatalogTags & ~knownCatalogTags) != 0)
        {
            throw new ArgumentOutOfRangeException(
                nameof(CatalogTags),
                CatalogTags,
                "Tank profile contains an unknown catalog tag.");
        }

        Durability.Validate();

        ValidateProbability(DisableThresholdPercent, nameof(DisableThresholdPercent));
        ArgumentOutOfRangeException.ThrowIfNegativeOrZero(CrewSize);
        ArgumentOutOfRangeException.ThrowIfNegativeOrZero(Fuel.CapacityLitres);
        ArgumentOutOfRangeException.ThrowIfNegative(Fuel.ConsumptionLitresPerMinute);
        if (Fuel.BoostConsumptionLitresPerMinute is < 0)
        {
            throw new ArgumentOutOfRangeException(
                nameof(Fuel.BoostConsumptionLitresPerMinute));
        }

        ArgumentOutOfRangeException.ThrowIfNegative(Mobility.RoadSpeedMetresPerSecond);
        ArgumentOutOfRangeException.ThrowIfNegative(Mobility.OffRoadSpeedMetresPerSecond);
        if (Mobility.BoostRoadSpeedMetresPerSecond is < 0)
        {
            throw new ArgumentOutOfRangeException(
                nameof(Mobility.BoostRoadSpeedMetresPerSecond));
        }

        if (Mobility.BoostOffRoadSpeedMetresPerSecond is < 0)
        {
            throw new ArgumentOutOfRangeException(
                nameof(Mobility.BoostOffRoadSpeedMetresPerSecond));
        }

        ArgumentOutOfRangeException.ThrowIfNegative(Repair.BasicMaterialsForFullFieldRepair);
        ArgumentOutOfRangeException.ThrowIfNegative(Repair.HealthPerHammerHit);

        foreach (var (subsystem, chance) in SubsystemDisableChances)
        {
            ValidateProbability(chance, subsystem.ToString());
        }

        if (Weapons.Count == 0)
        {
            throw new ArgumentException("A combat tank must have at least one weapon.");
        }

        foreach (var weapon in Weapons)
        {
            weapon.Validate();
        }
    }

    public double DisabledBelowHealth =>
        Durability.MaximumHealth * DisableThresholdPercent;

    private static void ValidateProbability(double value, string parameterName)
    {
        if (value is < 0 or > 1)
        {
            throw new ArgumentOutOfRangeException(
                parameterName,
                value,
                "Probability must be between 0 and 1.");
        }
    }
}
