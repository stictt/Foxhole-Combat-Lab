namespace FoxholeCombatSim.Domain;

/// <summary>
/// Common protection data for any future land-vehicle or field-weapon target.
/// Damage resistance and Tank Armour are deliberately separate: a target may
/// have Light Armour resistance and Tank Armour, or a resistance profile with
/// no Tank Armour at all.
/// </summary>
public interface ICombatTargetProfile
{
    string Name { get; }

    double MaximumHealth { get; }

    double DisableThresholdPercent { get; }

    DamageResistanceProfile Resistances { get; }

    ArmouredVehicleProfile? TankArmour { get; }

    bool HasTankArmour => TankArmour is not null;

    bool HasUnquantifiedTankArmour => false;

    double? IntactArmourPenetrationChancePercent => null;

    VehicleResistanceType ResistanceType => Resistances.Type;

    double DisabledBelowHealth =>
        MaximumHealth * DisableThresholdPercent;
}

/// <summary>
/// Shared target data for tanks and lighter armoured fighting vehicles.
/// It intentionally says nothing about whether a vehicle is eligible for the
/// tank-duel simulator.
/// </summary>
public interface IArmouredCombatVehicleProfile : ICombatTargetProfile
{
    Faction Faction { get; }

    string CommonName => Name;

    ArmouredVehicleProfile Durability { get; }

    IReadOnlyList<WeaponProfile> InstalledWeapons { get; }

    IReadOnlyDictionary<VehicleSubsystem, double>
        SubsystemDisableChances { get; }

    void Validate();
}
