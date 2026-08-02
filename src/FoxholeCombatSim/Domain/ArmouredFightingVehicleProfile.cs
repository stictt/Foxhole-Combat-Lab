namespace FoxholeCombatSim.Domain;

public enum ArmouredFightingVehicleClass
{
    ArmouredCar,
    ArmouredRocketPlatform,
    Tankette,
    LandingApc,
    HalfTrack
}

public enum VehicleWeaponInstallationType
{
    FixedWeapon,
    DetachableTripodMount
}

/// <summary>
/// A weapon position on a vehicle. A detachable tripod mount is empty on the
/// base vehicle and receives an infantry mounted weapon in the field.
/// </summary>
public sealed record VehicleWeaponInstallationProfile(
    string Name,
    VehicleWeaponInstallationType InstallationType,
    WeaponProfile? InstalledWeapon,
    IReadOnlyList<string> CompatibleMountedEquipment)
{
    public bool IsEmpty =>
        InstallationType == VehicleWeaponInstallationType.DetachableTripodMount &&
        InstalledWeapon is null;

    public void Validate()
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(Name);
        ArgumentNullException.ThrowIfNull(CompatibleMountedEquipment);

        if (InstallationType == VehicleWeaponInstallationType.FixedWeapon)
        {
            ArgumentNullException.ThrowIfNull(InstalledWeapon);
            if (CompatibleMountedEquipment.Count > 0)
            {
                throw new ArgumentException(
                    "A fixed weapon cannot declare detachable equipment.",
                    nameof(CompatibleMountedEquipment));
            }
        }
        else if (InstalledWeapon is not null)
        {
            throw new ArgumentException(
                "The base detachable tripod mount must start empty.",
                nameof(InstalledWeapon));
        }

        InstalledWeapon?.Validate();
    }
}

/// <summary>
/// A non-tank armoured fighting vehicle from the official Land Vehicles list.
/// These vehicles still have Tank Armour, but their post-hit resistance may
/// be Light Armour or Heavy Armour depending on class.
/// </summary>
public sealed record ArmouredFightingVehicleProfile(
    string Name,
    string GameVersion,
    DateOnly VerifiedOn,
    Uri Source,
    Faction Faction,
    ArmouredFightingVehicleClass Class,
    ArmouredVehicleProfile Durability,
    double DisableThresholdPercent,
    DamageResistanceProfile Resistances,
    IReadOnlyDictionary<VehicleSubsystem, double> SubsystemDisableChances,
    int CrewSize,
    int PassengerCapacity,
    int InventorySlots,
    FuelProfile Fuel,
    MobilityProfile Mobility,
    RepairProfile Repair,
    IReadOnlyList<VehicleWeaponInstallationProfile> WeaponInstallations,
    bool RequiresDeploymentToFire = false)
    : IArmouredCombatVehicleProfile
{
    public string CommonName => Name;

    public double MaximumHealth => Durability.MaximumHealth;

    public ArmouredVehicleProfile? TankArmour => Durability;

    public bool HasTankArmour => true;

    public VehicleResistanceType ResistanceType => Resistances.Type;

    public IReadOnlyList<WeaponProfile> InstalledWeapons =>
        WeaponInstallations
            .Where(installation => installation.InstalledWeapon is not null)
            .Select(installation => installation.InstalledWeapon!)
            .ToArray();

    public double DisabledBelowHealth =>
        Durability.MaximumHealth * DisableThresholdPercent;

    public void Validate()
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(Name);
        ArgumentException.ThrowIfNullOrWhiteSpace(GameVersion);
        ArgumentNullException.ThrowIfNull(Source);
        ArgumentNullException.ThrowIfNull(Resistances);
        ArgumentNullException.ThrowIfNull(SubsystemDisableChances);
        ArgumentNullException.ThrowIfNull(Fuel);
        ArgumentNullException.ThrowIfNull(Mobility);
        ArgumentNullException.ThrowIfNull(Repair);
        ArgumentNullException.ThrowIfNull(WeaponInstallations);

        Durability.Validate();
        ArgumentOutOfRangeException.ThrowIfNegativeOrZero(CrewSize);
        ArgumentOutOfRangeException.ThrowIfNegative(PassengerCapacity);
        ArgumentOutOfRangeException.ThrowIfNegative(InventorySlots);
        ArgumentOutOfRangeException.ThrowIfNegativeOrZero(Fuel.CapacityLitres);
        ArgumentOutOfRangeException.ThrowIfNegative(
            Fuel.ConsumptionLitresPerMinute);
        ArgumentOutOfRangeException.ThrowIfNegative(
            Mobility.RoadSpeedMetresPerSecond);
        ArgumentOutOfRangeException.ThrowIfNegative(
            Mobility.OffRoadSpeedMetresPerSecond);
        ArgumentOutOfRangeException.ThrowIfNegative(
            Repair.BasicMaterialsForFullFieldRepair);
        ArgumentOutOfRangeException.ThrowIfNegative(Repair.HealthPerHammerHit);

        if (DisableThresholdPercent is < 0 or > 1)
        {
            throw new ArgumentOutOfRangeException(
                nameof(DisableThresholdPercent));
        }

        foreach (var (subsystem, chance) in SubsystemDisableChances)
        {
            if (chance is < 0 or > 1)
            {
                throw new ArgumentOutOfRangeException(
                    subsystem.ToString(),
                    chance,
                    "Probability must be between 0 and 1.");
            }
        }

        foreach (var installation in WeaponInstallations)
        {
            installation.Validate();
        }
    }
}
