using FoxholeCombatSim.Domain;

namespace FoxholeCombatSim.Data;

public enum LandVehicleReferenceClass
{
    AntiAircraftBattleTank,
    SignalJammerMotorcycle,
    ConcreteTruck
}

public sealed record LandVehicleReference(
    string Name,
    Faction? Faction,
    LandVehicleReferenceClass Class,
    double MaximumHealth,
    double DisableThresholdPercent,
    VehicleResistanceType ResistanceType,
    string? GroundWeapon,
    string? AntiAircraftWeapon,
    Uri Source,
    double? IntactArmourPenetrationChancePercent = null) : ICombatTargetProfile
{
    public bool IsCombatDataIncomplete => GroundWeapon is not null;
    public DamageResistanceProfile Resistances => ResistanceType == VehicleResistanceType.HeavyArmour
        ? ResistanceCatalog.HeavyArmour : ResistanceCatalog.Unarmoured;
    public ArmouredVehicleProfile? TankArmour => null;
    public bool HasUnquantifiedTankArmour => Class == LandVehicleReferenceClass.AntiAircraftBattleTank;
}

public sealed record UnarmouredLandVehicleTarget(
    string Name,
    Faction? Faction,
    double MaximumHealth,
    double DisableThresholdPercent) : ICombatTargetProfile
{
    public DamageResistanceProfile Resistances => ResistanceCatalog.Unarmoured;

    public ArmouredVehicleProfile? TankArmour => null;
}

/// <summary>Verified reference rows kept separate from runnable combat profiles.</summary>
public static class LandVehicleReferenceCatalog
{
    public static IReadOnlyList<LandVehicleReference> All { get; } =
    [
        new(
            "Lance-50 “Lampades”", Faction.Colonial,
            LandVehicleReferenceClass.AntiAircraftBattleTank, 6250, 0.30,
            VehicleResistanceType.HeavyArmour, "68mm Short-Barrel Cannon",
            "921 Ogre Rockets Battery",
            new Uri("https://foxhole.wiki.gg/wiki/Lance-50_%E2%80%9CLampades%E2%80%9D"),
            IntactArmourPenetrationChancePercent: 25),
        new(
            "Flood Veilcleave Mk. X", Faction.Warden,
            LandVehicleReferenceClass.AntiAircraftBattleTank, 5100, 0.30,
            VehicleResistanceType.HeavyArmour, "40mm Cannon",
            "921 Ogre Rockets Battery",
            new Uri("https://foxhole.wiki.gg/wiki/Flood_Veilcleave_Mk._X"),
            IntactArmourPenetrationChancePercent: 25),
        new(
            "Kb-12 “Oracle”", Faction.Colonial,
            LandVehicleReferenceClass.SignalJammerMotorcycle, 750, 0.50,
            VehicleResistanceType.Unarmoured, null, null,
            new Uri("https://foxhole.wiki.gg/wiki/Kb-12_%E2%80%9COracle%E2%80%9D")),
        new(
            "Faden & Co. Augur Relay Bike", Faction.Warden,
            LandVehicleReferenceClass.SignalJammerMotorcycle, 900, 0.50,
            VehicleResistanceType.Unarmoured, null, null,
            new Uri("https://foxhole.wiki.gg/wiki/Relay_Bike")),
        new(
            "BMS - Stone Camel", null,
            LandVehicleReferenceClass.ConcreteTruck, 1125, 0.80,
            VehicleResistanceType.Unarmoured, null, null,
            new Uri("https://foxhole.wiki.gg/wiki/Flatbed_Concrete_Truck"))
    ];

    public static IReadOnlyList<UnarmouredLandVehicleTarget> UnarmouredTargets { get; } =
        All.Where(vehicle => vehicle.ResistanceType == VehicleResistanceType.Unarmoured)
            .Select(vehicle => new UnarmouredLandVehicleTarget(
                vehicle.Name, vehicle.Faction, vehicle.MaximumHealth, vehicle.DisableThresholdPercent))
            .ToArray();
}
