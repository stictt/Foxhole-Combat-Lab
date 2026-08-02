using FoxholeCombatSim.Domain;

namespace FoxholeCombatSim.Data;

/// <summary>
/// Every current non-tank Armoured Fighting Vehicle from the official
/// Land Vehicles page for Foxhole 1.65. The base profiles preserve empty
/// detachable tripod mounts instead of assuming a mounted weapon.
/// </summary>
public static class ArmouredFightingVehicleCatalog
{
    private const string GameVersion = "1.65";
    private static readonly DateOnly VerificationDate = new(2026, 7, 28);

    private static readonly IReadOnlyList<string> TripodWeapons =
    [
        "Lamentum mm.IV",
        "Malone Ratcatcher MK.1",
        "“Typhon” ra.XII",
        "Daucus isg.III",
        "Cutler Foebreaker",
        "Mounted Bonesaw MK.3",
        "Mounted Fissura gd.I"
    ];

    public static IReadOnlyList<ArmouredFightingVehicleProfile> All { get; } =
    [
        Create(
            "T3 “Xiphos”",
            Faction.Colonial,
            ArmouredFightingVehicleClass.ArmouredCar,
            health: 1250,
            armour: 2100,
            minimumPenetrationPercent: 85,
            maximumPenetrationPercent: 95,
            resistanceType: VehicleResistanceType.LightArmour,
            repairReference: 100,
            crew: 2,
            passengers: 0,
            inventorySlots: 0,
            fuelRate: 3,
            roadSpeed: 10.2,
            offRoadSpeed: 3.06,
            installations:
            [
                Fixed(Weapon(
                    "7.92mm Twin-Barrel Machine Gun",
                    [AmmunitionCatalog.SevenPointNineTwoMillimetre],
                    effectiveRange: 40,
                    maximumRange: 40,
                    magazine: 50,
                    reload: 4,
                    firingCycle: 60d / 340,
                    fireRate: 340,
                    reserve: 30,
                    reserveUnit: DedicatedAmmoStorageUnit.Magazines))
            ]),
        Create(
            "T5 “Percutio”",
            Faction.Colonial,
            ArmouredFightingVehicleClass.ArmouredCar,
            health: 1250,
            armour: 2100,
            minimumPenetrationPercent: 85,
            maximumPenetrationPercent: 95,
            resistanceType: VehicleResistanceType.LightArmour,
            repairReference: 100,
            crew: 2,
            passengers: 0,
            inventorySlots: 0,
            fuelRate: 3,
            roadSpeed: 10.04,
            offRoadSpeed: 5.52,
            installations:
            [
                Fixed(Weapon(
                    "14.5mm Anti-Tank Rifle",
                    [AmmunitionCatalog.FourteenPointFiveMillimetre],
                    effectiveRange: 34.5,
                    maximumRange: 40,
                    magazine: 10,
                    reload: 4,
                    firingCycle: 1,
                    fireRate: 60,
                    reserve: 25,
                    reserveUnit: DedicatedAmmoStorageUnit.Magazines))
            ]),
        Create(
            "T8 “Gemini”",
            Faction.Colonial,
            ArmouredFightingVehicleClass.ArmouredCar,
            health: 1250,
            armour: 2350,
            minimumPenetrationPercent: 85,
            maximumPenetrationPercent: 95,
            resistanceType: VehicleResistanceType.LightArmour,
            repairReference: 115,
            crew: 2,
            passengers: 0,
            inventorySlots: 0,
            fuelRate: 3,
            roadSpeed: 10.2,
            offRoadSpeed: 3.06,
            installations:
            [
                Fixed(Weapon(
                    "Twin RPG Launchers",
                    [AmmunitionCatalog.Rpg],
                    effectiveRange: 40,
                    maximumRange: 40,
                    magazine: 2,
                    reload: 5.5,
                    firingCycle: 1.5,
                    fireRate: 8.5,
                    reserve: 12,
                    reloadIsPerRound: true,
                    salvoDuration: 1.5))
            ]),
        Create(
            "HH-a “Javelin”",
            Faction.Colonial,
            ArmouredFightingVehicleClass.HalfTrack,
            health: 1350,
            armour: 3200,
            minimumPenetrationPercent: 75,
            maximumPenetrationPercent: 90,
            resistanceType: VehicleResistanceType.LightArmour,
            repairReference: 95,
            crew: 2,
            passengers: 5,
            inventorySlots: 1,
            fuelRate: 4.5,
            roadSpeed: 8.99,
            offRoadSpeed: 5.39,
            trackDisableChance: 0.30,
            installations: [TripodMount()]),
        Create(
            "HH-b “Hoplite”",
            Faction.Colonial,
            ArmouredFightingVehicleClass.HalfTrack,
            health: 1500,
            armour: 4600,
            minimumPenetrationPercent: 65,
            maximumPenetrationPercent: 90,
            resistanceType: VehicleResistanceType.LightArmour,
            repairReference: 110,
            crew: 2,
            passengers: 5,
            inventorySlots: 2,
            fuelRate: 4.5,
            roadSpeed: 7.94,
            offRoadSpeed: 4.36,
            trackDisableChance: 0.30,
            installations: [TripodMount()]),
        Create(
            "HH-d “Peltast”",
            Faction.Colonial,
            ArmouredFightingVehicleClass.HalfTrack,
            health: 1350,
            armour: 3200,
            minimumPenetrationPercent: 75,
            maximumPenetrationPercent: 90,
            resistanceType: VehicleResistanceType.LightArmour,
            repairReference: 95,
            crew: 3,
            passengers: 0,
            inventorySlots: 1,
            fuelRate: 4.5,
            roadSpeed: 8.99,
            offRoadSpeed: 5.39,
            trackDisableChance: 0.30,
            installations:
            [
                Fixed(Weapon(
                    "Mortar",
                    [
                        AmmunitionCatalog.MortarShell,
                        AmmunitionCatalog.ShrapnelMortarShell,
                        AmmunitionCatalog.MortarFlareShell,
                        AmmunitionCatalog.IncendiaryMortarShell
                    ],
                    effectiveRange: 80,
                    maximumRange: 80,
                    magazine: 1,
                    reload: 3,
                    firingCycle: 1.5,
                    fireRate: 13.3,
                    reserve: 20,
                    minimumRange: 45))
            ]),
        Create(
            "AB-11 “Doru”",
            Faction.Colonial,
            ArmouredFightingVehicleClass.LandingApc,
            health: 2000,
            armour: 5450,
            minimumPenetrationPercent: 55,
            maximumPenetrationPercent: 90,
            resistanceType: VehicleResistanceType.LightArmour,
            repairReference: 140,
            crew: 2,
            passengers: 7,
            inventorySlots: 5,
            fuelRate: 4.5,
            roadSpeed: 4.77,
            offRoadSpeed: 4.06,
            disableThresholdPercent: 0.50,
            trackDisableChance: 0.25,
            installations:
            [
                Fixed(Weapon(
                    "12.7mm Machine Gun",
                    [AmmunitionCatalog.TwelvePointSevenMillimetre],
                    effectiveRange: 35,
                    maximumRange: 40,
                    magazine: 75,
                    reload: 3.5,
                    firingCycle: 60d / 200,
                    fireRate: 200,
                    reserve: 30,
                    reserveUnit: DedicatedAmmoStorageUnit.Magazines))
            ]),
        Create(
            "AB-8 “Acheron”",
            Faction.Colonial,
            ArmouredFightingVehicleClass.LandingApc,
            health: 2000,
            armour: 5450,
            minimumPenetrationPercent: 55,
            maximumPenetrationPercent: 90,
            resistanceType: VehicleResistanceType.LightArmour,
            repairReference: 140,
            crew: 1,
            passengers: 7,
            inventorySlots: 6,
            fuelRate: 4.5,
            roadSpeed: 4.77,
            offRoadSpeed: 4.06,
            disableThresholdPercent: 0.50,
            trackDisableChance: 0.25,
            installations: []),
        Create(
            "T12 “Actaeon” Tankette",
            Faction.Colonial,
            ArmouredFightingVehicleClass.Tankette,
            health: 1150,
            armour: 7200,
            minimumPenetrationPercent: 60,
            maximumPenetrationPercent: 90,
            resistanceType: VehicleResistanceType.HeavyArmour,
            repairReference: 70,
            crew: 2,
            passengers: 2,
            inventorySlots: 3,
            fuelRate: 6,
            roadSpeed: 5.40,
            offRoadSpeed: 4.59,
            trackDisableChance: 0.30,
            installations:
            [
                Fixed(Weapon(
                    "12.7mm Machine Gun",
                    [AmmunitionCatalog.TwelvePointSevenMillimetre],
                    effectiveRange: 35,
                    maximumRange: 40,
                    magazine: 75,
                    reload: 3.5,
                    firingCycle: 60d / 240,
                    fireRate: 240,
                    reserve: 25,
                    reserveUnit: DedicatedAmmoStorageUnit.Magazines))
            ]),
        Create(
            "T13 “Deioneus” Rocket Battery",
            Faction.Colonial,
            ArmouredFightingVehicleClass.Tankette,
            health: 1350,
            armour: 7200,
            minimumPenetrationPercent: 55,
            maximumPenetrationPercent: 80,
            resistanceType: VehicleResistanceType.HeavyArmour,
            repairReference: 100,
            crew: 2,
            passengers: 0,
            inventorySlots: 0,
            fuelRate: 9,
            roadSpeed: 5.76,
            offRoadSpeed: 4.03,
            trackDisableChance: 0.30,
            requiresDeploymentToFire: true,
            installations:
            [
                Fixed(Weapon(
                    "4C-Fire Rockets Battery",
                    [AmmunitionCatalog.FourCFireRocket],
                    effectiveRange: 400,
                    maximumRange: 400,
                    magazine: 9,
                    reload: 3.5,
                    firingCycle: 0.4,
                    fireRate: 15,
                    reserve: 1,
                    minimumRange: 350,
                    reloadIsPerRound: true,
                    salvoDuration: 3.2))
            ]),
        Create(
            "T14 “Vesta” Tankette",
            Faction.Colonial,
            ArmouredFightingVehicleClass.Tankette,
            health: 1350,
            armour: 7200,
            minimumPenetrationPercent: 55,
            maximumPenetrationPercent: 80,
            resistanceType: VehicleResistanceType.HeavyArmour,
            repairReference: 100,
            crew: 2,
            passengers: 0,
            inventorySlots: 1,
            fuelRate: 9,
            roadSpeed: 5.76,
            offRoadSpeed: 4.03,
            trackDisableChance: 0.30,
            installations:
            [
                Fixed(Weapon(
                    "Flamethrower",
                    [AmmunitionCatalog.FlameAmmo],
                    effectiveRange: 15,
                    maximumRange: 15,
                    magazine: 100,
                    reload: 5.5,
                    firingCycle: 60d / 300,
                    fireRate: 300,
                    reserve: 5,
                    reserveUnit: DedicatedAmmoStorageUnit.Magazines))
            ]),
        Create(
            "T20 “Ixion” Tankette",
            Faction.Colonial,
            ArmouredFightingVehicleClass.Tankette,
            health: 1350,
            armour: 7200,
            minimumPenetrationPercent: 55,
            maximumPenetrationPercent: 80,
            resistanceType: VehicleResistanceType.HeavyArmour,
            repairReference: 100,
            crew: 2,
            passengers: 0,
            inventorySlots: 1,
            fuelRate: 6,
            roadSpeed: 5.76,
            offRoadSpeed: 4.03,
            trackDisableChance: 0.30,
            installations:
            [
                Fixed(Weapon(
                    "30mm Cannon",
                    [AmmunitionCatalog.ThirtyMillimetre],
                    effectiveRange: 35,
                    maximumRange: 35,
                    magazine: 1,
                    reload: 4.5,
                    firingCycle: 2,
                    fireRate: 9.2,
                    reserve: 35))
            ]),
        Create(
            "O'Brien V.110",
            Faction.Warden,
            ArmouredFightingVehicleClass.ArmouredCar,
            health: 1150,
            armour: 2700,
            minimumPenetrationPercent: 85,
            maximumPenetrationPercent: 95,
            resistanceType: VehicleResistanceType.LightArmour,
            repairReference: 100,
            crew: 2,
            passengers: 0,
            inventorySlots: 0,
            fuelRate: 3,
            roadSpeed: 10.88,
            offRoadSpeed: 3.26,
            installations:
            [
                Fixed(Weapon(
                    "7.92mm Twin-Barrel Machine Gun",
                    [AmmunitionCatalog.SevenPointNineTwoMillimetre],
                    effectiveRange: 40,
                    maximumRange: 40,
                    magazine: 50,
                    reload: 4,
                    firingCycle: 60d / 340,
                    fireRate: 340,
                    reserve: 30,
                    reserveUnit: DedicatedAmmoStorageUnit.Magazines))
            ]),
        Create(
            "O'Brien V.113 Gravekeeper",
            Faction.Warden,
            ArmouredFightingVehicleClass.ArmouredCar,
            health: 1250,
            armour: 2450,
            minimumPenetrationPercent: 85,
            maximumPenetrationPercent: 95,
            resistanceType: VehicleResistanceType.LightArmour,
            repairReference: 115,
            crew: 2,
            passengers: 0,
            inventorySlots: 0,
            fuelRate: 3,
            roadSpeed: 10.88,
            offRoadSpeed: 3.26,
            installations:
            [
                Fixed(Weapon(
                    "Bonesaw MK.3 Launcher",
                    [AmmunitionCatalog.ArcRpg],
                    effectiveRange: 35,
                    maximumRange: 35,
                    magazine: 1,
                    reload: 3.5,
                    firingCycle: 1,
                    fireRate: 13.3,
                    reserve: 4))
            ]),
        Create(
            "O'Brien V.121 Highlander",
            Faction.Warden,
            ArmouredFightingVehicleClass.ArmouredCar,
            health: 1250,
            armour: 2700,
            minimumPenetrationPercent: 85,
            maximumPenetrationPercent: 95,
            resistanceType: VehicleResistanceType.LightArmour,
            repairReference: 120,
            crew: 2,
            passengers: 0,
            inventorySlots: 0,
            fuelRate: 4.5,
            roadSpeed: 6.86,
            offRoadSpeed: 5.7,
            installations:
            [
                Fixed(Weapon(
                    "7.92mm Twin-Barrel Machine Gun",
                    [AmmunitionCatalog.SevenPointNineTwoMillimetre],
                    effectiveRange: 40,
                    maximumRange: 40,
                    magazine: 50,
                    reload: 4,
                    firingCycle: 60d / 340,
                    fireRate: 340,
                    reserve: 30,
                    reserveUnit: DedicatedAmmoStorageUnit.Magazines))
            ]),
        Create(
            "O'Brien V.130 Wild Jack",
            Faction.Warden,
            ArmouredFightingVehicleClass.ArmouredCar,
            health: 1250,
            armour: 2700,
            minimumPenetrationPercent: 85,
            maximumPenetrationPercent: 95,
            resistanceType: VehicleResistanceType.LightArmour,
            repairReference: 115,
            crew: 2,
            passengers: 0,
            inventorySlots: 0,
            fuelRate: 4.5,
            roadSpeed: 6.86,
            offRoadSpeed: 5.7,
            installations:
            [
                Fixed(Weapon(
                    "Flamethrower",
                    [AmmunitionCatalog.FlameAmmo],
                    effectiveRange: 15,
                    maximumRange: 15,
                    magazine: 100,
                    reload: 5.5,
                    firingCycle: 60d / 300,
                    fireRate: 300,
                    reserve: 5,
                    reserveUnit: DedicatedAmmoStorageUnit.Magazines))
            ]),
        Create(
            "O'Brien V.190 Knave",
            Faction.Warden,
            ArmouredFightingVehicleClass.ArmouredCar,
            health: 1500,
            armour: 2100,
            minimumPenetrationPercent: 75,
            maximumPenetrationPercent: 95,
            resistanceType: VehicleResistanceType.LightArmour,
            repairReference: 110,
            crew: 2,
            passengers: 0,
            inventorySlots: 0,
            fuelRate: 6,
            roadSpeed: 10.04,
            offRoadSpeed: 3.01,
            installations:
            [
                Fixed(Weapon(
                    "Twin Grenade Launcher",
                    [
                        AmmunitionCatalog.TremolaGrenade,
                        AmmunitionCatalog.SmokeGrenade,
                        AmmunitionCatalog.GreenAshGrenade,
                        AmmunitionCatalog.HarpaFragmentationGrenade,
                        AmmunitionCatalog.VarsiAntiTankGrenade
                    ],
                    effectiveRange: 28,
                    maximumRange: 28,
                    magazine: 2,
                    reload: 2,
                    firingCycle: 0.75,
                    fireRate: 21,
                    reserve: 20,
                    reloadIsPerRound: true,
                    salvoDuration: 0.75))
            ]),
        Create(
            "O'Brien V.101 Freeman",
            Faction.Warden,
            ArmouredFightingVehicleClass.ArmouredCar,
            health: 1500,
            armour: 2100,
            minimumPenetrationPercent: 75,
            maximumPenetrationPercent: 95,
            resistanceType: VehicleResistanceType.LightArmour,
            repairReference: 130,
            crew: 2,
            passengers: 0,
            inventorySlots: 0,
            fuelRate: 6,
            roadSpeed: 10.04,
            offRoadSpeed: 3.01,
            installations:
            [
                Fixed(Weapon(
                    "40mm Cannon",
                    [AmmunitionCatalog.FortyMillimetre],
                    effectiveRange: 35,
                    maximumRange: 35,
                    magazine: 1,
                    reload: 5,
                    firingCycle: 2,
                    fireRate: 8.6,
                    reserve: 25))
            ]),
        Create(
            "O'Brien V.200 Squire",
            Faction.Warden,
            ArmouredFightingVehicleClass.ArmouredRocketPlatform,
            health: 1500,
            armour: 2100,
            minimumPenetrationPercent: 75,
            maximumPenetrationPercent: 95,
            resistanceType: VehicleResistanceType.LightArmour,
            repairReference: 130,
            crew: 2,
            passengers: 0,
            inventorySlots: 0,
            fuelRate: 6,
            roadSpeed: 10.04,
            offRoadSpeed: 3.01,
            requiresDeploymentToFire: true,
            installations:
            [
                Fixed(Weapon(
                    "3C-High Explosive Rocket Battery",
                    [AmmunitionCatalog.ThreeCHighExplosiveRocket],
                    effectiveRange: 500,
                    maximumRange: 500,
                    magazine: 10,
                    reload: 3.5,
                    firingCycle: 0.4,
                    fireRate: 15,
                    reserve: 1,
                    minimumRange: 375,
                    reloadIsPerRound: true,
                    salvoDuration: 3.6))
            ]),
        Create(
            "Niska Mk. I Gun Motor Carriage",
            Faction.Warden,
            ArmouredFightingVehicleClass.HalfTrack,
            health: 1500,
            armour: 4600,
            minimumPenetrationPercent: 65,
            maximumPenetrationPercent: 90,
            resistanceType: VehicleResistanceType.LightArmour,
            repairReference: 110,
            crew: 2,
            passengers: 5,
            inventorySlots: 1,
            fuelRate: 6,
            roadSpeed: 8.47,
            offRoadSpeed: 4.66,
            trackDisableChance: 0.30,
            installations: [TripodMount()]),
        Create(
            "Niska Mk. II Blinder",
            Faction.Warden,
            ArmouredFightingVehicleClass.HalfTrack,
            health: 1500,
            armour: 4600,
            minimumPenetrationPercent: 65,
            maximumPenetrationPercent: 90,
            resistanceType: VehicleResistanceType.LightArmour,
            repairReference: 130,
            crew: 2,
            passengers: 2,
            inventorySlots: 0,
            fuelRate: 7.5,
            roadSpeed: 7.66,
            offRoadSpeed: 4.21,
            trackDisableChance: 0.30,
            installations:
            [
                Fixed(Weapon(
                    "68mm Cannon",
                    [AmmunitionCatalog.SixtyEightMillimetre],
                    effectiveRange: 45,
                    maximumRange: 45,
                    magazine: 1,
                    reload: 4,
                    firingCycle: 2,
                    fireRate: 10,
                    reserve: 18))
            ]),
        Create(
            "Niska Mk. III Scar Twin",
            Faction.Warden,
            ArmouredFightingVehicleClass.HalfTrack,
            health: 1500,
            armour: 4600,
            minimumPenetrationPercent: 65,
            maximumPenetrationPercent: 90,
            resistanceType: VehicleResistanceType.LightArmour,
            repairReference: 110,
            crew: 3,
            passengers: 1,
            inventorySlots: 1,
            fuelRate: 4.5,
            roadSpeed: 7.94,
            offRoadSpeed: 4.37,
            trackDisableChance: 0.30,
            installations:
            [
                Fixed(Weapon(
                    "Left 7.92mm Machine Gun",
                    [AmmunitionCatalog.SevenPointNineTwoMillimetre],
                    effectiveRange: 32.5,
                    maximumRange: 42.5,
                    magazine: 50,
                    reload: 3.5,
                    firingCycle: 60d / 240,
                    fireRate: 240,
                    reserve: 50,
                    reserveUnit: DedicatedAmmoStorageUnit.Magazines)),
                Fixed(Weapon(
                    "Right 7.92mm Machine Gun",
                    [AmmunitionCatalog.SevenPointNineTwoMillimetre],
                    effectiveRange: 32.5,
                    maximumRange: 42.5,
                    magazine: 50,
                    reload: 3.5,
                    firingCycle: 60d / 240,
                    fireRate: 240,
                    reserve: 50,
                    reserveUnit: DedicatedAmmoStorageUnit.Magazines))
            ]),
        Create(
            "Niska-Rycker Mk. IX Skycaller",
            Faction.Warden,
            ArmouredFightingVehicleClass.HalfTrack,
            health: 1500,
            armour: 4600,
            minimumPenetrationPercent: 65,
            maximumPenetrationPercent: 90,
            resistanceType: VehicleResistanceType.LightArmour,
            repairReference: 110,
            crew: 2,
            passengers: 0,
            inventorySlots: 0,
            fuelRate: 6,
            roadSpeed: 8.47,
            offRoadSpeed: 4.66,
            trackDisableChance: 0.30,
            requiresDeploymentToFire: true,
            installations:
            [
                Fixed(Weapon(
                    "4C-Fire Rockets Battery",
                    [AmmunitionCatalog.FourCFireRocket],
                    effectiveRange: 350,
                    maximumRange: 350,
                    magazine: 17,
                    reload: 3.5,
                    firingCycle: 0.4,
                    fireRate: 15,
                    reserve: 1,
                    minimumRange: 275,
                    reloadIsPerRound: true,
                    salvoDuration: 6.4))
            ]),
        Create(
            "Mulloy LPC",
            Faction.Warden,
            ArmouredFightingVehicleClass.LandingApc,
            health: 2000,
            armour: 5450,
            minimumPenetrationPercent: 55,
            maximumPenetrationPercent: 90,
            resistanceType: VehicleResistanceType.LightArmour,
            repairReference: 140,
            crew: 1,
            passengers: 7,
            inventorySlots: 6,
            fuelRate: 4.5,
            roadSpeed: 4.77,
            offRoadSpeed: 4.06,
            disableThresholdPercent: 0.50,
            trackDisableChance: 0.15,
            installations: [])
    ];

    public static IReadOnlyList<ArmouredFightingVehicleProfile> Colonials { get; } =
        All.Where(vehicle => vehicle.Faction == Faction.Colonial).ToArray();

    public static IReadOnlyList<ArmouredFightingVehicleProfile> Wardens { get; } =
        All.Where(vehicle => vehicle.Faction == Faction.Warden).ToArray();

    private static ArmouredFightingVehicleProfile Create(
        string name,
        Faction faction,
        ArmouredFightingVehicleClass vehicleClass,
        double health,
        double armour,
        double minimumPenetrationPercent,
        double maximumPenetrationPercent,
        VehicleResistanceType resistanceType,
        int repairReference,
        int crew,
        int passengers,
        int inventorySlots,
        double fuelRate,
        double roadSpeed,
        double offRoadSpeed,
        IReadOnlyList<VehicleWeaponInstallationProfile> installations,
        double disableThresholdPercent = 0.30,
        double? trackDisableChance = null,
        bool requiresDeploymentToFire = false)
    {
        var subsystemChances = new Dictionary<VehicleSubsystem, double>();
        if (trackDisableChance is not null)
        {
            subsystemChances.Add(
                VehicleSubsystem.Tracks,
                trackDisableChance.Value);
        }

        var healthPerHammerHit = Math.Floor(health / repairReference);
        var repairCost = (int)Math.Ceiling(health / healthPerHammerHit);
        var profile = new ArmouredFightingVehicleProfile(
            Name: name,
            GameVersion: GameVersion,
            VerifiedOn: VerificationDate,
            Source: WikiPage(name),
            Faction: faction,
            Class: vehicleClass,
            Durability: new ArmouredVehicleProfile(
                Name: name,
                MaximumHealth: health,
                MaximumArmour: armour,
                BasePenetrationChancePercent: minimumPenetrationPercent,
                MaximumPenetrationChancePercent: maximumPenetrationPercent),
            DisableThresholdPercent: disableThresholdPercent,
            Resistances: ResistanceCatalog.Get(resistanceType),
            SubsystemDisableChances: subsystemChances,
            CrewSize: crew,
            PassengerCapacity: passengers,
            InventorySlots: inventorySlots,
            Fuel: new FuelProfile(150, fuelRate),
            Mobility: new MobilityProfile(roadSpeed, offRoadSpeed),
            Repair: new RepairProfile(repairCost, healthPerHammerHit),
            WeaponInstallations: installations,
            RequiresDeploymentToFire: requiresDeploymentToFire);
        profile.Validate();
        return profile;
    }

    private static VehicleWeaponInstallationProfile Fixed(
        WeaponProfile weapon) =>
        new(
            Name: weapon.Name,
            InstallationType: VehicleWeaponInstallationType.FixedWeapon,
            InstalledWeapon: weapon,
            CompatibleMountedEquipment: []);

    private static VehicleWeaponInstallationProfile TripodMount() =>
        new(
            Name: "Tripod Mount",
            InstallationType:
                VehicleWeaponInstallationType.DetachableTripodMount,
            InstalledWeapon: null,
            CompatibleMountedEquipment: TripodWeapons);

    private static WeaponProfile Weapon(
        string name,
        IReadOnlyList<AmmoProfile> ammunition,
        double effectiveRange,
        double maximumRange,
        int magazine,
        double reload,
        double firingCycle,
        double fireRate,
        int reserve,
        double minimumRange = 0,
        DedicatedAmmoStorageUnit reserveUnit =
            DedicatedAmmoStorageUnit.Rounds,
        bool reloadIsPerRound = false,
        double? salvoDuration = null) =>
        new(
            Name: name,
            CompatibleAmmunition: ammunition,
            EffectiveRangeMetres: effectiveRange,
            MaximumRangeMetres: maximumRange,
            MagazineCapacity: magazine,
            ReloadSeconds: reload,
            FiringCycleSeconds: firingCycle,
            FireRateRoundsPerMinute: fireRate,
            SalvoDurationSeconds: salvoDuration,
            DedicatedAmmoCapacity: reserve,
            DedicatedAmmoUnit: reserveUnit,
            ReloadIsPerRound: reloadIsPerRound,
            MinimumRangeMetres: minimumRange);

    private static Uri WikiPage(string pageTitle)
    {
        var encodedTitle = Uri.EscapeDataString(
            pageTitle.Replace(' ', '_'));
        return new Uri($"https://foxhole.wiki.gg/wiki/{encodedTitle}");
    }
}
