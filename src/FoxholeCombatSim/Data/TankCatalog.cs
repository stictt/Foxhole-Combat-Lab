using FoxholeCombatSim.Domain;

namespace FoxholeCombatSim.Data;

/// <summary>
/// Combat profiles based on Foxhole Wiki and Siege Camp balance notes.
/// </summary>
public static partial class TankCatalog
{
    private static readonly DateOnly VerificationDate = new(2026, 7, 26);
    private static readonly DateOnly Update68NotesDate = new(2026, 12, 7);

    public static TankProfile SilverhandMkIV { get; } = CreateSilverhand();

    public static TankProfile SilverhandLordscarMkX { get; } = CreateLordscar();

    public static TankProfile Nemesis90Tv { get; } = CreateNemesis();

    public static TankProfile Falchion85Kb { get; } = CreateFalchion();

    public static TankProfile Spatha85Ka { get; } = CreateSpatha();

    public static TankProfile Talos85Vg { get; } = CreateTalos();

    public static TankProfile Bardiche86Ka { get; } = CreateBardiche();

    public static TankProfile Ranseur86Kc { get; } = CreateRanseur();

    public static TankProfile GallagherBrigandMkI { get; } = CreateBrigand();

    public static TankProfile GallagherThornfallMkVI { get; } = CreateThornfall();

    public static TankProfile GallagherHighwaymanMkIII { get; } = CreateHighwayman();

    public static TankProfile GallagherOutlawMkII { get; } = CreateOutlaw();

    public static TankProfile NobleWidowMkXIV { get; } = CreateNobleWidow();

    private static readonly Lazy<IReadOnlyList<TankProfile>> AllProfiles =
        new(CreateAllProfiles);

    private static readonly Lazy<IReadOnlyList<TankProfile>> ColonialProfiles =
        new(() => All
            .Where(tank => tank.Faction == Faction.Colonial)
            .ToArray());

    private static readonly Lazy<IReadOnlyList<TankProfile>> WardenProfiles =
        new(() => All
            .Where(tank => tank.Faction == Faction.Warden)
            .ToArray());

    public static IReadOnlyList<TankProfile> All => AllProfiles.Value;

    public static IReadOnlyList<TankProfile> Colonials =>
        ColonialProfiles.Value;

    public static IReadOnlyList<TankProfile> Wardens =>
        WardenProfiles.Value;

    private static IReadOnlyList<TankProfile> CreateAllProfiles() =>
    [
        SilverhandMkIV,
        SilverhandLordscarMkX,
        Nemesis90Tv,
        Falchion85Kb,
        Spatha85Ka,
        Talos85Vg,
        Bardiche86Ka,
        Ranseur86Kc,
        GallagherBrigandMkI,
        GallagherThornfallMkVI,
        GallagherHighwaymanMkIII,
        GallagherOutlawMkII,
        NobleWidowMkXIV,
        SilverhandChieftainMkVI,
        Lance25Hasta,
        Lance36,
        Lance46Sarissa,
        ScorpionHc2,
        PelekysH10,
        VulcanH19,
        HatchetH5,
        KranescaH8,
        SagarisHa1,
        BallistaHc7,
        AresO75b,
        FloodJuggernautMkVII,
        FloodMkI,
        FloodMkIXStain,
        NobleFirebrandMkXVII,
        DevittIronhideMkIV,
        DevittMkIII,
        DevittCaineMkIVMmr,
        SharkeyDevittBirdeaterMkI,
        KingGallantMkII,
        KingJesterMkI1,
        KingSpireMkI,
        CullenPredatorMkIII
    ];

    private static TankProfile CreateSilverhand() =>
        CreateTank(
            name: "Silverhand - Mk. IV",
            commonName: "Silverhand",
            sourceSlug: "Silverhand_-_Mk._IV",
            faction: Faction.Warden,
            tankClass: TankClass.AssaultTank,
            health: 3100,
            armour: 17000,
            minimumPenetrationPercent: 25,
            maximumPenetrationPercent: 67,
            tracksDisableChance: 0.25,
            fuelTankDisableChance: 0.20,
            weaponDisableChance: 0.20,
            crew: 4,
            fuel: new FuelProfile(325, 13.5),
            mobility: new MobilityProfile(7.75, 5.42, CanCrossTrenches: true),
            repair: new RepairProfile(173, 18),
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
                    reserve: 35),
                Weapon(
                    "68mm Cannon",
                    AmmunitionCatalog.SixtyEightMillimetre,
                    range: 35,
                    magazine: 2,
                    // The 1.68 notes confirm the two-round reload. Timings are carried over from 1.67.
                    reload: 4.5,
                    firingCycle: 2,
                    fireRate: 120d / (4.5 + 2 * 2),
                    reserve: 35)
            ],
            verifiedOn: Update68NotesDate);

    private static TankProfile CreateLordscar() =>
        CreateTank(
            name: "Silverhand Lordscar - Mk. X",
            commonName: "Lordscar",
            sourceSlug: "Silverhand_Lordscar_-_Mk._X",
            faction: Faction.Warden,
            tankClass: TankClass.AssaultTank,
            health: 3100,
            armour: 14500,
            minimumPenetrationPercent: 28,
            maximumPenetrationPercent: 67,
            tracksDisableChance: 0.30,
            fuelTankDisableChance: 0.20,
            weaponDisableChance: 0.20,
            crew: 4,
            fuel: new FuelProfile(375, 13.5),
            mobility: new MobilityProfile(7.75, 5.42, CanCrossTrenches: true),
            repair: new RepairProfile(207, 15),
            weapons:
            [
                LoaderCannon(
                    "94.5mm Cannon",
                    AmmunitionCatalog.NinetyFourPointFiveMillimetre,
                    range: 40,
                    fireRate: 10,
                    reserve: 12,
                    damageMultiplier: 0.686)
            ],
            verifiedOn: Update68NotesDate);

    private static TankProfile CreateNemesis() =>
        CreateTank(
            name: "90T-v “Nemesis”",
            commonName: "Nemesis",
            sourceSlug: "90T-v_%E2%80%9CNemesis%E2%80%9D",
            faction: Faction.Colonial,
            tankClass: TankClass.AssaultTank,
            health: 3650,
            armour: 10500,
            minimumPenetrationPercent: 33,
            maximumPenetrationPercent: 67,
            tracksDisableChance: 0.10,
            fuelTankDisableChance: 0.25,
            weaponDisableChance: 0.25,
            crew: 4,
            fuel: new FuelProfile(300, 11.25),
            mobility: new MobilityProfile(8.45, 5.07, CanCrossTrenches: true),
            repair: new RepairProfile(166, 22),
            weapons:
            [
                Weapon(
                    "68mm Cannon",
                    AmmunitionCatalog.SixtyEightMillimetre,
                    range: 40,
                    magazine: 1,
                    reload: 5,
                    firingCycle: 2,
                    fireRate: 8.6,
                    reserve: 45),
                Weapon(
                    "Quad Grenade Launcher",
                    AmmunitionCatalog.TremolaGrenade,
                    range: 30,
                    magazine: 4,
                    reload: 3,
                    firingCycle: 0.5,
                    fireRate: 17.1,
                    reserve: 20,
                    reloadIsPerRound: true)
            ]);

    private static TankProfile CreateFalchion() =>
        CreateTank(
            name: "85K-b “Falchion”",
            commonName: "Falchion",
            sourceSlug: "85K-b_%E2%80%9CFalchion%E2%80%9D",
            faction: Faction.Colonial,
            tankClass: TankClass.AssaultTank,
            health: 3650,
            armour: 12725,
            minimumPenetrationPercent: 33,
            maximumPenetrationPercent: 67,
            tracksDisableChance: 0.25,
            fuelTankDisableChance: 0.25,
            weaponDisableChance: 0.25,
            crew: 3,
            fuel: new FuelProfile(325, 13.5),
            mobility: new MobilityProfile(7.62, 5.33, CanCrossTrenches: true),
            repair: new RepairProfile(174, 21),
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
                    reserve: 45)
            ]);

    private static TankProfile CreateSpatha() =>
        CreateTank(
            name: "85K-a “Spatha”",
            commonName: "Spatha",
            sourceSlug: "85K-a_%E2%80%9CSpatha%E2%80%9D",
            faction: Faction.Colonial,
            tankClass: TankClass.AssaultTank,
            health: 3650,
            // Siege Camp gives an approximate +27% over the previous 10,500.
            armour: 13300,
            minimumPenetrationPercent: 33,
            maximumPenetrationPercent: 67,
            tracksDisableChance: 0.25,
            fuelTankDisableChance: 0.25,
            weaponDisableChance: 0.20,
            crew: 3,
            fuel: new FuelProfile(325, 13.5),
            mobility: new MobilityProfile(7.62, 5.33, CanCrossTrenches: true),
            repair: new RepairProfile(166, 22),
            weapons:
            [
                Weapon(
                    "40mm Cannon",
                    AmmunitionCatalog.FortyMillimetre,
                    range: 40,
                    magazine: 1,
                    reload: 3.5,
                    firingCycle: 1.5,
                    fireRate: 12,
                    reserve: 45,
                    damageMultiplier: 1.2)
            ],
            verifiedOn: Update68NotesDate);

    private static TankProfile CreateTalos() =>
        CreateTank(
            name: "85V-g “Talos”",
            commonName: "Talos",
            sourceSlug: "85V-g_%E2%80%9CTalos%E2%80%9D",
            faction: Faction.Colonial,
            tankClass: TankClass.AssaultTank,
            health: 4000,
            armour: 13550,
            minimumPenetrationPercent: 33,
            maximumPenetrationPercent: 67,
            tracksDisableChance: 0.25,
            fuelTankDisableChance: 0.25,
            weaponDisableChance: 0.25,
            crew: 4,
            fuel: new FuelProfile(325, 22.5),
            mobility: new MobilityProfile(3.94, 2.76, CanCrossTrenches: true),
            repair: new RepairProfile(174, 23),
            weapons:
            [
                LoaderCannon(
                    "75mm Cannon",
                    AmmunitionCatalog.SeventyFiveMillimetre,
                    range: 37.5,
                    fireRate: 10,
                    reserve: 12)
            ],
            verifiedOn: Update68NotesDate);

    private static TankProfile CreateBardiche() =>
        CreateTank(
            name: "86K-a “Bardiche”",
            commonName: "Bardiche",
            sourceSlug: "86K-a_%E2%80%9CBardiche%E2%80%9D",
            faction: Faction.Colonial,
            tankClass: TankClass.AssaultTank,
            health: 4000,
            armour: 15650,
            minimumPenetrationPercent: 23,
            maximumPenetrationPercent: 67,
            tracksDisableChance: 0.25,
            fuelTankDisableChance: 0.25,
            weaponDisableChance: 0.15,
            crew: 3,
            fuel: new FuelProfile(375, 15.75),
            mobility: new MobilityProfile(6.53, 4.57, CanCrossTrenches: true),
            repair: new RepairProfile(200, 20),
            weapons:
            [
                Weapon(
                    "68mm Short-Barrel Cannon",
                    AmmunitionCatalog.SixtyEightMillimetre,
                    range: 35,
                    magazine: 2,
                    reload: 4.5,
                    firingCycle: 0.8,
                    fireRate: 11.3,
                    reserve: 45,
                    reloadIsPerRound: true),
                Weapon(
                    "12.7mm Coaxial Machine Gun",
                    AmmunitionCatalog.TwelvePointSevenMillimetre,
                    range: 45,
                    effectiveRange: 40,
                    magazine: 75,
                    reload: 5.5,
                    firingCycle: 60d / 200,
                    fireRate: 200,
                    reserve: 30,
                    reserveUnit: DedicatedAmmoStorageUnit.Magazines)
            ],
            verifiedOn: Update68NotesDate);

    private static TankProfile CreateRanseur() =>
        CreateTank(
            name: "86K-c “Ranseur”",
            commonName: "Ranseur",
            sourceSlug: "86K-c_%E2%80%9CRanseur%E2%80%9D",
            faction: Faction.Colonial,
            tankClass: TankClass.AssaultTank,
            health: 4000,
            armour: 15650,
            minimumPenetrationPercent: 23,
            maximumPenetrationPercent: 67,
            tracksDisableChance: 0.25,
            fuelTankDisableChance: 0.25,
            weaponDisableChance: 0.25,
            crew: 3,
            fuel: new FuelProfile(375, 15.75),
            mobility: new MobilityProfile(6.53, 4.57, CanCrossTrenches: true),
            repair: new RepairProfile(174, 23),
            weapons:
            [
                Weapon(
                    "Quad Mounted RPG Launcher",
                    AmmunitionCatalog.Rpg,
                    range: 40,
                    magazine: 4,
                    reload: 5.5,
                    firingCycle: 0.5,
                    fireRate: 10,
                    reserve: 40,
                    reloadIsPerRound: true),
                Weapon(
                    "12.7mm Machine Gun",
                    AmmunitionCatalog.TwelvePointSevenMillimetre,
                    range: 40,
                    effectiveRange: 35,
                    magazine: 200,
                    reload: 4.5,
                    firingCycle: 60d / 240,
                    fireRate: 240,
                    reserve: 30,
                    reserveUnit: DedicatedAmmoStorageUnit.Magazines,
                    damageMultiplier: 1.2)
            ]);

    private static TankProfile CreateBrigand() =>
        CreateTank(
            name: "Gallagher Brigand Mk. I",
            commonName: "Brigand",
            sourceSlug: "Gallagher_Brigand_Mk._I",
            faction: Faction.Warden,
            tankClass: TankClass.CruiserTank,
            health: 2950,
            armour: 11000,
            minimumPenetrationPercent: 33,
            maximumPenetrationPercent: 67,
            tracksDisableChance: 0.25,
            fuelTankDisableChance: 0.30,
            weaponDisableChance: 0.20,
            crew: 3,
            fuel: new FuelProfile(300, 9, 54),
            mobility: new MobilityProfile(6.67, 4.67, 9.6, 6.5, true),
            repair: new RepairProfile(156, 19),
            weapons:
            [
                Weapon(
                    "30mm Cannon",
                    AmmunitionCatalog.ThirtyMillimetre,
                    range: 40,
                    magazine: 3,
                    reload: 2.5,
                    firingCycle: 1.5,
                    fireRate: 15,
                    reserve: 60,
                    reloadIsPerRound: true),
                Weapon(
                    "7.92mm Machine Gun",
                    AmmunitionCatalog.SevenPointNineTwoMillimetre,
                    range: 40,
                    magazine: 30,
                    reload: 2.5,
                    firingCycle: 60d / 240,
                    fireRate: 240,
                    reserve: 40,
                    reserveUnit: DedicatedAmmoStorageUnit.Magazines)
            ]);

    private static TankProfile CreateThornfall() =>
        CreateTank(
            name: "Gallagher Thornfall Mk. VI",
            commonName: "Bonelaw",
            sourceSlug: "Gallagher_Thornfall_Mk._VI",
            faction: Faction.Warden,
            tankClass: TankClass.CruiserTank,
            health: 2650,
            armour: 11000,
            minimumPenetrationPercent: 33,
            maximumPenetrationPercent: 67,
            tracksDisableChance: 0.20,
            fuelTankDisableChance: 0.30,
            weaponDisableChance: 0.35,
            crew: 3,
            fuel: new FuelProfile(300, 9, 54),
            mobility: new MobilityProfile(6.67, 4.67, 9.6, 6.5, true),
            repair: new RepairProfile(156, 17),
            weapons:
            [
                Weapon(
                    "Bonesaw Mortar Launchers",
                    AmmunitionCatalog.ArcRpg,
                    range: 30,
                    magazine: 8,
                    reload: 5.5,
                    firingCycle: 0.8,
                    fireRate: 8.5,
                    reserve: 24,
                    reloadIsPerRound: true),
                Weapon(
                    "7.92mm Machine Gun",
                    AmmunitionCatalog.SevenPointNineTwoMillimetre,
                    range: 40,
                    magazine: 50,
                    reload: 4,
                    firingCycle: 60d / 340,
                    fireRate: 340,
                    reserve: 40,
                    reserveUnit: DedicatedAmmoStorageUnit.Magazines)
            ]);

    private static TankProfile CreateHighwayman() =>
        CreateTank(
            name: "Gallagher Highwayman Mk. III",
            commonName: "Highwayman",
            sourceSlug: "Gallagher_Highwayman_Mk._III",
            faction: Faction.Warden,
            tankClass: TankClass.CruiserTank,
            health: 2950,
            armour: 11000,
            minimumPenetrationPercent: 33,
            maximumPenetrationPercent: 67,
            tracksDisableChance: 0.20,
            fuelTankDisableChance: 0.30,
            weaponDisableChance: 0.20,
            crew: 3,
            fuel: new FuelProfile(300, 9, 54),
            mobility: new MobilityProfile(6.67, 4.67, 9.6, 6.5, true),
            repair: new RepairProfile(156, 19),
            weapons:
            [
                Weapon(
                    "Dual 14.5mm Cannon",
                    AmmunitionCatalog.FourteenPointFiveMillimetre,
                    range: 45,
                    effectiveRange: 40,
                    magazine: 16,
                    reload: 5,
                    firingCycle: 60d / 120,
                    fireRate: 120,
                    reserve: 40,
                    reserveUnit: DedicatedAmmoStorageUnit.Magazines),
                Weapon(
                    "12.7mm Machine Gun",
                    AmmunitionCatalog.TwelvePointSevenMillimetre,
                    range: 40,
                    effectiveRange: 35,
                    magazine: 125,
                    reload: 3.5,
                    firingCycle: 60d / 240,
                    fireRate: 240,
                    reserve: 30,
                    reserveUnit: DedicatedAmmoStorageUnit.Magazines)
            ]);

    private static TankProfile CreateOutlaw() =>
        CreateTank(
            name: "Gallagher Outlaw Mk. II",
            commonName: "Outlaw",
            sourceSlug: "Gallagher_Outlaw_Mk._II",
            faction: Faction.Warden,
            tankClass: TankClass.CruiserTank,
            health: 2950,
            armour: 11000,
            minimumPenetrationPercent: 33,
            maximumPenetrationPercent: 67,
            tracksDisableChance: 0.20,
            fuelTankDisableChance: 0.30,
            weaponDisableChance: 0.20,
            crew: 4,
            fuel: new FuelProfile(300, 9, 54),
            mobility: new MobilityProfile(6.67, 4.67, 9.6, 6.5, true),
            repair: new RepairProfile(156, 19),
            weapons:
            [
                Weapon(
                    "40mm Long Barrel Cannon",
                    AmmunitionCatalog.FortyMillimetre,
                    range: 45,
                    magazine: 1,
                    reload: 5,
                    firingCycle: 2,
                    fireRate: 8.57,
                    reserve: 40,
                    damageMultiplier: 1.2),
                Weapon(
                    "7.92mm Hull Machine Gun",
                    AmmunitionCatalog.SevenPointNineTwoMillimetre,
                    range: 40,
                    magazine: 50,
                    reload: 4,
                    firingCycle: 60d / 340,
                    fireRate: 340,
                    reserve: 40,
                    reserveUnit: DedicatedAmmoStorageUnit.Magazines)
            ]);

    private static TankProfile CreateNobleWidow() =>
        CreateTank(
            name: "Noble Widow MK. XIV",
            commonName: "Noble Widow",
            sourceSlug: "Noble_Widow_MK._XIV",
            faction: Faction.Warden,
            tankClass: TankClass.DestroyerTank,
            health: 2200,
            armour: 17650,
            minimumPenetrationPercent: 22,
            maximumPenetrationPercent: 50,
            tracksDisableChance: 0.23,
            fuelTankDisableChance: 0.40,
            weaponDisableChance: 0.20,
            crew: 3,
            fuel: new FuelProfile(350, 21),
            // Approximate +40% over 3.94 m/s, using the existing road/off-road ratio.
            mobility: new MobilityProfile(5.5, 5.5, CanCrossTrenches: true),
            repair: new RepairProfile(158, 14),
            weapons:
            [
                Weapon(
                    "68mm Cannon",
                    AmmunitionCatalog.SixtyEightMillimetre,
                    range: 40,
                    magazine: 1,
                    reload: 4.5,
                    firingCycle: 2,
                    fireRate: 9.2,
                    reserve: 50,
                    damageMultiplier: 1.325)
            ],
            verifiedOn: Update68NotesDate);

    private static TankProfile CreateTank(
        string name,
        string commonName,
        string sourceSlug,
        Faction faction,
        TankClass tankClass,
        double health,
        double armour,
        double minimumPenetrationPercent,
        double maximumPenetrationPercent,
        double tracksDisableChance,
        double fuelTankDisableChance,
        double weaponDisableChance,
        int crew,
        FuelProfile fuel,
        MobilityProfile mobility,
        RepairProfile repair,
        IReadOnlyList<WeaponProfile> weapons,
        VehicleResistanceType resistanceType =
            VehicleResistanceType.HeavyArmour,
        VehicleCatalogTag catalogTags = VehicleCatalogTag.MainBattleTank,
        DateOnly? verifiedOn = null,
        double disableThresholdPercent = 0.30)
    {
        var tank = new TankProfile(
            Name: name,
            CommonName: commonName,
            GameVersion: GameData.Version,
            VerifiedOn: verifiedOn ?? VerificationDate,
            Source: new Uri($"https://foxhole.wiki.gg/wiki/{sourceSlug}"),
            Faction: faction,
            Class: tankClass,
            Durability: new ArmouredVehicleProfile(
                Name: name,
                MaximumHealth: health,
                MaximumArmour: armour,
                BasePenetrationChancePercent: minimumPenetrationPercent,
                MaximumPenetrationChancePercent: maximumPenetrationPercent),
            DisableThresholdPercent: disableThresholdPercent,
            Resistances: ResistanceCatalog.Get(resistanceType),
            SubsystemDisableChances: new Dictionary<VehicleSubsystem, double>
            {
                [VehicleSubsystem.Tracks] = tracksDisableChance,
                [VehicleSubsystem.FuelTank] = fuelTankDisableChance,
                [VehicleSubsystem.TurretOrCannon] = weaponDisableChance
            },
            CrewSize: crew,
            Fuel: fuel,
            Mobility: mobility,
            Repair: repair,
            Weapons: weapons,
            CatalogTags: catalogTags);

        tank.Validate();
        return tank;
    }

    // For a single-round gun with a separate loader, the published cadence
    // is the complete cycle. The simulation treats the interval as one reload.
    private static WeaponProfile LoaderCannon(
        string name,
        AmmoProfile ammunition,
        double range,
        double fireRate,
        int reserve,
        double damageMultiplier = 1,
        double minimumRange = 0) =>
        Weapon(
            name,
            ammunition,
            range,
            magazine: 1,
            reload: 60 / fireRate,
            firingCycle: 0,
            fireRate: fireRate,
            reserve: reserve,
            damageMultiplier: damageMultiplier,
            minimumRange: minimumRange);

    private static WeaponProfile Weapon(
        string name,
        AmmoProfile ammunition,
        double range,
        int magazine,
        double reload,
        double firingCycle,
        double fireRate,
        int reserve,
        double? effectiveRange = null,
        DedicatedAmmoStorageUnit reserveUnit = DedicatedAmmoStorageUnit.Rounds,
        bool reloadIsPerRound = false,
        double damageMultiplier = 1,
        double minimumRange = 0) =>
        new(
            Name: name,
            CompatibleAmmunition: [ammunition],
            EffectiveRangeMetres: effectiveRange ?? range,
            MaximumRangeMetres: range,
            MagazineCapacity: magazine,
            ReloadSeconds: reload,
            FiringCycleSeconds: firingCycle,
            FireRateRoundsPerMinute: fireRate,
            DedicatedAmmoCapacity: reserve,
            DedicatedAmmoUnit: reserveUnit,
            ReloadIsPerRound: reloadIsPerRound,
            DamageMultiplier: damageMultiplier,
            MinimumRangeMetres: minimumRange);
}
