using FoxholeCombatSim.Domain;

namespace FoxholeCombatSim.Data;

public static partial class TankCatalog
{
    public static TankProfile SilverhandChieftainMkVI { get; } =
        CreateTank(
            name: "Silverhand Chieftain - Mk. VI",
            commonName: "Chieftain",
            sourceSlug: "Silverhand_Chieftain_-_Mk._VI",
            faction: Faction.Warden,
            tankClass: TankClass.AssaultTank,
            health: 3100,
            armour: 15000,
            minimumPenetrationPercent: 25,
            maximumPenetrationPercent: 67,
            tracksDisableChance: 0.20,
            fuelTankDisableChance: 0.15,
            weaponDisableChance: 0.20,
            crew: 4,
            fuel: new FuelProfile(325, 13.5),
            mobility: new MobilityProfile(7.75, 5.42, CanCrossTrenches: true),
            repair: Repair(3100, 170),
            weapons:
            [
                Weapon(
                    "250mm Mortar",
                    AmmunitionCatalog.TwoHundredFiftyMillimetrePurity,
                    range: 25,
                    magazine: 1,
                    reload: 5.5,
                    firingCycle: 2,
                    fireRate: 8,
                    reserve: 5,
                    minimumRange: 6),
                Weapon(
                    "12.7mm Twin Barrel Machine Gun",
                    AmmunitionCatalog.TwelvePointSevenMillimetre,
                    range: 40,
                    effectiveRange: 35,
                    magazine: 200,
                    reload: 5,
                    firingCycle: 60d / 240,
                    fireRate: 240,
                    reserve: 30,
                    reserveUnit: DedicatedAmmoStorageUnit.Magazines,
                    damageMultiplier: 1.2)
            ],
            catalogTags: VehicleCatalogTag.None);

    public static TankProfile Lance25Hasta { get; } =
        CreateTank(
            name: "Lance-25 “Hasta”",
            commonName: "Hasta",
            sourceSlug: "Lance-25_%E2%80%9CHasta%E2%80%9D",
            faction: Faction.Colonial,
            tankClass: TankClass.BattleTank,
            health: 6250,
            armour: 15650,
            minimumPenetrationPercent: 20,
            maximumPenetrationPercent: 50,
            tracksDisableChance: 0.30,
            fuelTankDisableChance: 0.25,
            weaponDisableChance: 0.25,
            crew: 4,
            fuel: new FuelProfile(750, 30),
            mobility: new MobilityProfile(4.22, 2.95, CanCrossTrenches: true),
            repair: Repair(6250, 230),
            weapons:
            [
                Weapon(
                    "94.5mm Cannon",
                    AmmunitionCatalog.NinetyFourPointFiveMillimetre,
                    range: 40,
                    magazine: 1,
                    reload: 6,
                    firingCycle: 2,
                    fireRate: 10,
                    reserve: 12)
            ],
            catalogTags: VehicleCatalogTag.BattleOrSuperTank);

    public static TankProfile Lance36 { get; } =
        CreateTank(
            name: "Lance-36",
            commonName: "Lance",
            sourceSlug: "Lance-36",
            faction: Faction.Colonial,
            tankClass: TankClass.BattleTank,
            health: 6250,
            armour: 15650,
            minimumPenetrationPercent: 25,
            maximumPenetrationPercent: 50,
            tracksDisableChance: 0.30,
            fuelTankDisableChance: 0.25,
            weaponDisableChance: 0.25,
            crew: 5,
            fuel: new FuelProfile(600, 30),
            mobility: new MobilityProfile(6.25, 4.37, CanCrossTrenches: true),
            repair: Repair(6250, 200),
            weapons:
            [
                Weapon(
                    "75mm Cannon",
                    AmmunitionCatalog.SeventyFiveMillimetre,
                    range: 35,
                    magazine: 1,
                    reload: 6,
                    firingCycle: 0,
                    fireRate: 10,
                    reserve: 15),
                Weapon(
                    "12.7mm Machine Gun",
                    AmmunitionCatalog.TwelvePointSevenMillimetre,
                    range: 40,
                    effectiveRange: 35,
                    magazine: 200,
                    reload: 4.5,
                    firingCycle: 60d / 200,
                    fireRate: 200,
                    reserve: 30,
                    reserveUnit: DedicatedAmmoStorageUnit.Magazines,
                    damageMultiplier: 1.2)
            ],
            catalogTags: VehicleCatalogTag.BattleOrSuperTank);

    public static TankProfile Lance46Sarissa { get; } =
        CreateTank(
            name: "Lance-46 “Sarissa”",
            commonName: "Sarissa",
            sourceSlug: "Lance-46_%E2%80%9CSarissa%E2%80%9D",
            faction: Faction.Colonial,
            tankClass: TankClass.BattleTank,
            health: 6250,
            armour: 12000,
            minimumPenetrationPercent: 25,
            maximumPenetrationPercent: 50,
            tracksDisableChance: 0.30,
            fuelTankDisableChance: 0.25,
            weaponDisableChance: 0.25,
            crew: 3,
            fuel: new FuelProfile(600, 30),
            mobility: new MobilityProfile(3.10, 2.17, CanCrossTrenches: true),
            repair: Repair(6250, 200),
            weapons:
            [
                Weapon(
                    "150mm Heavy Artillery Cannon",
                    AmmunitionCatalog.OneHundredFiftyMillimetre,
                    range: 250,
                    magazine: 1,
                    reload: 3,
                    firingCycle: 3,
                    fireRate: 20,
                    reserve: 3,
                    minimumRange: 120)
            ],
            catalogTags: VehicleCatalogTag.BattleOrSuperTank);

    public static TankProfile ScorpionHc2 { get; } =
        CreateTank(
            name: "HC-2 “Scorpion”",
            commonName: "Scorpion",
            sourceSlug: "HC-2_%E2%80%9CScorpion%E2%80%9D",
            faction: Faction.Colonial,
            tankClass: TankClass.LightInfantryTank,
            health: 3300,
            armour: 9800,
            minimumPenetrationPercent: 30,
            maximumPenetrationPercent: 75,
            tracksDisableChance: 0.30,
            fuelTankDisableChance: 0.20,
            weaponDisableChance: 0.20,
            crew: 3,
            fuel: new FuelProfile(300, 13.5),
            mobility: new MobilityProfile(5.52, 3.86, CanCrossTrenches: true),
            repair: Repair(3300, 160),
            weapons:
            [
                MachineGun(
                    "Left 12.7mm Machine Gun",
                    AmmunitionCatalog.TwelvePointSevenMillimetre,
                    range: 40,
                    effectiveRange: 35,
                    magazine: 200,
                    reload: 5,
                    fireRate: 200,
                    reserveMagazines: 12,
                    damageMultiplier: 1.2),
                MachineGun(
                    "Right 12.7mm Machine Gun",
                    AmmunitionCatalog.TwelvePointSevenMillimetre,
                    range: 40,
                    effectiveRange: 35,
                    magazine: 200,
                    reload: 5,
                    fireRate: 200,
                    reserveMagazines: 13,
                    damageMultiplier: 1.2)
            ],
            catalogTags: VehicleCatalogTag.None);

    public static TankProfile PelekysH10 { get; } =
        CreateTank(
            name: "H-10 “Pelekys”",
            commonName: "Pelekys",
            sourceSlug: "H-10_%E2%80%9CPelekys%E2%80%9D",
            faction: Faction.Colonial,
            tankClass: TankClass.LightTank,
            health: 1750,
            armour: 7250,
            minimumPenetrationPercent: 35,
            maximumPenetrationPercent: 67,
            tracksDisableChance: 0.30,
            fuelTankDisableChance: 0.20,
            weaponDisableChance: 0.25,
            crew: 3,
            fuel: new FuelProfile(325, 9),
            mobility: new MobilityProfile(8.15, 5.70, CanCrossTrenches: true),
            repair: Repair(1750, 135),
            weapons:
            [
                Weapon(
                    "68mm Cannon",
                    AmmunitionCatalog.SixtyEightMillimetre,
                    range: 45,
                    magazine: 1,
                    reload: 4.5,
                    firingCycle: 2,
                    fireRate: 9.2,
                    reserve: 40)
            ],
            catalogTags: VehicleCatalogTag.None);

    public static TankProfile VulcanH19 { get; } =
        CreateTank(
            name: "H-19 “Vulcan”",
            commonName: "Vulcan",
            sourceSlug: "H-19_%E2%80%9CVulcan%E2%80%9D",
            faction: Faction.Colonial,
            tankClass: TankClass.LightTank,
            health: 1950,
            armour: 9100,
            minimumPenetrationPercent: 33,
            maximumPenetrationPercent: 67,
            tracksDisableChance: 0.30,
            fuelTankDisableChance: 0.25,
            weaponDisableChance: 0.25,
            crew: 3,
            fuel: new FuelProfile(325, 13.5),
            mobility: new MobilityProfile(7.88, 5.52, CanCrossTrenches: true),
            repair: Repair(1950, 145),
            weapons:
            [
                MachineGun(
                    "Flamethrower",
                    AmmunitionCatalog.FlameAmmo,
                    range: 18,
                    effectiveRange: 18,
                    magazine: 100,
                    reload: 5.5,
                    fireRate: 300,
                    reserveMagazines: 10)
            ],
            catalogTags: VehicleCatalogTag.None);

    public static TankProfile HatchetH5 { get; } =
        CreateTank(
            name: "H-5 “Hatchet”",
            commonName: "Hatchet",
            sourceSlug: "H-5_%E2%80%9CHatchet%E2%80%9D",
            faction: Faction.Colonial,
            tankClass: TankClass.LightTank,
            health: 1950,
            armour: 9100,
            minimumPenetrationPercent: 33,
            maximumPenetrationPercent: 67,
            tracksDisableChance: 0.30,
            fuelTankDisableChance: 0.20,
            weaponDisableChance: 0.25,
            crew: 3,
            fuel: new FuelProfile(325, 9),
            mobility: new MobilityProfile(8.27, 5.79, CanCrossTrenches: true),
            repair: Repair(1950, 135),
            weapons:
            [
                Weapon(
                    "40mm Cannon",
                    AmmunitionCatalog.FortyMillimetre,
                    range: 40,
                    magazine: 1,
                    reload: 5.5,
                    firingCycle: 2,
                    fireRate: 8,
                    reserve: 35)
            ],
            catalogTags: VehicleCatalogTag.None);

    public static TankProfile KranescaH8 { get; } =
        CreateTank(
            name: "H-8 “Kranesca”",
            commonName: "Kranesca",
            sourceSlug: "H-8_%E2%80%9CKranesca%E2%80%9D",
            faction: Faction.Colonial,
            tankClass: TankClass.LightTank,
            health: 2250,
            armour: 9100,
            minimumPenetrationPercent: 33,
            maximumPenetrationPercent: 67,
            tracksDisableChance: 0.30,
            fuelTankDisableChance: 0.20,
            weaponDisableChance: 0.25,
            crew: 3,
            fuel: new FuelProfile(300, 13.5, 81),
            mobility: new MobilityProfile(7.72, 5.40, 12, 8.9, true),
            repair: Repair(2250, 160),
            weapons:
            [
                Weapon(
                    "40mm Cannon",
                    AmmunitionCatalog.FortyMillimetre,
                    range: 40,
                    magazine: 1,
                    reload: 5.5,
                    firingCycle: 2,
                    fireRate: 8,
                    reserve: 30)
            ],
            catalogTags: VehicleCatalogTag.None);

    public static TankProfile SagarisHa1 { get; } =
        CreateTank(
            name: "HA-1 “Sagaris”",
            commonName: "Sagaris",
            sourceSlug: "HA-1_%E2%80%9CSagaris%E2%80%9D",
            faction: Faction.Colonial,
            tankClass: TankClass.LightTank,
            health: 1950,
            armour: 9100,
            minimumPenetrationPercent: 33,
            maximumPenetrationPercent: 67,
            tracksDisableChance: 0.30,
            fuelTankDisableChance: 0.20,
            weaponDisableChance: 0.25,
            crew: 2,
            fuel: new FuelProfile(325, 9),
            mobility: new MobilityProfile(8.27, 5.79, CanCrossTrenches: true),
            repair: Repair(1950, 135),
            weapons:
            [
                Weapon(
                    "Twin-Barrel Anti-Air Cannon",
                    AmmunitionCatalog.AbsolAntiAircraftRounds,
                    range: 25,
                    magazine: 6,
                    reload: 5,
                    firingCycle: 1.5,
                    fireRate: 9.2,
                    reserve: 5,
                    reserveUnit: DedicatedAmmoStorageUnit.Magazines)
            ],
            catalogTags: VehicleCatalogTag.None);

    public static TankProfile BallistaHc7 { get; } =
        CreateTank(
            name: "HC-7 “Ballista”",
            commonName: "Ballista",
            sourceSlug: "HC-7_%E2%80%9CBallista%E2%80%9D",
            faction: Faction.Colonial,
            tankClass: TankClass.SiegeTank,
            health: 3300,
            armour: 11500,
            minimumPenetrationPercent: 30,
            maximumPenetrationPercent: 75,
            tracksDisableChance: 0.20,
            fuelTankDisableChance: 0.20,
            weaponDisableChance: 0.20,
            crew: 3,
            fuel: new FuelProfile(300, 13.5),
            mobility: new MobilityProfile(5.82, 4.07, CanCrossTrenches: true),
            repair: Repair(3300, 160),
            weapons:
            [
                Weapon(
                    "250mm Mortar",
                    AmmunitionCatalog.TwoHundredFiftyMillimetrePurity,
                    range: 25,
                    magazine: 1,
                    reload: 5.5,
                    firingCycle: 2,
                    fireRate: 8,
                    reserve: 10,
                    minimumRange: 6)
            ],
            catalogTags: VehicleCatalogTag.None);

    public static TankProfile AresO75b { get; } =
        CreateTank(
            name: "O-75b “Ares”",
            commonName: "Ares",
            sourceSlug: "O-75b_%E2%80%9CAres%E2%80%9D",
            faction: Faction.Colonial,
            tankClass: TankClass.SuperTank,
            health: 9250,
            armour: 15650,
            minimumPenetrationPercent: 25,
            maximumPenetrationPercent: 50,
            tracksDisableChance: 0.20,
            fuelTankDisableChance: 0.15,
            weaponDisableChance: 0.10,
            crew: 5,
            fuel: new FuelProfile(600, 30),
            mobility: new MobilityProfile(5, 3.5, CanCrossTrenches: true),
            repair: Repair(9250, 350),
            weapons:
            [
                Weapon(
                    "Double-Barrelled 75mm Cannon",
                    AmmunitionCatalog.SeventyFiveMillimetre,
                    range: 40,
                    magazine: 2,
                    reload: 6,
                    firingCycle: 0.2,
                    fireRate: 19,
                    reserve: 20,
                    reloadIsPerRound: true)
            ],
            catalogTags: VehicleCatalogTag.BattleOrSuperTank);

    public static TankProfile FloodJuggernautMkVII { get; } =
        CreateTank(
            name: "Flood Juggernaut Mk. VII",
            commonName: "Juggernaut",
            sourceSlug: "Flood_Juggernaut_Mk._VII",
            faction: Faction.Warden,
            tankClass: TankClass.BattleTank,
            health: 5100,
            armour: 16250,
            minimumPenetrationPercent: 23,
            maximumPenetrationPercent: 50,
            tracksDisableChance: 0.20,
            fuelTankDisableChance: 0.25,
            weaponDisableChance: 0.15,
            crew: 5,
            fuel: new FuelProfile(600, 33),
            mobility: new MobilityProfile(6.39, 4.47, CanCrossTrenches: true),
            repair: Repair(5100, 220),
            weapons:
            [
                Weapon(
                    "75mm Cannon",
                    AmmunitionCatalog.SeventyFiveMillimetre,
                    range: 35,
                    magazine: 1,
                    reload: 6,
                    firingCycle: 0,
                    fireRate: 10,
                    reserve: 15),
                MachineGun(
                    "Heavy Flamethrower",
                    AmmunitionCatalog.FlameAmmo,
                    range: 18,
                    effectiveRange: 18,
                    magazine: 150,
                    reload: 5.5,
                    fireRate: 300,
                    reserveMagazines: 10)
            ],
            catalogTags: VehicleCatalogTag.BattleOrSuperTank);

    public static TankProfile FloodMkI { get; } =
        CreateTank(
            name: "Flood Mk. I",
            commonName: "Flood",
            sourceSlug: "Flood_Mk._I",
            faction: Faction.Warden,
            tankClass: TankClass.BattleTank,
            health: 5100,
            armour: 15650,
            minimumPenetrationPercent: 25,
            maximumPenetrationPercent: 50,
            tracksDisableChance: 0.35,
            fuelTankDisableChance: 0.25,
            weaponDisableChance: 0.20,
            crew: 5,
            fuel: new FuelProfile(600, 30),
            mobility: new MobilityProfile(7.21, 5.05, CanCrossTrenches: true),
            repair: Repair(5100, 220),
            weapons:
            [
                Weapon(
                    "75mm Cannon",
                    AmmunitionCatalog.SeventyFiveMillimetre,
                    range: 35,
                    magazine: 1,
                    reload: 6,
                    firingCycle: 0,
                    fireRate: 10,
                    reserve: 15),
                MachineGun(
                    "12.7mm Machine Gun",
                    AmmunitionCatalog.TwelvePointSevenMillimetre,
                    range: 40,
                    effectiveRange: 35,
                    magazine: 125,
                    reload: 3.5,
                    fireRate: 300,
                    reserveMagazines: 30,
                    damageMultiplier: 0.64)
            ],
            catalogTags: VehicleCatalogTag.BattleOrSuperTank);

    public static TankProfile FloodMkIXStain { get; } =
        CreateTank(
            name: "Flood Mk. IX Stain",
            commonName: "Stain",
            sourceSlug: "Flood_Mk._IX_Stain",
            faction: Faction.Warden,
            tankClass: TankClass.BattleTank,
            health: 4800,
            armour: 12000,
            minimumPenetrationPercent: 25,
            maximumPenetrationPercent: 50,
            tracksDisableChance: 0.35,
            fuelTankDisableChance: 0.25,
            weaponDisableChance: 0.35,
            crew: 4,
            fuel: new FuelProfile(600, 30),
            mobility: new MobilityProfile(3.65, 2.55, CanCrossTrenches: true),
            repair: Repair(4800, 220),
            weapons:
            [
                Weapon(
                    "150mm Heavy Artillery Cannon",
                    AmmunitionCatalog.OneHundredFiftyMillimetre,
                    range: 250,
                    magazine: 1,
                    reload: 3,
                    firingCycle: 3,
                    fireRate: 20,
                    reserve: 3,
                    minimumRange: 120)
            ],
            catalogTags: VehicleCatalogTag.BattleOrSuperTank);

    public static TankProfile NobleFirebrandMkXVII { get; } =
        CreateTank(
            name: "Noble Firebrand Mk. XVII",
            commonName: "Firebrand",
            sourceSlug: "Noble_Firebrand_Mk._XVII",
            faction: Faction.Warden,
            tankClass: TankClass.DestroyerTank,
            health: 2200,
            armour: 17650,
            minimumPenetrationPercent: 22,
            maximumPenetrationPercent: 50,
            tracksDisableChance: 0.20,
            fuelTankDisableChance: 0.45,
            weaponDisableChance: 0.20,
            crew: 3,
            fuel: new FuelProfile(325, 15.75),
            mobility: new MobilityProfile(3.94, 3.94, CanCrossTrenches: true),
            repair: Repair(2200, 150),
            weapons:
            [
                MachineGun(
                    "Heavy Flamethrower",
                    AmmunitionCatalog.FlameAmmo,
                    range: 18,
                    effectiveRange: 18,
                    magazine: 150,
                    reload: 5.5,
                    fireRate: 300,
                    reserveMagazines: 10)
            ],
            catalogTags: VehicleCatalogTag.None);

    public static TankProfile DevittIronhideMkIV { get; } =
        CreateTank(
            name: "Devitt Ironhide Mk. IV",
            commonName: "Ironhide",
            sourceSlug: "Devitt_Ironhide_Mk._IV",
            faction: Faction.Warden,
            tankClass: TankClass.LightTank,
            health: 1950,
            armour: 14000,
            minimumPenetrationPercent: 30,
            maximumPenetrationPercent: 67,
            tracksDisableChance: 0.25,
            fuelTankDisableChance: 0.20,
            weaponDisableChance: 0.20,
            crew: 3,
            fuel: new FuelProfile(300, 13.5),
            mobility: new MobilityProfile(7.72, 5.40, CanCrossTrenches: true),
            repair: Repair(1950, 135),
            weapons:
            [
                Weapon(
                    "40mm Cannon",
                    AmmunitionCatalog.FortyMillimetre,
                    range: 40,
                    magazine: 1,
                    reload: 5,
                    firingCycle: 2,
                    fireRate: 8.6,
                    reserve: 35)
            ],
            catalogTags: VehicleCatalogTag.None);

    public static TankProfile DevittMkIII { get; } =
        CreateTank(
            name: "Devitt Mk. III",
            commonName: "Devitt",
            sourceSlug: "Devitt_Mk._III",
            faction: Faction.Warden,
            tankClass: TankClass.LightTank,
            health: 1950,
            armour: 10000,
            minimumPenetrationPercent: 30,
            maximumPenetrationPercent: 67,
            tracksDisableChance: 0.30,
            fuelTankDisableChance: 0.25,
            weaponDisableChance: 0.20,
            crew: 3,
            fuel: new FuelProfile(300, 11.25),
            mobility: new MobilityProfile(8.27, 5.79, CanCrossTrenches: true),
            repair: Repair(1950, 135),
            weapons:
            [
                Weapon(
                    "40mm Cannon",
                    AmmunitionCatalog.FortyMillimetre,
                    range: 40,
                    magazine: 1,
                    reload: 5,
                    firingCycle: 2,
                    fireRate: 8.6,
                    reserve: 35)
            ],
            catalogTags: VehicleCatalogTag.None);

    public static TankProfile DevittCaineMkIVMmr { get; } =
        CreateTank(
            name: "Devitt-Caine Mk. IV MMR",
            commonName: "MMR",
            sourceSlug: "Devitt-Caine_Mk._IV_MMR",
            faction: Faction.Warden,
            tankClass: TankClass.LightTank,
            health: 1950,
            armour: 10000,
            minimumPenetrationPercent: 30,
            maximumPenetrationPercent: 67,
            tracksDisableChance: 0.30,
            fuelTankDisableChance: 0.25,
            weaponDisableChance: 0.20,
            crew: 3,
            fuel: new FuelProfile(300, 15.75),
            mobility: new MobilityProfile(8.27, 5.79, CanCrossTrenches: true),
            repair: Repair(1950, 135),
            weapons:
            [
                MultiAmmoWeapon(
                    "Mortar",
                    [
                        AmmunitionCatalog.MortarShell,
                        AmmunitionCatalog.ShrapnelMortarShell,
                        AmmunitionCatalog.MortarFlareShell,
                        AmmunitionCatalog.IncendiaryMortarShell
                    ],
                    range: 80,
                    effectiveRange: 80,
                    magazine: 1,
                    reload: 3.5,
                    firingCycle: 1.5,
                    fireRate: 12,
                    reserve: 15,
                    minimumRange: 45)
            ],
            catalogTags: VehicleCatalogTag.None);

    public static TankProfile SharkeyDevittBirdeaterMkI { get; } =
        CreateTank(
            name: "Sharkey-Devitt Birdeater Mk. I",
            commonName: "Birdeater",
            sourceSlug: "Sharkey-Devitt_Birdeater_Mk._I",
            faction: Faction.Warden,
            tankClass: TankClass.LightTank,
            health: 1950,
            armour: 9100,
            minimumPenetrationPercent: 33,
            maximumPenetrationPercent: 67,
            tracksDisableChance: 0.30,
            fuelTankDisableChance: 0.20,
            weaponDisableChance: 0.25,
            crew: 2,
            fuel: new FuelProfile(325, 9),
            mobility: new MobilityProfile(8.27, 5.79, CanCrossTrenches: true),
            repair: Repair(1950, 135),
            weapons:
            [
                Weapon(
                    "Twin-Barrel Anti-Air Cannon",
                    AmmunitionCatalog.AbsolAntiAircraftRounds,
                    range: 25,
                    magazine: 6,
                    reload: 5,
                    firingCycle: 1.5,
                    fireRate: 9.2,
                    reserve: 5,
                    reserveUnit: DedicatedAmmoStorageUnit.Magazines)
            ],
            catalogTags: VehicleCatalogTag.None);

    public static TankProfile KingGallantMkII { get; } =
        CreateTank(
            name: "King Gallant Mk. II",
            commonName: "Gallant",
            sourceSlug: "King_Gallant_Mk._II",
            faction: Faction.Warden,
            tankClass: TankClass.ScoutTank,
            health: 1350,
            armour: 8500,
            minimumPenetrationPercent: 50,
            maximumPenetrationPercent: 90,
            tracksDisableChance: 0.20,
            fuelTankDisableChance: 0.40,
            weaponDisableChance: 0.20,
            crew: 2,
            fuel: new FuelProfile(350, 15.75),
            mobility: new MobilityProfile(6.53, 4.57),
            repair: Repair(1350, 100),
            weapons:
            [
                Weapon(
                    "30mm Cannon",
                    AmmunitionCatalog.ThirtyMillimetre,
                    range: 35,
                    magazine: 1,
                    reload: 5,
                    firingCycle: 2,
                    fireRate: 8.6,
                    reserve: 40)
            ],
            catalogTags: VehicleCatalogTag.None);

    public static TankProfile KingJesterMkI1 { get; } =
        CreateTank(
            name: "King Jester Mk. I-1",
            commonName: "Jester",
            sourceSlug: "King_Jester_Mk._I-1",
            faction: Faction.Warden,
            tankClass: TankClass.ScoutTank,
            health: 1350,
            armour: 6500,
            minimumPenetrationPercent: 50,
            maximumPenetrationPercent: 90,
            tracksDisableChance: 0.30,
            fuelTankDisableChance: 0.40,
            weaponDisableChance: 0.20,
            crew: 2,
            fuel: new FuelProfile(350, 13.5),
            mobility: new MobilityProfile(6.67, 4.67),
            repair: Repair(1350, 100),
            weapons:
            [
                Weapon(
                    "Shatter Missile Battery",
                    AmmunitionCatalog.ShatterMissile,
                    range: 40,
                    magazine: 4,
                    reload: 5,
                    firingCycle: 0.4,
                    fireRate: 11,
                    reserve: 1,
                    reloadIsPerRound: true,
                    minimumRange: 20)
            ],
            catalogTags: VehicleCatalogTag.None);

    public static TankProfile KingSpireMkI { get; } =
        CreateTank(
            name: "King Spire Mk. I",
            commonName: "Spire",
            sourceSlug: "King_Spire_Mk._I",
            faction: Faction.Warden,
            tankClass: TankClass.ScoutTank,
            health: 1350,
            armour: 8000,
            minimumPenetrationPercent: 50,
            maximumPenetrationPercent: 90,
            tracksDisableChance: 0.25,
            fuelTankDisableChance: 0.40,
            weaponDisableChance: 0.20,
            crew: 2,
            fuel: new FuelProfile(350, 9),
            mobility: new MobilityProfile(7.21, 5.05),
            repair: Repair(1350, 100),
            weapons:
            [
                MachineGun(
                    "12.7mm Machine Gun",
                    AmmunitionCatalog.TwelvePointSevenMillimetre,
                    range: 40,
                    effectiveRange: 35,
                    magazine: 125,
                    reload: 3.5,
                    fireRate: 300,
                    reserveMagazines: 30,
                    damageMultiplier: 0.64)
            ],
            catalogTags: VehicleCatalogTag.None);

    public static TankProfile CullenPredatorMkIII { get; } =
        CreateTank(
            name: "Cullen Predator Mk. III",
            commonName: "Predator",
            sourceSlug: "Cullen_Predator_Mk._III",
            faction: Faction.Warden,
            tankClass: TankClass.SuperTank,
            health: 12000,
            armour: 17650,
            minimumPenetrationPercent: 22,
            maximumPenetrationPercent: 50,
            tracksDisableChance: 0.20,
            fuelTankDisableChance: 0.10,
            weaponDisableChance: 0.15,
            crew: 6,
            fuel: new FuelProfile(600, 30),
            mobility: new MobilityProfile(7.21, 5.05, CanCrossTrenches: true),
            repair: Repair(12000, 235),
            weapons:
            [
                Weapon(
                    "94.5mm Cannon",
                    AmmunitionCatalog.NinetyFourPointFiveMillimetre,
                    range: 40,
                    magazine: 1,
                    reload: 6,
                    firingCycle: 2,
                    fireRate: 10,
                    reserve: 18,
                    damageMultiplier: 1.25),
                MultiAmmoWeapon(
                    "Left Quad Grenade Launcher",
                    [
                        AmmunitionCatalog.TremolaGrenade,
                        AmmunitionCatalog.SmokeGrenade,
                        AmmunitionCatalog.GreenAshGrenade,
                        AmmunitionCatalog.HarpaFragmentationGrenade,
                        AmmunitionCatalog.VarsiAntiTankGrenade
                    ],
                    range: 30,
                    effectiveRange: 30,
                    magazine: 4,
                    reload: 3,
                    firingCycle: 0.75,
                    fireRate: 16,
                    reserve: 30,
                    reloadIsPerRound: true),
                MultiAmmoWeapon(
                    "Right Quad Grenade Launcher",
                    [
                        AmmunitionCatalog.TremolaGrenade,
                        AmmunitionCatalog.SmokeGrenade,
                        AmmunitionCatalog.GreenAshGrenade,
                        AmmunitionCatalog.HarpaFragmentationGrenade,
                        AmmunitionCatalog.VarsiAntiTankGrenade
                    ],
                    range: 30,
                    effectiveRange: 30,
                    magazine: 4,
                    reload: 3,
                    firingCycle: 0.75,
                    fireRate: 16,
                    reserve: 30,
                    reloadIsPerRound: true)
            ],
            catalogTags: VehicleCatalogTag.BattleOrSuperTank);

    private static RepairProfile Repair(double health, int materials) =>
        new(materials, health / materials);

    private static WeaponProfile MachineGun(
        string name,
        AmmoProfile ammunition,
        double range,
        double effectiveRange,
        int magazine,
        double reload,
        double fireRate,
        int reserveMagazines,
        double damageMultiplier = 1) =>
        Weapon(
            name,
            ammunition,
            range,
            magazine,
            reload,
            60d / fireRate,
            fireRate,
            reserveMagazines,
            effectiveRange,
            DedicatedAmmoStorageUnit.Magazines,
            damageMultiplier: damageMultiplier);

    private static WeaponProfile MultiAmmoWeapon(
        string name,
        IReadOnlyList<AmmoProfile> ammunition,
        double range,
        double effectiveRange,
        int magazine,
        double reload,
        double firingCycle,
        double fireRate,
        int reserve,
        bool reloadIsPerRound = false,
        double minimumRange = 0) =>
        new(
            Name: name,
            CompatibleAmmunition: ammunition,
            EffectiveRangeMetres: effectiveRange,
            MaximumRangeMetres: range,
            MagazineCapacity: magazine,
            ReloadSeconds: reload,
            FiringCycleSeconds: firingCycle,
            FireRateRoundsPerMinute: fireRate,
            DedicatedAmmoCapacity: reserve,
            DedicatedAmmoUnit: DedicatedAmmoStorageUnit.Rounds,
            ReloadIsPerRound: reloadIsPerRound,
            MinimumRangeMetres: minimumRange);
}
