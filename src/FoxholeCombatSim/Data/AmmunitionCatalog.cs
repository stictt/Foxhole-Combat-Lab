using FoxholeCombatSim.Domain;

namespace FoxholeCombatSim.Data;

public static class AmmunitionCatalog
{
    public static AmmoProfile ThirtyMillimetre { get; } = new(
        Name: "30mm",
        DamageType: DamageType.Explosive,
        MinimumRawDamage: 400,
        MaximumRawDamage: 400,
        PenetrationMultiplier: 1,
        RequiresTankArmourPenetration: true,
        DegradesTankArmour: true,
        CanDisableSubsystems: true,
        IsArmouredCombatAmmunition: true);

    public static AmmoProfile FortyMillimetre { get; } = new(
        Name: "40mm",
        DamageType: DamageType.Explosive,
        MinimumRawDamage: 600,
        MaximumRawDamage: 600,
        PenetrationMultiplier: 1,
        RequiresTankArmourPenetration: true,
        DegradesTankArmour: true,
        CanDisableSubsystems: true,
        IsArmouredCombatAmmunition: true);

    public static AmmoProfile SixtyEightMillimetre { get; } = new(
        Name: "68mm",
        DamageType: DamageType.ArmourPiercing,
        MinimumRawDamage: 600,
        MaximumRawDamage: 600,
        PenetrationMultiplier: 1.5,
        RequiresTankArmourPenetration: true,
        DegradesTankArmour: true,
        CanDisableSubsystems: true,
        IsArmouredCombatAmmunition: true);

    public static AmmoProfile SeventyFiveMillimetre { get; } = new(
        Name: "75mm",
        DamageType: DamageType.Explosive,
        MinimumRawDamage: 1750,
        MaximumRawDamage: 1750,
        PenetrationMultiplier: 1.5,
        RequiresTankArmourPenetration: true,
        DegradesTankArmour: true,
        CanDisableSubsystems: true,
        IsArmouredCombatAmmunition: true);

    public static AmmoProfile NinetyFourPointFiveMillimetre { get; } = new(
        Name: "94.5mm",
        DamageType: DamageType.ArmourPiercing,
        MinimumRawDamage: 1750,
        MaximumRawDamage: 1750,
        PenetrationMultiplier: 2,
        RequiresTankArmourPenetration: true,
        DegradesTankArmour: true,
        CanDisableSubsystems: true,
        SubsystemDisableChanceMultiplier: 1.5,
        IsArmouredCombatAmmunition: true);

    public static AmmoProfile SevenPointNineTwoMillimetre { get; } = new(
        Name: "7.92mm",
        DamageType: DamageType.LightKinetic,
        MinimumRawDamage: 35,
        MaximumRawDamage: 52,
        PenetrationMultiplier: 1,
        ReceivesRangeBonus: false,
        ReceivesAngleBonus: false,
        RequiresTankArmourPenetration: false,
        DegradesTankArmour: false,
        CanDisableSubsystems: false);

    public static AmmoProfile TwelvePointSevenMillimetre { get; } = new(
        Name: "12.7mm",
        DamageType: DamageType.HeavyKinetic,
        MinimumRawDamage: 55,
        MaximumRawDamage: 82,
        PenetrationMultiplier: 1,
        ReceivesRangeBonus: false,
        ReceivesAngleBonus: false,
        RequiresTankArmourPenetration: false,
        DegradesTankArmour: false,
        CanDisableSubsystems: false);

    public static AmmoProfile FourteenPointFiveMillimetre { get; } = new(
        Name: "14.5mm",
        DamageType: DamageType.AntiTankKinetic,
        MinimumRawDamage: 150,
        MaximumRawDamage: 225,
        PenetrationMultiplier: 1,
        ReceivesRangeBonus: false,
        ReceivesAngleBonus: false,
        RequiresTankArmourPenetration: false,
        DegradesTankArmour: true,
        CanDisableSubsystems: true,
        ArmourDamageMultiplier: 2,
        SubsystemDisableChanceMultiplier: 0.25,
        DisableableSubsystems: VehicleSubsystemTargets.Tracks,
        IsArmouredCombatAmmunition: true);

    // The current effective damage is 524. The underlying value is 550, but
    // the projectile damage bug reduces the damage observed in game.
    public static AmmoProfile Rpg { get; } = new(
        Name: "RPG",
        DamageType: DamageType.Explosive,
        MinimumRawDamage: 524,
        MaximumRawDamage: 524,
        PenetrationMultiplier: 1,
        RequiresTankArmourPenetration: true,
        DegradesTankArmour: true,
        CanDisableSubsystems: true,
        IsArmouredCombatAmmunition: true);

    // Tremola does not use the Tank Armour penetration mechanic and does not
    // reduce Tank Armour integrity. Its current effective damage is 388.
    public static AmmoProfile TremolaGrenade { get; } = new(
        Name: "Tremola Grenade GPb-1",
        DamageType: DamageType.Explosive,
        MinimumRawDamage: 388,
        MaximumRawDamage: 388,
        PenetrationMultiplier: 1,
        ReceivesRangeBonus: false,
        ReceivesAngleBonus: false,
        RequiresTankArmourPenetration: false,
        DegradesTankArmour: false,
        CanDisableSubsystems: true,
        ImpactDelaySeconds: 4);

    // The current effective damage is 647. The datamined value is 675, but a
    // longstanding projectile damage bug reduces the damage observed in game.
    public static AmmoProfile ArcRpg { get; } = new(
        Name: "ARC/RPG",
        DamageType: DamageType.ArmourPiercing,
        MinimumRawDamage: 647,
        MaximumRawDamage: 647,
        PenetrationMultiplier: 2.5,
        ReceivesRangeBonus: false,
        ReceivesAngleBonus: false,
        RequiresTankArmourPenetration: true,
        DegradesTankArmour: true,
        CanDisableSubsystems: true,
        IsArmouredCombatAmmunition: true);

    public static AmmoProfile OneHundredFiftyMillimetre { get; } = new(
        Name: "150mm",
        DamageType: DamageType.HighExplosive,
        MinimumRawDamage: 900,
        MaximumRawDamage: 900,
        PenetrationMultiplier: 1,
        ReceivesRangeBonus: false,
        ReceivesAngleBonus: false,
        RequiresTankArmourPenetration: false,
        DegradesTankArmour: false,
        CanDisableSubsystems: true);

    public static AmmoProfile OneHundredTwentyMillimetre { get; } = new(
        Name: "120mm",
        DamageType: DamageType.HighExplosive,
        MinimumRawDamage: 400,
        MaximumRawDamage: 400,
        PenetrationMultiplier: 1,
        ReceivesRangeBonus: false,
        ReceivesAngleBonus: false,
        RequiresTankArmourPenetration: false,
        DegradesTankArmour: false,
        CanDisableSubsystems: true);

    public static AmmoProfile TwoHundredFiftyMillimetrePurity { get; } = new(
        Name: "250mm “Purity” Shell",
        DamageType: DamageType.Demolition,
        MinimumRawDamage: 787,
        MaximumRawDamage: 787,
        PenetrationMultiplier: 1,
        ReceivesRangeBonus: false,
        ReceivesAngleBonus: false,
        RequiresTankArmourPenetration: false,
        DegradesTankArmour: false,
        CanDisableSubsystems: true);

    public static AmmoProfile TwoHundredFiftyMillimetreFury { get; } = new(
        Name: "250mm “Fury” Shell",
        DamageType: DamageType.Demolition,
        MinimumRawDamage: 787,
        MaximumRawDamage: 787,
        PenetrationMultiplier: 1,
        ReceivesRangeBonus: false,
        ReceivesAngleBonus: false,
        RequiresTankArmourPenetration: false,
        DegradesTankArmour: false,
        CanDisableSubsystems: true);

    public static AmmoProfile FourCFireRocket { get; } = new(
        Name: "4C-Fire Rocket",
        DamageType: DamageType.IncendiaryHighExplosive,
        MinimumRawDamage: 145,
        MaximumRawDamage: 145,
        PenetrationMultiplier: 1,
        ReceivesRangeBonus: false,
        ReceivesAngleBonus: false,
        RequiresTankArmourPenetration: false,
        DegradesTankArmour: false,
        CanDisableSubsystems: false);

    public static AmmoProfile ThreeCHighExplosiveRocket { get; } = new(
        Name: "3C-High Explosive Rocket",
        DamageType: DamageType.HighExplosive,
        MinimumRawDamage: 700,
        MaximumRawDamage: 700,
        PenetrationMultiplier: 1,
        ReceivesRangeBonus: false,
        ReceivesAngleBonus: false,
        RequiresTankArmourPenetration: false,
        DegradesTankArmour: false,
        CanDisableSubsystems: true);

    public static AmmoProfile FlameAmmo { get; } = new(
        Name: "Flame Ammo",
        DamageType: DamageType.Incendiary,
        MinimumRawDamage: 25,
        MaximumRawDamage: 25,
        PenetrationMultiplier: 1,
        ReceivesRangeBonus: false,
        ReceivesAngleBonus: false,
        RequiresTankArmourPenetration: false,
        DegradesTankArmour: false,
        CanDisableSubsystems: false);

    public static AmmoProfile AbsolAntiAircraftRounds { get; } = new(
        Name: "Absol Anti-Aircraft Rounds",
        DamageType: DamageType.Shrapnel,
        MinimumRawDamage: 600,
        MaximumRawDamage: 600,
        PenetrationMultiplier: 1,
        ReceivesRangeBonus: false,
        ReceivesAngleBonus: false,
        RequiresTankArmourPenetration: false,
        DegradesTankArmour: false,
        CanDisableSubsystems: false);

    public static AmmoProfile MortarShell { get; } = new(
        Name: "Mortar Shell",
        DamageType: DamageType.HighExplosive,
        MinimumRawDamage: 300,
        MaximumRawDamage: 300,
        PenetrationMultiplier: 1,
        ReceivesRangeBonus: false,
        ReceivesAngleBonus: false,
        RequiresTankArmourPenetration: false,
        DegradesTankArmour: false,
        CanDisableSubsystems: true);

    public static AmmoProfile ShrapnelMortarShell { get; } = new(
        Name: "Shrapnel Mortar Shell",
        DamageType: DamageType.Shrapnel,
        MinimumRawDamage: 125,
        MaximumRawDamage: 125,
        PenetrationMultiplier: 1,
        ReceivesRangeBonus: false,
        ReceivesAngleBonus: false,
        RequiresTankArmourPenetration: false,
        DegradesTankArmour: false,
        CanDisableSubsystems: false);

    public static AmmoProfile IncendiaryMortarShell { get; } = new(
        Name: "Incendiary Mortar Shell",
        DamageType: DamageType.IncendiaryHighExplosive,
        MinimumRawDamage: 55,
        MaximumRawDamage: 55,
        PenetrationMultiplier: 1,
        ReceivesRangeBonus: false,
        ReceivesAngleBonus: false,
        RequiresTankArmourPenetration: false,
        DegradesTankArmour: false,
        CanDisableSubsystems: false);

    public static AmmoProfile ShatterMissile { get; } = new(
        Name: "Shatter Missile",
        DamageType: DamageType.Demolition,
        MinimumRawDamage: 250,
        MaximumRawDamage: 250,
        PenetrationMultiplier: 1,
        ReceivesRangeBonus: false,
        ReceivesAngleBonus: false,
        RequiresTankArmourPenetration: false,
        DegradesTankArmour: false,
        CanDisableSubsystems: true);

    public static AmmoProfile VarsiAntiTankGrenade { get; } = new(
        Name: "B2 Varsi Anti-Tank Grenade",
        DamageType: DamageType.AntiTankExplosive,
        MinimumRawDamage: 412,
        MaximumRawDamage: 412,
        PenetrationMultiplier: 1,
        ReceivesRangeBonus: false,
        ReceivesAngleBonus: false,
        RequiresTankArmourPenetration: false,
        DegradesTankArmour: true,
        CanDisableSubsystems: true);

    public static AmmoProfile HarpaFragmentationGrenade { get; } = new(
        Name: "A3 Harpa Fragmentation Grenade",
        DamageType: DamageType.LightKinetic,
        MinimumRawDamage: 200,
        MaximumRawDamage: 200,
        PenetrationMultiplier: 1,
        ReceivesRangeBonus: false,
        ReceivesAngleBonus: false,
        RequiresTankArmourPenetration: false,
        DegradesTankArmour: false,
        CanDisableSubsystems: false);

    public static AmmoProfile SmokeGrenade { get; } = new(
        Name: "PT-815 Smoke Grenade",
        DamageType: DamageType.Shrapnel,
        MinimumRawDamage: 0,
        MaximumRawDamage: 0,
        PenetrationMultiplier: 1,
        ReceivesRangeBonus: false,
        ReceivesAngleBonus: false,
        RequiresTankArmourPenetration: false,
        DegradesTankArmour: false,
        CanDisableSubsystems: false);

    public static AmmoProfile MortarFlareShell { get; } = new(
        Name: "Mortar Flare Shell",
        DamageType: DamageType.Shrapnel,
        MinimumRawDamage: 0,
        MaximumRawDamage: 0,
        PenetrationMultiplier: 1,
        ReceivesRangeBonus: false,
        ReceivesAngleBonus: false,
        RequiresTankArmourPenetration: false,
        DegradesTankArmour: false,
        CanDisableSubsystems: false);

    public static AmmoProfile GreenAshGrenade { get; } = new(
        Name: "Green Ash Grenade",
        DamageType: DamageType.Shrapnel,
        MinimumRawDamage: 0,
        MaximumRawDamage: 0,
        PenetrationMultiplier: 1,
        ReceivesRangeBonus: false,
        ReceivesAngleBonus: false,
        RequiresTankArmourPenetration: false,
        DegradesTankArmour: false,
        CanDisableSubsystems: false);

    public static AmmoProfile BoltOfZeus { get; } = new(
        Name: "Bolt of Zeus",
        DamageType: DamageType.ArmourPiercing,
        MinimumRawDamage: 1000,
        MaximumRawDamage: 1000,
        PenetrationMultiplier: 2,
        RangeBonusStartMetres: 15,
        CanDisableSubsystems: true,
        SubsystemDisableChanceMultiplier: 2,
        TurretDisableChanceMultiplier: 1.5);

    // A single impact at full damage. The launcher fires three projectiles.
    public static AmmoProfile WhiteArrow { get; } = new(
        Name: "White Arrow",
        DamageType: DamageType.AntiTankExplosive,
        MinimumRawDamage: 100,
        MaximumRawDamage: 100,
        PenetrationMultiplier: 1,
        ReceivesRangeBonus: false,
        ReceivesAngleBonus: false,
        RequiresTankArmourPenetration: false,
        DegradesTankArmour: true,
        CanDisableSubsystems: true);

    public static AmmoProfile ShrikeBomb { get; } = new(
        Name: "912 Shrike Rounds",
        DamageType: DamageType.ArmourPiercing,
        MinimumRawDamage: 937,
        MaximumRawDamage: 937,
        PenetrationMultiplier: 1,
        ReceivesRangeBonus: false,
        ReceivesAngleBonus: false,
        RequiresTankArmourPenetration: false,
        DegradesTankArmour: true,
        CanDisableSubsystems: true,
        SubsystemDisableChanceMultiplier: 7);

    public static AmmoProfile CloudToothRocket { get; } = new(
        Name: "Cloud Tooth Rocket",
        DamageType: DamageType.ArmourPiercing,
        MinimumRawDamage: 220,
        MaximumRawDamage: 220,
        PenetrationMultiplier: 1,
        ReceivesRangeBonus: false,
        ReceivesAngleBonus: false,
        RequiresTankArmourPenetration: false,
        DegradesTankArmour: true,
        CanDisableSubsystems: true);

    public static AmmoProfile TwentyMillimetre { get; } = new(
        Name: "20mm",
        DamageType: DamageType.Shrapnel,
        MinimumRawDamage: 65,
        MaximumRawDamage: 97,
        PenetrationMultiplier: 1,
        ReceivesRangeBonus: false,
        ReceivesAngleBonus: false,
        RequiresTankArmourPenetration: false,
        DegradesTankArmour: false,
        CanDisableSubsystems: false);

    public static AmmoProfile RaidbreakerBomb { get; } = new(
        "Mark II Raidbreaker", DamageType.BombHighExplosive, 1200, 1200, 1,
        ReceivesRangeBonus: false, ReceivesAngleBonus: false,
        RequiresTankArmourPenetration: false, DegradesTankArmour: false,
        CanDisableSubsystems: true);

    public static AmmoProfile TentaTorpedo { get; } = new(
        "Tenta Torpedo", DamageType.HighExplosive, 1483, 1483, 1,
        ReceivesRangeBonus: false, ReceivesAngleBonus: false,
        RequiresTankArmourPenetration: false, DegradesTankArmour: false,
        CanDisableSubsystems: true);

    public static IReadOnlyList<AmmoProfile> All { get; } =
    [
        ThirtyMillimetre,
        FortyMillimetre,
        SixtyEightMillimetre,
        SeventyFiveMillimetre,
        NinetyFourPointFiveMillimetre,
        SevenPointNineTwoMillimetre,
        TwelvePointSevenMillimetre,
        FourteenPointFiveMillimetre,
        Rpg,
        TremolaGrenade,
        ArcRpg,
        BoltOfZeus,
        WhiteArrow,
        ShrikeBomb,
        CloudToothRocket,
        TwentyMillimetre,
        RaidbreakerBomb,
        TentaTorpedo,
        OneHundredTwentyMillimetre,
        OneHundredFiftyMillimetre,
        TwoHundredFiftyMillimetrePurity,
        TwoHundredFiftyMillimetreFury,
        ThreeCHighExplosiveRocket,
        FourCFireRocket,
        FlameAmmo,
        AbsolAntiAircraftRounds,
        MortarShell,
        ShrapnelMortarShell,
        IncendiaryMortarShell,
        ShatterMissile,
        VarsiAntiTankGrenade,
        HarpaFragmentationGrenade,
        SmokeGrenade,
        MortarFlareShell,
        GreenAshGrenade
    ];
}
