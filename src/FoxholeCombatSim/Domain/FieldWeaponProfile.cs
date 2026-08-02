namespace FoxholeCombatSim.Domain;

public enum FieldWeaponClass
{
    FieldMachineGun,
    FieldAntiTankRifle,
    FieldCannon,
    FieldAntiTankGun,
    HeavyFieldCannon,
    HeavyFieldGun,
    LargeFieldGun,
    FieldArtillery,
    FieldLauncher,
    FieldMortar,
    LargeFieldMortar
}

/// <summary>
/// A crew-pushed field weapon. Unlike tanks, field weapons have health and a
/// damage-resistance profile but no Tank Armour or vehicle subsystems.
/// </summary>
public sealed record FieldWeaponProfile(
    string Name,
    string GameVersion,
    DateOnly VerifiedOn,
    Uri Source,
    Faction Faction,
    FieldWeaponClass Class,
    double MaximumHealth,
    double DisableThresholdPercent,
    DamageResistanceProfile Resistances,
    int CrewSize,
    bool RequiresDeployment,
    WeaponProfile Weapon)
    : ICombatTargetProfile
{
    public ArmouredVehicleProfile? TankArmour => null;

    public double DisabledBelowHealth =>
        MaximumHealth * DisableThresholdPercent;

    public VehicleResistanceType ResistanceType => Resistances.Type;

    public void Validate()
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(Name);
        ArgumentException.ThrowIfNullOrWhiteSpace(GameVersion);
        ArgumentNullException.ThrowIfNull(Source);
        ArgumentNullException.ThrowIfNull(Resistances);
        ArgumentNullException.ThrowIfNull(Weapon);
        ArgumentOutOfRangeException.ThrowIfNegativeOrZero(MaximumHealth);
        ArgumentOutOfRangeException.ThrowIfNegativeOrZero(CrewSize);

        if (DisableThresholdPercent is < 0 or > 1)
        {
            throw new ArgumentOutOfRangeException(
                nameof(DisableThresholdPercent));
        }

        Weapon.Validate();
    }
}
