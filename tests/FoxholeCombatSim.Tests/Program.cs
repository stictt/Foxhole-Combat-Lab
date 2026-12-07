using FoxholeCombatSim.Data;
using FoxholeCombatSim.Domain;
using FoxholeCombatSim.Reporting;
using FoxholeCombatSim.Simulation;

var silverhand = new ArmouredVehicleProfile(
    Name: "Silverhand - Mk. IV",
    MaximumHealth: 3100,
    MaximumArmour: 17000,
    BasePenetrationChancePercent: 25,
    MaximumPenetrationChancePercent: 67);

var tests = new (string Name, Action Run)[]
{
    ("Intact Silverhand, AP/RPG, 20 m", TestWikiApRpgExample),
    ("45% stripped, 30mm, direct side", TestWikiDirectSideExample),
    ("80% stripped, capped vehicle chance", TestWikiMaximumChanceExample),
    ("ARC/RPG ignores range and angle", TestArcRpgException),
    ("Every vehicle resistance profile contains every damage type", TestResistanceProfileCompleteness),
    ("Vehicle resistance multipliers match wiki", TestResistanceProfileValues),
    ("Damage calculator uses ammunition damage type", TestResistanceApplication),
    ("Thornfall profile contains current combat data", TestThornfallProfile),
    ("Weapon supports multiple ammunition types", TestMultipleAmmunition),
    ("Deflected shell does not damage health or armour", TestDeflectedHit),
    ("Penetrating damage also strips Tank Armour", TestPenetratingArmourWear),
    ("Armour damage multiplier is applied after resistance", TestArmourDamageMultiplier),
    ("Base penetration floor can hide early armour wear", TestBaseChanceFloor),
    ("Worn armour raises the next penetration chance", TestWearRaisesNextChance),
    ("Brigand profile contains current magazine data", TestBrigandProfile),
    ("Brigand magazine fires and reloads on fractional timers", TestBrigandMagazineTimeline),
    ("Empty Brigand magazine loads one shell at a time", TestBrigandRoundLoading),
    ("One-second duel runs until a tank is destroyed", TestOneSecondDuel),
    ("Longer-range tank receives one opening shot", TestRangeAdvantageOpeningShot),
    ("No free shot when weapons already share range", TestNoOpeningShotInsideSharedRange),
    ("Secondary weapon can earn the opening shot", TestSecondaryWeaponOpeningShot),
    ("Tremola explodes after launch, even after the shooter is destroyed", TestTremolaDelayedImpact),
    ("Weapons respect their minimum firing range", TestMinimumFiringRange),
    ("Batch simulation aggregates every duel", TestBatchAggregation),
    ("Batch simulation is reproducible by seed", TestBatchReproducibility),
    ("Large simulation ticks preserve deterministic batch results", TestLargeTickBatchEquivalence),
    ("Tank catalog contains expected profiles and durability", TestTankCatalogCompleteness),
    ("Catalog tags separate main, battle, and super tanks", TestMainBattleTankCatalogTag),
    ("Catalog ammunition contains current anti-tank calibres", TestAmmunitionCatalog),
    ("Update 68 infantry ammunition resolves damage, wear and modifiers", TestUpdate68InfantryAmmunition),
    ("Field weapon catalog contains all current push guns", TestFieldWeaponCatalog),
    ("Combat targets keep resistance separate from optional Tank Armour", TestCombatTargetProtectionModel),
    ("New unarmoured land vehicles use real resistance with no deflection", TestUnarmouredLandTargets),
    ("Armoured fighting vehicle catalog contains every current wiki vehicle", TestArmouredFightingVehicleCatalog),
    ("Tripod mounts stay empty and detachable in base vehicle profiles", TestArmouredVehicleWeaponInstallations),
    ("Armoured fighting vehicles run through the batch simulator", TestArmouredFightingVehicleSimulation),
    ("AFV simulation allows machine guns and light weapons", TestArmouredFightingVehicleAllWeapons),
    ("AFV dedicated ammunition feeds reloads in a full duel", TestArmouredFightingVehicleDedicatedAmmunition),
    ("Short-range AFV closes from the selected encounter distance", TestShortRangeArmouredFightingVehicleEngagement),
    ("Field weapon DPM and time model includes reload and armour wear", TestFieldWeaponEffectiveness),
    ("Lab expected time accounts for the probability of reloads", TestExpectedReloadTime),
    ("Ares and Predator disable below half health", TestSuperTankDisableThreshold),
    ("Aircraft strike uses finite payload, blast falloff, range and target protection", TestAircraftGroundAttack),
    ("Small naval targets use verified ship resistance and distinct Tank Armour status", TestNavalTargets),
    ("One-percent small-arms resistance resolves to one damage", TestSmallArmsMinimumDamage),
    ("Small arms distinguish Light Armour from Heavy Armour", TestSmallArmsResistanceClasses),
    ("Small arms damage health without wearing Tank Armour", TestSmallArmsDoNotWearTankArmour),
    ("Weapon velocity modifiers change damage", TestWeaponDamageMultiplier),
    ("Same-faction duel is rejected", TestSameFactionDuelRejected),
    ("Thornfall report covers every Colonial and armour variant", TestThornfallReport),
    ("Full report covers every cross-faction pair", TestFullWardenReportCoverage),
    ("Silverhand fires 40mm and 68mm independently", TestSilverhandMultipleWeapons),
    ("Silverhand reloads both 68mm rounds together", TestSilverhandFullMagazineReload),
    ("Separate-loader weapons follow sustained fire rate", TestLoaderCannonCadence),
    ("Armoured-combat ammunition flag excludes Tremola", TestArmouredCombatAmmunitionFlag),
    ("Mass-opponent ammunition filter removes Tremola", TestArmouredCombatAmmunitionFilter),
    ("Filtered vehicle without tank ammunition remains valid", TestUnarmedFilteredParticipant)
};

var failures = 0;

foreach (var test in tests)
{
    try
    {
        test.Run();
        Console.WriteLine($"PASS  {test.Name}");
    }
    catch (Exception exception)
    {
        failures++;
        Console.Error.WriteLine($"FAIL  {test.Name}");
        Console.Error.WriteLine($"      {exception.Message}");
    }
}

Console.WriteLine();
Console.WriteLine($"{tests.Length - failures}/{tests.Length} checks passed.");
return failures == 0 ? 0 : 1;

void TestWikiApRpgExample()
{
    var ammo = CreateShell("AP/RPG", penetrationMultiplier: 1.5);
    var shot = new ShotContext(DistanceMetres: 20);
    var result = PenetrationCalculator.Calculate(
        silverhand,
        VehicleCombatState.Intact(silverhand),
        ammo,
        shot);

    AssertApproximately(46.68558653543692, result.FinalChancePercent);
    AssertApproximately(0, PenetrationCalculator.Calculate(
        silverhand, VehicleCombatState.Intact(silverhand), ammo, new ShotContext(35)).RangeBonusPercent);
}

void TestWikiDirectSideExample()
{
    var ammo = CreateShell("30mm", penetrationMultiplier: 1);
    var state = new VehicleCombatState(
        Health: silverhand.MaximumHealth,
        Armour: silverhand.MaximumArmour * 0.55);
    var shot = new ShotContext(DistanceMetres: 30, AngleBonusPercent: 40);
    var result = PenetrationCalculator.Calculate(silverhand, state, ammo, shot);

    AssertApproximately(86.76776695296635, result.FinalChancePercent);
}

void TestWikiMaximumChanceExample()
{
    var ammo = CreateShell("40mm", penetrationMultiplier: 1);
    var state = new VehicleCombatState(
        Health: silverhand.MaximumHealth,
        Armour: silverhand.MaximumArmour * 0.20);
    var shot = new ShotContext(DistanceMetres: 30, AngleBonusPercent: 30);
    var result = PenetrationCalculator.Calculate(silverhand, state, ammo, shot);

    AssertApproximately(67, result.ArmourBasedChancePercent);
    AssertApproximately(98.76776695296637, result.FinalChancePercent);
    AssertApproximately(28.2842712474619, PenetrationCalculator.SideOrRearAngleBonus(45));
}

void TestArcRpgException()
{
    var ammo = AmmunitionCatalog.ArcRpg;
    var shot = new ShotContext(DistanceMetres: 0, AngleBonusPercent: 40);
    var result = PenetrationCalculator.Calculate(
        silverhand,
        VehicleCombatState.Intact(silverhand),
        ammo,
        shot);

    AssertApproximately(62.5, result.FinalChancePercent);
    AssertApproximately(0, result.RangeBonusPercent);
    AssertApproximately(0, result.AngleBonusPercent);
}

void TestResistanceProfileCompleteness()
{
    var expectedTypes = Enum.GetValues<DamageType>();
    var expectedProfiles = Enum.GetValues<VehicleResistanceType>();

    AssertEqual(expectedProfiles.Length, ResistanceCatalog.All.Count);
    foreach (var resistanceType in expectedProfiles)
    {
        var profile = ResistanceCatalog.Get(resistanceType);
        AssertEqual(resistanceType, profile.Type);
        AssertTrue(
            ResistanceCatalog.All.Contains(profile),
            $"Catalog is missing {resistanceType}.");
        AssertEqual(
            expectedTypes.Length,
            profile.DamageTakenMultipliers.Count);

        foreach (var damageType in expectedTypes)
        {
            AssertTrue(
                profile.DamageTakenMultipliers.ContainsKey(damageType),
                $"{profile.Name} is missing {damageType}.");
        }
    }
}

void TestResistanceProfileValues()
{
    var unarmoured = ResistanceCatalog.Unarmoured;
    AssertApproximately(0.50, unarmoured.GetDamageTakenMultiplier(DamageType.AntiTankKinetic));
    AssertApproximately(0.70, unarmoured.GetDamageTakenMultiplier(DamageType.Explosive));
    AssertApproximately(1.00, unarmoured.GetDamageTakenMultiplier(DamageType.Fire));
    AssertApproximately(0.60, unarmoured.GetDamageTakenMultiplier(DamageType.HeavyKinetic));
    AssertApproximately(0.60, unarmoured.GetDamageTakenMultiplier(DamageType.LightKinetic));
    AssertApproximately(0.15, unarmoured.GetDamageTakenMultiplier(DamageType.Shrapnel));

    var light = ResistanceCatalog.LightArmour;
    AssertApproximately(0.65, light.GetDamageTakenMultiplier(DamageType.AntiTankKinetic));
    AssertApproximately(0.85, light.GetDamageTakenMultiplier(DamageType.Explosive));
    AssertApproximately(0.20, light.GetDamageTakenMultiplier(DamageType.Fire));
    AssertApproximately(0.15, light.GetDamageTakenMultiplier(DamageType.HeavyKinetic));
    AssertApproximately(0.01, light.GetDamageTakenMultiplier(DamageType.LightKinetic));
    AssertApproximately(0.15, light.GetDamageTakenMultiplier(DamageType.Shrapnel));

    var heavy = ResistanceCatalog.HeavyArmour;
    AssertApproximately(1.00, heavy.GetDamageTakenMultiplier(DamageType.ArmourPiercing));
    AssertApproximately(0.15, heavy.GetDamageTakenMultiplier(DamageType.AntiTankKinetic));
    AssertApproximately(0.85, heavy.GetDamageTakenMultiplier(DamageType.Explosive));
    AssertApproximately(0.30, heavy.GetDamageTakenMultiplier(DamageType.HighExplosive));
    AssertApproximately(0.01, heavy.GetDamageTakenMultiplier(DamageType.LightKinetic));
    AssertApproximately(0.00, heavy.GetDamageTakenMultiplier(DamageType.Incendiary));
}

void TestResistanceApplication()
{
    var damage = DamageCalculator.AfterResistance(
        AmmunitionCatalog.ArcRpg,
        ResistanceCatalog.HeavyArmour);

    AssertApproximately(647, damage.Minimum);
    AssertApproximately(647, damage.Maximum);
}

void TestThornfallProfile()
{
    var tank = TankCatalog.GallagherThornfallMkVI;
    tank.Validate();

    AssertEqual("Gallagher Thornfall Mk. VI", tank.Name);
    AssertEqual(GameData.Version, tank.GameVersion);
    AssertApproximately(2650, tank.Durability.MaximumHealth);
    AssertApproximately(11000, tank.Durability.MaximumArmour);
    AssertApproximately(33, tank.Durability.BasePenetrationChancePercent);
    AssertApproximately(67, tank.Durability.MaximumPenetrationChancePercent);
    AssertApproximately(795, tank.DisabledBelowHealth);
    AssertEqual(3, tank.CrewSize);
    AssertEqual(2, tank.Weapons.Count);
    AssertApproximately(0.20, tank.SubsystemDisableChances[VehicleSubsystem.Tracks]);
    AssertApproximately(0.30, tank.SubsystemDisableChances[VehicleSubsystem.FuelTank]);
    AssertApproximately(0.35, tank.SubsystemDisableChances[VehicleSubsystem.TurretOrCannon]);

    var ammo = tank.Weapons
        .SelectMany(weapon => weapon.CompatibleAmmunition)
        .ToArray();

    AssertTrue(ammo.Any(item => item.DamageType == DamageType.LightKinetic));
    AssertTrue(ammo.Any(item => item.DamageType == DamageType.ArmourPiercing));
}

void TestMultipleAmmunition()
{
    var weapon = new WeaponProfile(
        Name: "Test cannon",
        CompatibleAmmunition:
        [
            CreateShell("Shell A", 1),
            CreateShell("Shell B", 1.5)
        ],
        EffectiveRangeMetres: 40,
        MaximumRangeMetres: 40,
        MagazineCapacity: 1,
        ReloadSeconds: 5,
        FiringCycleSeconds: 1);

    weapon.Validate();
    AssertEqual(2, weapon.CompatibleAmmunition.Count);
}

void TestArmouredCombatAmmunitionFlag()
{
    AssertTrue(AmmunitionCatalog.ThirtyMillimetre.IsArmouredCombatAmmunition);
    AssertTrue(AmmunitionCatalog.FortyMillimetre.IsArmouredCombatAmmunition);
    AssertTrue(AmmunitionCatalog.SixtyEightMillimetre.IsArmouredCombatAmmunition);
    AssertTrue(AmmunitionCatalog.SeventyFiveMillimetre.IsArmouredCombatAmmunition);
    AssertTrue(
        AmmunitionCatalog.NinetyFourPointFiveMillimetre
            .IsArmouredCombatAmmunition);
    AssertTrue(AmmunitionCatalog.Rpg.IsArmouredCombatAmmunition);
    AssertTrue(AmmunitionCatalog.ArcRpg.IsArmouredCombatAmmunition);
    AssertTrue(!AmmunitionCatalog.TremolaGrenade.IsArmouredCombatAmmunition);
    AssertTrue(!AmmunitionCatalog.SmokeGrenade.IsArmouredCombatAmmunition);
    AssertTrue(!AmmunitionCatalog.GreenAshGrenade.IsArmouredCombatAmmunition);
}

void TestArmouredCombatAmmunitionFilter()
{
    var unrestricted = BatchSimulationRunner.Run(
        CreateNemesisFilterStage(filterNemesis: false));
    var filtered = BatchSimulationRunner.Run(
        CreateNemesisFilterStage(filterNemesis: true));

    AssertTrue(
        filtered.AverageShots < unrestricted.AverageShots,
        "Filtering the Nemesis must remove its Tremola launcher shots.");
    AssertApproximately(3, filtered.AverageShots);
}

void TestUnarmedFilteredParticipant()
{
    var scorpion = TankCatalog.All.Single(
        tank => tank.CommonName == "Scorpion");
    var machineGun = scorpion.Weapons[0];
    var stage = new SimpleSimulationStage
    {
        Name = "Filtered unarmed participant",
        FirstTank = scorpion,
        FirstWeaponName = machineGun.Name,
        FirstAmmunition = machineGun.CompatibleAmmunition[0],
        SecondTank = TankCatalog.SilverhandMkIV,
        SecondWeaponName = "40mm Cannon",
        SecondAmmunition = AmmunitionCatalog.FortyMillimetre,
        UseAllTankWeapons = true,
        FirstArmouredCombatAmmunitionOnly = true,
        CombatDistanceMetres = 30,
        AngleBonusRangePercent = new DoubleRange(0, 0),
        GrantLongerRangeOpeningShot = false,
        Iterations = 1,
        RandomSeed = 123,
        TickSeconds = 1,
        MaximumDuelDurationSeconds = 1
    };

    var result = BatchSimulationRunner.Run(stage);

    AssertApproximately(2, result.AverageShots);
    AssertEqual(1, result.Timeouts);
}

void TestArmouredFightingVehicleSimulation()
{
    var javelin = ArmouredFightingVehicleCatalog.Colonials.Single(
        vehicle => vehicle.CommonName.Contains(
            "Javelin",
            StringComparison.Ordinal));
    var silverhandWeapon = TankCatalog.SilverhandMkIV.InstalledWeapons[0];
    var stage = new SimpleSimulationStage
    {
        Name = "Tank versus unarmed tripod carrier",
        FirstTank = TankCatalog.SilverhandMkIV,
        FirstWeaponName = silverhandWeapon.Name,
        FirstAmmunition = silverhandWeapon.CompatibleAmmunition[0],
        SecondTank = javelin,
        SecondWeaponName = null,
        SecondAmmunition = null,
        UseAllTankWeapons = true,
        FirstArmouredCombatAmmunitionOnly = false,
        SecondArmouredCombatAmmunitionOnly = true,
        CombatDistanceMetres = 30,
        AngleBonusRangePercent = new DoubleRange(0, 0),
        GrantLongerRangeOpeningShot = false,
        Iterations = 20,
        RandomSeed = 224,
        TickSeconds = 1,
        MaximumDuelDurationSeconds = 300
    };

    var result = BatchSimulationRunner.Run(stage);

    AssertEqual(20, result.FirstWins);
    AssertEqual(0, result.SecondWins);
    AssertEqual(0, result.Timeouts);
    AssertTrue(result.AverageShots > 0);
    AssertTrue(
        ReferenceEquals(result.Stage.SecondTank, javelin),
        "The batch stage must preserve the selected AFV profile.");
}

void TestArmouredFightingVehicleAllWeapons()
{
    var xiphos = ArmouredFightingVehicleCatalog.Colonials.Single(
        vehicle => vehicle.CommonName.Contains(
            "Xiphos",
            StringComparison.Ordinal));
    var xiphosWeapon = xiphos.InstalledWeapons.Single();
    var silverhandWeapon = TankCatalog.SilverhandMkIV.InstalledWeapons[0];

    SimpleSimulationStage CreateStage(bool restrictAfvAmmunition) =>
        new()
        {
            Name = "AFV all-weapon mass comparison",
            FirstTank = xiphos,
            FirstWeaponName = xiphosWeapon.Name,
            FirstAmmunition = xiphosWeapon.CompatibleAmmunition[0],
            SecondTank = TankCatalog.SilverhandMkIV,
            SecondWeaponName = silverhandWeapon.Name,
            SecondAmmunition = silverhandWeapon.CompatibleAmmunition[0],
            UseAllTankWeapons = true,
            FirstArmouredCombatAmmunitionOnly = restrictAfvAmmunition,
            CombatDistanceMetres = 30,
            AngleBonusRangePercent = new DoubleRange(0, 0),
            GrantLongerRangeOpeningShot = false,
            Iterations = 1,
            RandomSeed = 225,
            TickSeconds = 1,
            MaximumDuelDurationSeconds = 1
        };

    var allWeapons = BatchSimulationRunner.Run(CreateStage(false));
    var tankAmmunitionOnly = BatchSimulationRunner.Run(CreateStage(true));

    AssertApproximately(2, tankAmmunitionOnly.AverageShots);
    AssertTrue(
        allWeapons.AverageShots > tankAmmunitionOnly.AverageShots,
        "The Xiphos machine gun must add shots when the AFV roster allows all weapons.");
}

void TestArmouredFightingVehicleDedicatedAmmunition()
{
    var gravekeeper = ArmouredFightingVehicleCatalog.Wardens.Single(
        vehicle => vehicle.Name == "O'Brien V.113 Gravekeeper");
    var doru = ArmouredFightingVehicleCatalog.Colonials.Single(
        vehicle => vehicle.CommonName.Contains(
            "Doru",
            StringComparison.Ordinal));
    var gravekeeperWeapon = gravekeeper.InstalledWeapons.Single();
    var doruWeapon = doru.InstalledWeapons.Single();
    var stage = new SimpleSimulationStage
    {
        Name = "Gravekeeper versus Doru",
        FirstTank = gravekeeper,
        FirstWeaponName = gravekeeperWeapon.Name,
        FirstAmmunition = AmmunitionCatalog.ArcRpg,
        SecondTank = doru,
        SecondWeaponName = doruWeapon.Name,
        SecondAmmunition = AmmunitionCatalog.TwelvePointSevenMillimetre,
        UseAllTankWeapons = true,
        CombatDistanceMetres = 30,
        AngleBonusRangePercent = new DoubleRange(0, 5),
        GrantLongerRangeOpeningShot = true,
        Iterations = 1_000,
        RandomSeed = 226,
        TickSeconds = 1,
        MaximumDuelDurationSeconds = 300
    };

    var result = BatchSimulationRunner.Run(stage);

    AssertEqual(4, gravekeeperWeapon.DedicatedAmmoCapacity);
    AssertEqual(1_000, result.FirstWins);
    AssertEqual(0, result.SecondWins);
    AssertEqual(0, result.Timeouts);
    AssertTrue(
        result.AverageShots > 5,
        "The duel must continue after both vehicles spend their initial magazines.");
}

void TestShortRangeArmouredFightingVehicleEngagement()
{
    var knave = ArmouredFightingVehicleCatalog.Wardens.Single(
        vehicle => vehicle.Name == "O'Brien V.190 Knave");
    var acheron = ArmouredFightingVehicleCatalog.Colonials.Single(
        vehicle => vehicle.CommonName.Contains(
            "Acheron",
            StringComparison.Ordinal));
    var knaveWeapon = knave.InstalledWeapons.Single();
    var stage = new SimpleSimulationStage
    {
        Name = "Knave closes from 30 m to grenade-launcher range",
        FirstTank = knave,
        FirstWeaponName = knaveWeapon.Name,
        FirstAmmunition = AmmunitionCatalog.TremolaGrenade,
        SecondTank = acheron,
        SecondWeaponName = null,
        SecondAmmunition = null,
        UseAllTankWeapons = true,
        CombatDistanceMetres = 30,
        AngleBonusRangePercent = new DoubleRange(0, 5),
        GrantLongerRangeOpeningShot = true,
        Iterations = 100,
        RandomSeed = 227,
        TickSeconds = 1,
        MaximumDuelDurationSeconds = 300
    };

    var result = BatchSimulationRunner.Run(stage);

    AssertApproximately(28, knaveWeapon.MaximumRangeMetres);
    AssertEqual(100, result.FirstWins);
    AssertEqual(0, result.SecondWins);
    AssertEqual(0, result.Timeouts);
    AssertApproximately(5, result.AverageShots);
}

void TestDeflectedHit()
{
    var tank = TankCatalog.GallagherThornfallMkVI;
    var intact = VehicleCombatState.Intact(tank.Durability);

    var result = ArmourWearCalculator.ApplyResolvedHit(
        tank,
        intact,
        AmmunitionCatalog.ArcRpg,
        rawDamage: 647,
        penetrated: false);

    AssertTrue(!result.DamageWasApplied);
    AssertApproximately(intact.Health, result.StateAfter.Health);
    AssertApproximately(intact.Armour, result.StateAfter.Armour);
    AssertApproximately(0, result.ArmourDamageApplied);
}

void TestPenetratingArmourWear()
{
    var tank = TankCatalog.GallagherThornfallMkVI;
    var explosiveShell = new AmmoProfile(
        Name: "Test 40mm",
        DamageType: DamageType.Explosive,
        MinimumRawDamage: 600,
        MaximumRawDamage: 600,
        PenetrationMultiplier: 1,
        DegradesTankArmour: true);

    var result = ArmourWearCalculator.ApplyResolvedHit(
        tank,
        VehicleCombatState.Intact(tank.Durability),
        explosiveShell,
        rawDamage: 600,
        penetrated: true);

    // Heavy Armour receives 85% of Explosive damage: 600 * 0.85 = 510.
    AssertApproximately(510, result.DamageAfterResistance);
    AssertApproximately(510, result.HealthDamageApplied);
    AssertApproximately(510, result.ArmourDamageApplied);
    AssertApproximately(2140, result.StateAfter.Health);
    AssertApproximately(10490, result.StateAfter.Armour);
}

void TestArmourDamageMultiplier()
{
    var tank = TankCatalog.GallagherThornfallMkVI;
    var armourStrippingAmmo = new AmmoProfile(
        Name: "Test armour stripper",
        DamageType: DamageType.AntiTankKinetic,
        MinimumRawDamage: 100,
        MaximumRawDamage: 100,
        PenetrationMultiplier: 1,
        RequiresTankArmourPenetration: false,
        DegradesTankArmour: true,
        ArmourDamageMultiplier: 2);

    var result = ArmourWearCalculator.ApplyResolvedHit(
        tank,
        VehicleCombatState.Intact(tank.Durability),
        armourStrippingAmmo,
        rawDamage: 100,
        penetrated: false);

    // Heavy Armour receives 15 damage; armour multiplier doubles armour wear.
    AssertApproximately(15, result.HealthDamageApplied);
    AssertApproximately(30, result.ArmourDamageApplied);
}

void TestBaseChanceFloor()
{
    var tank = TankCatalog.GallagherThornfallMkVI;
    var intact = VehicleCombatState.Intact(tank.Durability);
    var shot = new ShotContext(DistanceMetres: 30);

    var chanceBefore = PenetrationCalculator.Calculate(
        tank.Durability,
        intact,
        AmmunitionCatalog.ArcRpg,
        shot);
    var hit = ArmourWearCalculator.ApplyResolvedHit(
        tank,
        intact,
        AmmunitionCatalog.ArcRpg,
        rawDamage: 647,
        penetrated: true);
    var chanceAfter = PenetrationCalculator.Calculate(
        tank.Durability,
        hit.StateAfter,
        AmmunitionCatalog.ArcRpg,
        shot);

    AssertApproximately(647, hit.ArmourDamageApplied);
    AssertApproximately(82.5, chanceBefore.FinalChancePercent);
    AssertApproximately(82.5, chanceAfter.FinalChancePercent);
}

void TestWearRaisesNextChance()
{
    var tank = TankCatalog.GallagherThornfallMkVI;
    var alreadyWorn = new VehicleCombatState(
        Health: tank.Durability.MaximumHealth,
        Armour: 7000);
    var shot = new ShotContext(DistanceMetres: 30, AngleBonusPercent: 40);

    var chanceBefore = PenetrationCalculator.Calculate(
        tank.Durability,
        alreadyWorn,
        AmmunitionCatalog.ArcRpg,
        shot);
    var hit = ArmourWearCalculator.ApplyResolvedHit(
        tank,
        alreadyWorn,
        AmmunitionCatalog.ArcRpg,
        rawDamage: 647,
        penetrated: true);
    var chanceAfter = PenetrationCalculator.Calculate(
        tank.Durability,
        hit.StateAfter,
        AmmunitionCatalog.ArcRpg,
        shot);

    AssertApproximately(647, hit.ArmourDamageApplied);
    AssertTrue(
        chanceAfter.FinalChancePercent > chanceBefore.FinalChancePercent,
        $"Expected chance to increase from {chanceBefore.FinalChancePercent}, " +
        $"got {chanceAfter.FinalChancePercent}.");
    AssertApproximately(100, chanceAfter.FinalChancePercent);
}

void TestBrigandProfile()
{
    var tank = TankCatalog.GallagherBrigandMkI;
    tank.Validate();

    AssertApproximately(2950, tank.Durability.MaximumHealth);
    AssertApproximately(11000, tank.Durability.MaximumArmour);
    AssertApproximately(885, tank.DisabledBelowHealth);

    var cannon = tank.Weapons.Single(item => item.Name == "30mm Cannon");
    AssertEqual(3, cannon.MagazineCapacity);
    AssertEqual(60, cannon.DedicatedAmmoCapacity);
    AssertApproximately(1.5, cannon.FiringCycleSeconds);
    AssertApproximately(2.5, cannon.ReloadSeconds);
    AssertTrue(cannon.ReloadIsPerRound);
    AssertEqual(AmmunitionCatalog.ThirtyMillimetre, cannon.CompatibleAmmunition.Single());
}

void TestBrigandMagazineTimeline()
{
    var cannon = TankCatalog.GallagherBrigandMkI.Weapons
        .Single(item => item.Name == "30mm Cannon");
    var state = WeaponRuntimeState.FullyLoaded(cannon);
    var shotTimes = new List<double>();

    for (var second = 0; second < 8; second++)
    {
        var tick = MagazineWeaponController.Advance(
            cannon,
            state,
            tickSeconds: 1,
            shouldFire: true);

        shotTimes.AddRange(tick.Shots.Select(item => second + item.OffsetSeconds));
        state = tick.State;
    }

    AssertSequence(
        new[] { 0d, 1.5, 3, 7 },
        shotTimes.Take(4).ToArray());
}

void TestBrigandRoundLoading()
{
    var cannon = TankCatalog.GallagherBrigandMkI.Weapons
        .Single(item => item.Name == "30mm Cannon");
    var state = new WeaponRuntimeState(
        RoundsInMagazine: 0,
        RoundsInReserve: 3,
        Action: WeaponAction.Ready,
        ActionRemainingSeconds: 0);
    var loadedAt = new List<double>();

    for (var second = 0; second < 8; second++)
    {
        var tick = MagazineWeaponController.Advance(
            cannon,
            state,
            tickSeconds: 1,
            shouldFire: false);

        loadedAt.AddRange(tick.Events
            .Where(item => item.Type == WeaponTimelineEventType.RoundLoaded)
            .Select(item => second + item.OffsetSeconds));
        state = tick.State;
    }

    AssertSequence(new[] { 2.5, 5, 7.5 }, loadedAt);
    AssertEqual(3, state.RoundsInMagazine);
    AssertEqual(0, state.RoundsInReserve);
}

void TestOneSecondDuel()
{
    var brigand = TankCatalog.GallagherBrigandMkI;
    var bardiche = TankCatalog.Bardiche86Ka;
    var scenario = new DuelScenario(
        First: DuelParticipantSetup.Standard(
            id: "Brigand",
            tank: brigand,
            weaponName: "30mm Cannon",
            ammunition: AmmunitionCatalog.ThirtyMillimetre,
            approachSpeedMetresPerSecond: brigand.Mobility.RoadSpeedMetresPerSecond),
        Second: DuelParticipantSetup.Standard(
            id: "Bardiche",
            tank: bardiche,
            weaponName: "68mm Short-Barrel Cannon",
            ammunition: AmmunitionCatalog.SixtyEightMillimetre,
            approachSpeedMetresPerSecond: bardiche.Mobility.RoadSpeedMetresPerSecond),
        InitialDistanceMetres: 60,
        RandomSeed: 42,
        TickSeconds: 1,
        MaximumDurationSeconds: 120);

    var result = TankDuelSimulator.Run(scenario);
    var shots = result.Shots.ToArray();

    AssertTrue(
        result.Outcome != DuelOutcome.Timeout,
        $"Duel timed out after {result.DurationSeconds}s with " +
        $"{result.First.Vehicle.Health:0.##}/{result.Second.Vehicle.Health:0.##} health.");
    AssertTrue(
        result.First.IsDestroyed || result.Second.IsDestroyed,
        "Duel ended without a destroyed participant.");
    AssertTrue(shots.Length > 0, "Duel produced no shots.");
    AssertTrue(shots
        .Where(shot => shot.Penetrated && shot.TargetHealthAfter > 0)
        .All(shot => Math.Abs(shot.HealthDamage - shot.ArmourDamage) < 0.000001),
        "A nonlethal penetrating hit applied different health and armour damage.");
    AssertTrue(shots
        .Where(shot => shot.ShooterId == "Brigand")
        .All(shot => shot.DistanceMetres <= 40.000001),
        "Brigand fired outside 40m.");
    AssertTrue(shots
        .Where(shot => shot.ShooterId == "Bardiche")
        .All(shot => shot.DistanceMetres <= 35.000001),
        "Bardiche fired outside 35m.");
}

void TestRangeAdvantageOpeningShot()
{
    var scenario = CreateBrigandVsThornfallScenario(
        seed: 7,
        captureTimeline: true,
        grantOpeningShot: true) with { EncounterStartDistanceMetres = 50 };

    var result = TankDuelSimulator.Run(scenario);
    var openingTick = result.Ticks.First();
    var openingShot = openingTick.Shots.Single();

    AssertApproximately(0, openingTick.TimeSeconds);
    AssertEqual("Brigand", openingShot.ShooterId);
    AssertApproximately(40, openingShot.DistanceMetres);
    AssertEqual(2, openingTick.First.Weapon.RoundsInMagazine);
    AssertEqual(2, openingTick.Second.Weapon.RoundsInMagazine);
}

void TestNoOpeningShotInsideSharedRange()
{
    var scenario = CreateBrigandVsThornfallScenario(7, true, true);
    var baseline = TankDuelSimulator.Run(scenario with { GrantLongerRangeOpeningShot = false });
    var result = TankDuelSimulator.Run(scenario);
    AssertTrue(baseline.Shots.SequenceEqual(result.Shots), "Opening toggle changed a mutual-range encounter.");
    AssertEqual(baseline.Outcome, result.Outcome);
    AssertEqual(2, result.Shots.Count(shot => shot.TimeSeconds == 0));
}

void TestSecondaryWeaponOpeningShot()
{
    var scenario = new DuelScenario(
        First: DuelParticipantSetup.StandardAllWeapons("Thornfall", TankCatalog.GallagherThornfallMkVI, 0),
        Second: DuelParticipantSetup.StandardAllWeapons("Bardiche", TankCatalog.Bardiche86Ka, 0),
        InitialDistanceMetres: 40, RandomSeed: 7, TickSeconds: 1, MaximumDurationSeconds: 5,
        GrantLongerRangeOpeningShot: true, CaptureTimeline: true, EncounterStartDistanceMetres: 50);
    var opening = TankDuelSimulator.Run(scenario).Ticks.First().Shots.Single();
    AssertEqual("Bardiche", opening.ShooterId);
    AssertEqual("12.7mm Coaxial Machine Gun", opening.WeaponName);
    AssertApproximately(45, opening.DistanceMetres);
}

void TestTremolaDelayedImpact()
{
    var nemesis = TankCatalog.All.Single(tank => tank.CommonName == "Nemesis");
    var thornfall = TankCatalog.GallagherThornfallMkVI;
    var scenario = new DuelScenario(
        First: DuelParticipantSetup.Standard("Thornfall", thornfall, thornfall.Weapons[0].Name,
            AmmunitionCatalog.ArcRpg, 0) with { InitialVehicleState = new VehicleCombatState(100, 0) },
        Second: DuelParticipantSetup.Standard("Nemesis", nemesis,
            nemesis.Weapons.Single(weapon => weapon.CompatibleAmmunition.Contains(AmmunitionCatalog.TremolaGrenade)).Name,
            AmmunitionCatalog.TremolaGrenade, 0) with { InitialVehicleState = new VehicleCombatState(100, 0) },
        InitialDistanceMetres: 20, RandomSeed: 22, TickSeconds: 1, MaximumDurationSeconds: 10,
        CaptureTimeline: true);
    foreach (var tick in new[] { 1d, 10d })
    {
        var result = TankDuelSimulator.Run(scenario with { TickSeconds = tick });
        AssertEqual(DuelOutcome.MutualDestruction, result.Outcome);
        AssertEqual(1, result.SecondShotsFired);
        var grenade = result.Shots.Single(shot => shot.ShooterId == "Nemesis");
        AssertEqual<double?>(0, grenade.FiredAtSeconds);
        AssertApproximately(4, grenade.TimeSeconds);
        AssertApproximately(4, result.DurationSeconds);
    }

    var beforeFuse = TankDuelSimulator.Run(scenario with { MaximumDurationSeconds = 3 });
    AssertEqual(DuelOutcome.FirstParticipantWon, beforeFuse.Outcome);
    AssertEqual(1, beforeFuse.SecondShotsFired);
    AssertEqual(0, beforeFuse.SecondPenetrations);
}

void TestMinimumFiringRange()
{
    DuelResult RunAtDistance(double distance) =>
        TankDuelSimulator.Run(new DuelScenario(
            First: DuelParticipantSetup.StandardAllWeapons(
                "Sarissa",
                TankCatalog.Lance46Sarissa,
                approachSpeedMetresPerSecond: 0),
            Second: DuelParticipantSetup.StandardAllWeapons(
                "Silverhand",
                TankCatalog.SilverhandMkIV,
                approachSpeedMetresPerSecond: 0),
            InitialDistanceMetres: distance,
            RandomSeed: 91,
            TickSeconds: 1,
            MaximumDurationSeconds: 5,
            CaptureTimeline: true));

    var tooClose = RunAtDistance(30);
    var withinRange = RunAtDistance(150);

    AssertEqual(0, tooClose.FirstShotsFired);
    AssertTrue(withinRange.FirstShotsFired > 0);
    AssertTrue(withinRange.Shots
        .Where(shot => shot.ShooterId == "Sarissa")
        .All(shot => shot.DistanceMetres is >= 120 and <= 250));
}

void TestBatchAggregation()
{
    var stage = CreateBatchStage(iterations: 200, seed: 99);
    var result = BatchSimulationRunner.Run(stage);
    var accountedFor =
        result.FirstWins +
        result.SecondWins +
        result.MutualDestructions +
        result.Timeouts;

    AssertEqual(200, accountedFor);
    AssertTrue(result.AverageShots > 0);
    AssertTrue(result.AveragePenetrations > 0);
}

void TestBatchReproducibility()
{
    var stage = CreateBatchStage(iterations: 100, seed: 12345);

    var firstRun = BatchSimulationRunner.Run(stage);
    var secondRun = BatchSimulationRunner.Run(stage);

    AssertEqual(firstRun.FirstWins, secondRun.FirstWins);
    AssertEqual(firstRun.SecondWins, secondRun.SecondWins);
    AssertEqual(firstRun.MutualDestructions, secondRun.MutualDestructions);
    AssertEqual(firstRun.Timeouts, secondRun.Timeouts);
    AssertApproximately(firstRun.AverageDurationSeconds, secondRun.AverageDurationSeconds);
    AssertApproximately(firstRun.AverageShots, secondRun.AverageShots);
}

void TestLargeTickBatchEquivalence()
{
    var oneSecond = CreateBatchStage(iterations: 100, seed: 54_321) with
    {
        TickSeconds = 1,
        MaximumDuelDurationSeconds = 300
    };
    var wholeDuel = oneSecond with { TickSeconds = 300 };

    var expected = BatchSimulationRunner.Run(oneSecond);
    var actual = BatchSimulationRunner.Run(wholeDuel);

    AssertEqual(expected.FirstWins, actual.FirstWins);
    AssertEqual(expected.SecondWins, actual.SecondWins);
    AssertEqual(expected.MutualDestructions, actual.MutualDestructions);
    AssertEqual(expected.Timeouts, actual.Timeouts);
    AssertApproximately(expected.AverageDurationSeconds, actual.AverageDurationSeconds);
    AssertApproximately(expected.AverageShots, actual.AverageShots);
    AssertApproximately(expected.AveragePenetrations, actual.AveragePenetrations);
}

void TestTankCatalogCompleteness()
{
    AssertEqual(37, TankCatalog.All.Count);
    AssertEqual(17, TankCatalog.Colonials.Count);
    AssertEqual(20, TankCatalog.Wardens.Count);
    AssertTrue(TankCatalog.All.All(tank => tank.GameVersion == "1.68"));
    AssertTrue(TankCatalog.All.All(tank => tank.Weapons.Count > 0));
    AssertTrue(TankCatalog.All.All(tank => tank.Resistances == ResistanceCatalog.HeavyArmour));
    AssertTrue(TankCatalog.All.All(tank => tank.Durability.MaximumArmour > 0));

    var expectedNames = new[]
    {
        "Silverhand - Mk. IV",
        "Silverhand Lordscar - Mk. X",
        "90T-v “Nemesis”",
        "85K-b “Falchion”",
        "85K-a “Spatha”",
        "85V-g “Talos”",
        "86K-a “Bardiche”",
        "86K-c “Ranseur”",
        "Gallagher Brigand Mk. I",
        "Gallagher Thornfall Mk. VI",
        "Gallagher Highwayman Mk. III",
        "Gallagher Outlaw Mk. II",
        "Noble Widow MK. XIV",
        "Silverhand Chieftain - Mk. VI",
        "Lance-25 “Hasta”",
        "Lance-36",
        "Lance-46 “Sarissa”",
        "HC-2 “Scorpion”",
        "H-10 “Pelekys”",
        "H-19 “Vulcan”",
        "H-5 “Hatchet”",
        "H-8 “Kranesca”",
        "HA-1 “Sagaris”",
        "HC-7 “Ballista”",
        "O-75b “Ares”",
        "Flood Juggernaut Mk. VII",
        "Flood Mk. I",
        "Flood Mk. IX Stain",
        "Noble Firebrand Mk. XVII",
        "Devitt Ironhide Mk. IV",
        "Devitt Mk. III",
        "Devitt-Caine Mk. IV MMR",
        "Sharkey-Devitt Birdeater Mk. I",
        "King Gallant Mk. II",
        "King Jester Mk. I-1",
        "King Spire Mk. I",
        "Cullen Predator Mk. III"
    };

    AssertExactSequence(expectedNames, TankCatalog.All.Select(tank => tank.Name).ToArray());

    var expectedDurability = new Dictionary<string, (double Health, double Armour, double MinPen, double MaxPen)>
    {
        ["Silverhand - Mk. IV"] = (3100, 17000, 25, 67),
        ["Silverhand Lordscar - Mk. X"] = (3100, 14500, 28, 67),
        ["90T-v “Nemesis”"] = (3650, 10500, 33, 67),
        ["85K-b “Falchion”"] = (3650, 12725, 33, 67),
        ["85K-a “Spatha”"] = (3650, 13550, 33, 67),
        ["85V-g “Talos”"] = (4000, 13550, 33, 67),
        ["86K-a “Bardiche”"] = (4000, 15650, 23, 67),
        ["86K-c “Ranseur”"] = (4000, 15650, 23, 67),
        ["Gallagher Brigand Mk. I"] = (2950, 11000, 33, 67),
        ["Gallagher Thornfall Mk. VI"] = (2650, 11000, 33, 67),
        ["Gallagher Highwayman Mk. III"] = (2950, 11000, 33, 67),
        ["Gallagher Outlaw Mk. II"] = (2950, 11000, 33, 67),
        ["Noble Widow MK. XIV"] = (2200, 17650, 22, 50),
        ["Silverhand Chieftain - Mk. VI"] = (3100, 15000, 25, 67),
        ["Lance-25 “Hasta”"] = (6250, 15650, 20, 50),
        ["Lance-36"] = (6250, 15650, 25, 50),
        ["Lance-46 “Sarissa”"] = (6250, 12000, 25, 50),
        ["HC-2 “Scorpion”"] = (3300, 9800, 30, 75),
        ["H-10 “Pelekys”"] = (1750, 7250, 35, 67),
        ["H-19 “Vulcan”"] = (1950, 9100, 33, 67),
        ["H-5 “Hatchet”"] = (1950, 9100, 33, 67),
        ["H-8 “Kranesca”"] = (2250, 9100, 33, 67),
        ["HA-1 “Sagaris”"] = (1950, 9100, 33, 67),
        ["HC-7 “Ballista”"] = (3300, 11500, 30, 75),
        ["O-75b “Ares”"] = (9250, 15650, 25, 50),
        ["Flood Juggernaut Mk. VII"] = (5100, 16250, 23, 50),
        ["Flood Mk. I"] = (5100, 15650, 25, 50),
        ["Flood Mk. IX Stain"] = (4800, 12000, 25, 50),
        ["Noble Firebrand Mk. XVII"] = (2200, 17650, 22, 50),
        ["Devitt Ironhide Mk. IV"] = (1950, 14000, 30, 67),
        ["Devitt Mk. III"] = (1950, 10000, 30, 67),
        ["Devitt-Caine Mk. IV MMR"] = (1950, 10000, 30, 67),
        ["Sharkey-Devitt Birdeater Mk. I"] = (1950, 9100, 33, 67),
        ["King Gallant Mk. II"] = (1350, 8500, 50, 90),
        ["King Jester Mk. I-1"] = (1350, 6500, 50, 90),
        ["King Spire Mk. I"] = (1350, 8000, 50, 90),
        ["Cullen Predator Mk. III"] = (12000, 17650, 22, 50)
    };

    foreach (var tank in TankCatalog.All)
    {
        var expected = expectedDurability[tank.Name];
        AssertApproximately(expected.Health, tank.Durability.MaximumHealth);
        AssertApproximately(expected.Armour, tank.Durability.MaximumArmour);
        AssertApproximately(
            expected.MinPen,
            tank.Durability.BasePenetrationChancePercent);
        AssertApproximately(
            expected.MaxPen,
            tank.Durability.MaximumPenetrationChancePercent);
    }

    var spatha = TankCatalog.Spatha85Ka.Weapons.Single();
    AssertApproximately(40, spatha.MaximumRangeMetres);
    AssertApproximately(3.5, spatha.ReloadSeconds);
    AssertApproximately(12, WeaponEffectivenessCalculator.SustainedRoundsPerMinute(spatha));
    AssertApproximately(37.5, TankCatalog.Talos85Vg.Weapons.Single().MaximumRangeMetres);

    var bardiche = TankCatalog.Bardiche86Ka.Weapons[0];
    AssertEqual(2, bardiche.MagazineCapacity);
    AssertEqual(45, bardiche.DedicatedAmmoCapacity);
    AssertTrue(bardiche.ReloadIsPerRound);
    AssertApproximately(0.25, TankCatalog.SilverhandMkIV.SubsystemDisableChances[VehicleSubsystem.Tracks]);
    AssertApproximately(0.23, TankCatalog.NobleWidowMkXIV.SubsystemDisableChances[VehicleSubsystem.Tracks]);
}

void TestUnarmouredLandTargets()
{
    AssertEqual(5, LandVehicleReferenceCatalog.All.Count);
    AssertEqual(3, LandVehicleReferenceCatalog.UnarmouredTargets.Count);
    ICombatTargetProfile oracle = LandVehicleReferenceCatalog.UnarmouredTargets
        .Single(item => item.Name == "Kb-12 “Oracle”");
    AssertTrue(!oracle.HasTankArmour);
    AssertApproximately(375, oracle.DisabledBelowHealth);

    var state = new VehicleCombatState(oracle.MaximumHealth, 0);
    var ammo = AmmunitionCatalog.FortyMillimetre;
    var hit = ArmourWearCalculator.ApplyResolvedHit(
        oracle, state, ammo, ammo.AverageRawDamage, penetrated: false);
    AssertApproximately(420, hit.HealthDamageApplied);
    AssertApproximately(0, hit.ArmourDamageApplied);
    var weapon = TankCatalog.All.Single(tank => tank.CommonName == "Silverhand").Weapons
        .Single(item => item.CompatibleAmmunition.Contains(ammo));
    var effectiveness = WeaponEffectivenessCalculator.Calculate(
        oracle, state, weapon, ammo, new ShotContext(20));
    AssertApproximately(1, effectiveness.ExpectedShotsToDisable);
    AssertApproximately(2, effectiveness.ExpectedShotsToDestroy);
}

void TestCombatTargetProtectionModel()
{
    ICombatTargetProfile tank = TankCatalog.GallagherThornfallMkVI;
    AssertTrue(tank.HasTankArmour);
    AssertTrue(tank.TankArmour is not null);
    AssertApproximately(
        TankCatalog.GallagherThornfallMkVI.Durability.MaximumHealth,
        tank.MaximumHealth);
    AssertEqual(
        VehicleResistanceType.HeavyArmour,
        tank.Resistances.Type);

    ICombatTargetProfile fieldWeapon = FieldWeaponCatalog.All.Single(item =>
        item.Name.Contains("Koronides", StringComparison.Ordinal));
    AssertTrue(!fieldWeapon.HasTankArmour);
    AssertTrue(fieldWeapon.TankArmour is null);
    AssertEqual(
        VehicleResistanceType.LightArmour,
        fieldWeapon.Resistances.Type);
}

void TestArmouredFightingVehicleCatalog()
{
    var vehicles = ArmouredFightingVehicleCatalog.All;
    string[] expectedNames =
    [
        "T3 “Xiphos”",
        "T5 “Percutio”",
        "T8 “Gemini”",
        "HH-a “Javelin”",
        "HH-b “Hoplite”",
        "HH-d “Peltast”",
        "AB-11 “Doru”",
        "AB-8 “Acheron”",
        "T12 “Actaeon” Tankette",
        "T13 “Deioneus” Rocket Battery",
        "T14 “Vesta” Tankette",
        "T20 “Ixion” Tankette",
        "O'Brien V.110",
        "O'Brien V.113 Gravekeeper",
        "O'Brien V.121 Highlander",
        "O'Brien V.130 Wild Jack",
        "O'Brien V.190 Knave",
        "O'Brien V.101 Freeman",
        "O'Brien V.200 Squire",
        "Niska Mk. I Gun Motor Carriage",
        "Niska Mk. II Blinder",
        "Niska Mk. III Scar Twin",
        "Niska-Rycker Mk. IX Skycaller",
        "Mulloy LPC"
    ];
    var expectedProtection = new Dictionary<
        string,
        (double Health, double Armour, double MinPen, double MaxPen,
            VehicleResistanceType Resistance)>
    {
        ["T3 “Xiphos”"] = (1250, 2100, 85, 95, VehicleResistanceType.LightArmour),
        ["T5 “Percutio”"] = (1250, 2100, 85, 95, VehicleResistanceType.LightArmour),
        ["T8 “Gemini”"] = (1250, 2350, 85, 95, VehicleResistanceType.LightArmour),
        ["HH-a “Javelin”"] = (1350, 3200, 75, 90, VehicleResistanceType.LightArmour),
        ["HH-b “Hoplite”"] = (1500, 4600, 65, 90, VehicleResistanceType.LightArmour),
        ["HH-d “Peltast”"] = (1350, 3200, 75, 90, VehicleResistanceType.LightArmour),
        ["AB-11 “Doru”"] = (1000, 5450, 55, 90, VehicleResistanceType.LightArmour),
        ["AB-8 “Acheron”"] = (1000, 5450, 55, 90, VehicleResistanceType.LightArmour),
        ["T12 “Actaeon” Tankette"] = (1150, 7200, 60, 90, VehicleResistanceType.HeavyArmour),
        ["T13 “Deioneus” Rocket Battery"] = (1350, 7200, 55, 80, VehicleResistanceType.HeavyArmour),
        ["T14 “Vesta” Tankette"] = (1350, 7200, 55, 80, VehicleResistanceType.HeavyArmour),
        ["T20 “Ixion” Tankette"] = (1350, 7200, 55, 80, VehicleResistanceType.HeavyArmour),
        ["O'Brien V.110"] = (1150, 2700, 85, 95, VehicleResistanceType.LightArmour),
        ["O'Brien V.113 Gravekeeper"] = (1250, 2450, 85, 95, VehicleResistanceType.LightArmour),
        ["O'Brien V.121 Highlander"] = (1250, 2700, 85, 95, VehicleResistanceType.LightArmour),
        ["O'Brien V.130 Wild Jack"] = (1250, 2700, 85, 95, VehicleResistanceType.LightArmour),
        ["O'Brien V.190 Knave"] = (1500, 2100, 75, 95, VehicleResistanceType.LightArmour),
        ["O'Brien V.101 Freeman"] = (1500, 2100, 75, 95, VehicleResistanceType.LightArmour),
        ["O'Brien V.200 Squire"] = (1500, 2100, 75, 95, VehicleResistanceType.LightArmour),
        ["Niska Mk. I Gun Motor Carriage"] = (1500, 4600, 65, 90, VehicleResistanceType.LightArmour),
        ["Niska Mk. II Blinder"] = (1500, 4600, 65, 90, VehicleResistanceType.LightArmour),
        ["Niska Mk. III Scar Twin"] = (1500, 4600, 65, 90, VehicleResistanceType.LightArmour),
        ["Niska-Rycker Mk. IX Skycaller"] = (1500, 4600, 65, 90, VehicleResistanceType.LightArmour),
        ["Mulloy LPC"] = (1000, 5450, 55, 90, VehicleResistanceType.LightArmour)
    };

    AssertEqual(24, vehicles.Count);
    AssertExactSequence(
        expectedNames,
        vehicles.Select(vehicle => vehicle.Name).ToArray());
    AssertEqual(12, ArmouredFightingVehicleCatalog.Colonials.Count);
    AssertEqual(12, ArmouredFightingVehicleCatalog.Wardens.Count);
    AssertEqual(
        9,
        vehicles.Count(vehicle =>
            vehicle.Class == ArmouredFightingVehicleClass.ArmouredCar));
    AssertEqual(
        1,
        vehicles.Count(vehicle =>
            vehicle.Class ==
            ArmouredFightingVehicleClass.ArmouredRocketPlatform));
    AssertEqual(
        4,
        vehicles.Count(vehicle =>
            vehicle.Class == ArmouredFightingVehicleClass.Tankette));
    AssertEqual(
        3,
        vehicles.Count(vehicle =>
            vehicle.Class == ArmouredFightingVehicleClass.LandingApc));
    AssertEqual(
        7,
        vehicles.Count(vehicle =>
            vehicle.Class == ArmouredFightingVehicleClass.HalfTrack));
    AssertEqual(
        20,
        vehicles.Count(vehicle =>
            vehicle.ResistanceType == VehicleResistanceType.LightArmour));
    AssertEqual(
        4,
        vehicles.Count(vehicle =>
            vehicle.ResistanceType == VehicleResistanceType.HeavyArmour));
    AssertTrue(vehicles.All(vehicle =>
        vehicle.HasTankArmour &&
        vehicle.Durability.MaximumArmour > 0 &&
        vehicle.GameVersion == GameData.Version));
    AssertTrue(vehicles.All(vehicle =>
        !vehicle.Name.Contains("Flying Squid", StringComparison.Ordinal)));

    foreach (var vehicle in vehicles)
    {
        var expected = expectedProtection[vehicle.Name];
        AssertApproximately(expected.Health, vehicle.MaximumHealth);
        AssertApproximately(expected.Armour, vehicle.Durability.MaximumArmour);
        AssertApproximately(
            expected.MinPen,
            vehicle.Durability.BasePenetrationChancePercent);
        AssertApproximately(
            expected.MaxPen,
            vehicle.Durability.MaximumPenetrationChancePercent);
        AssertEqual(expected.Resistance, vehicle.ResistanceType);
    }

    var xiphos = vehicles.Single(vehicle =>
        vehicle.Name == "T3 “Xiphos”");
    AssertApproximately(1250, xiphos.Durability.MaximumHealth);
    AssertApproximately(2100, xiphos.Durability.MaximumArmour);
    AssertApproximately(
        85,
        xiphos.Durability.BasePenetrationChancePercent);
    AssertApproximately(
        95,
        xiphos.Durability.MaximumPenetrationChancePercent);
    AssertEqual(VehicleResistanceType.LightArmour, xiphos.ResistanceType);

    var actaeon = vehicles.Single(vehicle =>
        vehicle.Name == "T12 “Actaeon” Tankette");
    AssertEqual(VehicleResistanceType.HeavyArmour, actaeon.ResistanceType);
    AssertApproximately(7200, actaeon.Durability.MaximumArmour);

    var mulloy = vehicles.Single(vehicle => vehicle.Name == "Mulloy LPC");
    AssertApproximately(0.50, mulloy.DisableThresholdPercent);
    AssertApproximately(500, mulloy.DisabledBelowHealth);
    AssertApproximately(
        0.15,
        mulloy.SubsystemDisableChances[VehicleSubsystem.Tracks]);
}

void TestArmouredVehicleWeaponInstallations()
{
    var vehicles = ArmouredFightingVehicleCatalog.All;
    var tripodVehicles = vehicles.Where(vehicle =>
        vehicle.WeaponInstallations.Any(installation =>
            installation.InstallationType ==
            VehicleWeaponInstallationType.DetachableTripodMount)).ToArray();

    AssertEqual(3, tripodVehicles.Length);
    AssertTrue(tripodVehicles.All(vehicle =>
        vehicle.InstalledWeapons.Count == 0 &&
        vehicle.WeaponInstallations.Single().IsEmpty &&
        vehicle.WeaponInstallations.Single()
            .CompatibleMountedEquipment.Count == 7));

    var unarmedBaseVehicles = vehicles.Where(vehicle =>
        vehicle.WeaponInstallations.Count == 0).ToArray();
    AssertEqual(2, unarmedBaseVehicles.Length);
    AssertTrue(unarmedBaseVehicles.Any(vehicle =>
        vehicle.Name == "AB-8 “Acheron”"));
    AssertTrue(unarmedBaseVehicles.Any(vehicle =>
        vehicle.Name == "Mulloy LPC"));

    var scarTwin = vehicles.Single(vehicle =>
        vehicle.Name == "Niska Mk. III Scar Twin");
    AssertEqual(2, scarTwin.InstalledWeapons.Count);

    var squire = vehicles.Single(vehicle =>
        vehicle.Name == "O'Brien V.200 Squire");
    AssertTrue(squire.RequiresDeploymentToFire);
    AssertEqual(
        AmmunitionCatalog.ThreeCHighExplosiveRocket,
        squire.InstalledWeapons.Single().CompatibleAmmunition.Single());
    AssertApproximately(
        375,
        squire.InstalledWeapons.Single().MinimumRangeMetres);
    AssertApproximately(
        500,
        squire.InstalledWeapons.Single().MaximumRangeMetres);
}

void TestMainBattleTankCatalogTag()
{
    var mainBattleTanks = TankCatalog.All
        .Where(tank => tank.CatalogTags.HasFlag(
            VehicleCatalogTag.MainBattleTank))
        .ToArray();
    var battleAndSuperTanks = TankCatalog.All
        .Where(tank => tank.CatalogTags.HasFlag(
            VehicleCatalogTag.BattleOrSuperTank))
        .ToArray();

    AssertEqual(13, mainBattleTanks.Length);
    AssertEqual(8, battleAndSuperTanks.Length);
    AssertTrue(battleAndSuperTanks.All(tank =>
        tank.Class is TankClass.BattleTank or TankClass.SuperTank));
    AssertEqual(6, battleAndSuperTanks.Count(
        tank => tank.Class == TankClass.BattleTank));
    AssertEqual(2, battleAndSuperTanks.Count(
        tank => tank.Class == TankClass.SuperTank));
    AssertTrue(!mainBattleTanks.Intersect(battleAndSuperTanks).Any());
}

void TestUpdate68InfantryAmmunition()
{
    var silverhand = TankCatalog.All.Single(tank => tank.CommonName == "Silverhand");
    var intact = new VehicleCombatState(
        silverhand.MaximumHealth, silverhand.Durability.MaximumArmour);
    var bolt = AmmunitionCatalog.BoltOfZeus;
    var arrow = AmmunitionCatalog.WhiteArrow;

    AssertApproximately(50, PenetrationCalculator.Calculate(
        silverhand.Durability, intact, bolt, new ShotContext(15)).FinalChancePercent);
    AssertApproximately(55, PenetrationCalculator.Calculate(
        silverhand.Durability, intact, bolt, new ShotContext(10)).FinalChancePercent);
    AssertApproximately(95, PenetrationCalculator.Calculate(
        silverhand.Durability, intact, bolt, new ShotContext(10, 40)).FinalChancePercent);
    AssertApproximately(2, bolt.GetSubsystemDisableChanceMultiplier(VehicleSubsystem.Tracks));
    AssertApproximately(2, bolt.GetSubsystemDisableChanceMultiplier(VehicleSubsystem.FuelTank));
    AssertApproximately(1.5, bolt.GetSubsystemDisableChanceMultiplier(VehicleSubsystem.TurretOrCannon));

    var boltHit = ArmourWearCalculator.ApplyResolvedHit(silverhand, intact, bolt, 1000, penetrated: true);
    AssertApproximately(1000, boltHit.HealthDamageApplied);
    AssertApproximately(1000, boltHit.ArmourDamageApplied);
    var bounce = ArmourWearCalculator.ApplyResolvedHit(silverhand, intact, bolt, 1000, penetrated: false);
    AssertEqual(intact, bounce.StateAfter);

    AssertEqual(DamageType.AntiTankExplosive, arrow.DamageType);
    var arrowHit = ArmourWearCalculator.ApplyResolvedHit(silverhand, intact, arrow, arrow.AverageRawDamage, penetrated: false);
    AssertApproximately(100, arrowHit.HealthDamageApplied);
    AssertApproximately(100, arrowHit.ArmourDamageApplied);
    AssertTrue(!arrow.IsArmouredCombatAmmunition && !bolt.IsArmouredCombatAmmunition);
}

void TestAircraftGroundAttack()
{
    AssertEqual(7, AircraftCatalog.All.Count);
    var wyvern = AircraftCatalog.All.Single(plane => plane.Name == "Tulka S2 Wyvern").GroundAttack;
    var myrmidon = AircraftCatalog.All.Single(plane => plane.Name.Contains("Myrmidon")).GroundAttack;
    var koronides = FieldWeaponCatalog.All.Single(gun => gun.Class == FieldWeaponClass.FieldArtillery);
    AssertEqual(VehicleResistanceType.LightArmour, koronides.ResistanceType);
    AssertTrue(((ICombatTargetProfile)koronides).TankArmour is null);
    var fieldState = new VehicleCombatState(koronides.MaximumHealth, 0);

    var barrage = AirStrikeCalculator.Calculate(wyvern, koronides, fieldState, 12, 50, 0);
    AssertApproximately(220, barrage.DamageAfterResistancePerImpact);
    AssertEqual<int?>(4, barrage.ImpactToDisable);
    AssertEqual<int?>(5, barrage.ImpactToDestroy);
    AssertEqual<double?>(1.5, barrage.TimeToDisableSeconds);
    AssertEqual<double?>(2, barrage.TimeToDestroySeconds);
    AssertApproximately(0, barrage.FinalState.Health);
    AssertApproximately(0, barrage.FirstImpact.ArmourDamageApplied);
    var shortBurst = AirStrikeCalculator.Calculate(wyvern, koronides, fieldState, 4, 50, 0);
    AssertApproximately(120, shortBurst.FinalState.Health);
    AssertEqual<int?>(null, shortBurst.ImpactToDestroy);
    AssertEqual<int?>(5, shortBurst.HitsRequiredToDestroy);
    AssertEqual<int?>(4, shortBurst.HitsRequiredToDisable);

    var edge = AirStrikeCalculator.Calculate(wyvern, koronides, fieldState, 1, 75, 1.25);
    AssertTrue(edge.IsInRange);
    AssertApproximately(110, edge.DamageAfterResistancePerImpact);
    var tooFar = AirStrikeCalculator.Calculate(wyvern, koronides, fieldState, 12, 75.1, 0);
    AssertTrue(!tooFar.IsInRange && tooFar.FinalState == fieldState);
    var outsideBlast = AirStrikeCalculator.Calculate(wyvern, koronides, fieldState, 12, 45, 2);
    AssertTrue(outsideBlast.IsInRange && outsideBlast.FinalState == fieldState);
    AssertThrows<ArgumentOutOfRangeException>(() =>
        AirStrikeCalculator.Calculate(wyvern, koronides, fieldState, 13, 30, 0));

    var tank = TankCatalog.All.Single(item => item.CommonName == "Silverhand");
    var tankState = new VehicleCombatState(tank.MaximumHealth, tank.Durability.MaximumArmour);
    var dive = AirStrikeCalculator.Calculate(myrmidon, tank, tankState, 2, 0, 4);
    AssertApproximately(0.5, dive.BlastDamageMultiplier);
    AssertApproximately(468.5, dive.DamageAfterResistancePerImpact);
    AssertApproximately(tankState.Health - 937, dive.FinalState.Health);
    AssertApproximately(tankState.Armour - 937, dive.FinalState.Armour);
    AssertEqual<int?>(null, dive.ImpactToDisable);
    AssertApproximately(7, myrmidon.Ammunition.GetSubsystemDisableChanceMultiplier(VehicleSubsystem.Tracks));
    var harpy = AircraftCatalog.All.Single(plane => plane.Name.Contains("Harpy"));
    AssertEqual(2, harpy.AttackOptions.Count());
    AssertTrue(harpy.GroundAttack.SingleImpactSample);
    AssertApproximately(35.15625, AirStrikeCalculator.Calculate(
        harpy.GroundAttack, tank, tankState, 1, 0, 0).DamageAfterResistancePerImpact);
    AssertEqual<double?>(5, AircraftCatalog.All.Single(plane => plane.Name.Contains("White Raven")).GroundAttack.ReloadSeconds);
    var heavyBomb = AircraftCatalog.All.Single(plane => plane.Name.Contains("Tzykalia")).GroundAttack;
    AssertEqual(35, heavyBomb.PayloadCapacity);
    AssertEqual(DamageType.BombHighExplosive, heavyBomb.Ammunition.DamageType);
    AssertApproximately(360, AirStrikeCalculator.Calculate(heavyBomb, tank, tankState, 1, 0, 7).DamageAfterResistancePerImpact);
    var siren = AircraftCatalog.All.Single(plane => plane.Name.Contains("Siren")).GroundAttack;
    var onLand = AirStrikeCalculator.Calculate(siren, tank, tankState, 2, 0, 0);
    AssertTrue(!onLand.CanTarget && onLand.FinalState == tankState);
}

void TestNavalTargets()
{
    AssertEqual(19, SmallShipCatalog.All.Count);
    AssertEqual(12, SmallShipCatalog.All.Select(ship => ship.Class).Distinct().Count());
    AssertEqual(19, LaboratoryTargetCatalog.Get(LaboratoryTargetCategory.SmallShips).Count);
    var labTanks = LaboratoryTargetCatalog.Get(LaboratoryTargetCategory.Tanks);
    AssertEqual(TankCatalog.All.Count + 2, labTanks.Count);
    foreach (var target in labTanks.OfType<LandVehicleReference>())
    {
        AssertTrue(target.HasUnquantifiedTankArmour && target.TankArmour is null);
        AssertEqual(VehicleResistanceType.HeavyArmour, target.ResistanceType);
        AssertEqual<double?>(25, target.IntactArmourPenetrationChancePercent);
        AssertApproximately(62.5, PenetrationCalculator.CalculateForIntactArmour(
            target.IntactArmourPenetrationChancePercent!.Value, AmmunitionCatalog.ArcRpg, new ShotContext(10, 40))
            .FinalChancePercent);
        AssertEqual(LaboratoryTargetCategory.Tanks, LaboratoryTargetCatalog.CategoryOf(target));
    }
    AssertTrue(LaboratoryTargetCatalog.Get(LaboratoryTargetCategory.FieldWeapons).All(target => target is FieldWeaponProfile));
    AssertTrue(LaboratoryTargetCatalog.Get(LaboratoryTargetCategory.OtherVehicles).All(
        target => target is ArmouredFightingVehicleProfile or UnarmouredLandVehicleTarget));
    var expectedShip = new double[] { .50, .15, 1, .30, .50, .01, .01, .75, 1, 1, .01, .01, .75 };
    var expectedArmoured = new double[] { .50, .15, .50, .30, .50, .01, .01, .75, 0, 1, .01, .01, .75 };
    AssertSequence(expectedShip, Enum.GetValues<DamageType>().Select(ResistanceCatalog.Ship.GetDamageTakenMultiplier).ToArray());
    AssertSequence(expectedArmoured, Enum.GetValues<DamageType>().Select(ResistanceCatalog.ArmouredShip.GetDamageTakenMultiplier).ToArray());

    ICombatTargetProfile charon = SmallShipCatalog.All.Single(ship => ship.Name.Contains("Charon"));
    ICombatTargetProfile strider = SmallShipCatalog.All.Single(ship => ship.Name == "Strider");
    AssertTrue(charon.HasUnquantifiedTankArmour && strider.HasUnquantifiedTankArmour);
    var chart = new VehicleCombatState(charon.MaximumHealth, 0);
    var bomber = AircraftCatalog.All.Single(plane => plane.Name.Contains("Welkinrive")).GroundAttack;
    AssertApproximately(900, AirStrikeCalculator.Calculate(bomber, charon, chart, 1, 0, 0).DamageAfterResistancePerImpact);
    var torpedo = AircraftCatalog.All.Single(plane => plane.Name.Contains("Siren")).GroundAttack;
    AssertApproximately(1112.25, AirStrikeCalculator.Calculate(torpedo, charon, chart, 1, 0, 0).DamageAfterResistancePerImpact);
    var striderState = new VehicleCombatState(strider.MaximumHealth, 0);
    var wyvern = AircraftCatalog.All.Single(plane => plane.Name == "Tulka S2 Wyvern");
    var rockets = AirStrikeCalculator.Calculate(wyvern.GroundAttack, charon, chart, 12, 30, 0);
    AssertApproximately(110, rockets.DamageAfterResistancePerImpact);
    AssertApproximately(530, rockets.FinalState.Health);
    AssertEqual<int?>(17, rockets.HitsRequiredToDestroy);
    AssertEqual<int?>(null, rockets.ImpactToDestroy);
    AssertApproximately(220,
        AirStrikeCalculator.Calculate(wyvern.GroundAttack, strider, striderState, 12, 30, 0).DamageAfterResistancePerImpact);
    var defensive = wyvern.AttackOptions.Single(attack => attack.IsDirectFire);
    var mg = AirStrikeCalculator.Calculate(defensive, charon, chart, 75, 30, 0);
    AssertApproximately(1, mg.DamageAfterResistancePerImpact);
    AssertApproximately(1775, mg.FinalState.Health);
    AssertEqual<int?>(1850, mg.HitsRequiredToDestroy);
    var cannon = AircraftCatalog.All.Single(plane => plane.Name.Contains("White Raven")).GroundAttack;
    var ground = FieldWeaponCatalog.All.First(gun => gun.Class == FieldWeaponClass.FieldArtillery);
    AssertApproximately(15.1875, AirStrikeCalculator.Calculate(
        cannon, ground, new VehicleCombatState(ground.MaximumHealth, 0), 50, 30, 4).DamageAfterResistancePerImpact);
    var forty = TankCatalog.SilverhandMkIV.Weapons[0];
    AssertThrows<NotSupportedException>(() =>
        WeaponEffectivenessCalculator.Calculate(charon, chart, forty, AmmunitionCatalog.FortyMillimetre, new ShotContext(30)));
}

void TestAmmunitionCatalog()
{
    AssertEqual(35, AmmunitionCatalog.All.Count);
    AssertApproximately(600, AmmunitionCatalog.FortyMillimetre.MinimumRawDamage);
    AssertApproximately(1.5, AmmunitionCatalog.SixtyEightMillimetre.PenetrationMultiplier);
    AssertApproximately(1750, AmmunitionCatalog.SeventyFiveMillimetre.MinimumRawDamage);
    AssertApproximately(2, AmmunitionCatalog.NinetyFourPointFiveMillimetre.PenetrationMultiplier);
    AssertApproximately(
        1.5,
        AmmunitionCatalog.NinetyFourPointFiveMillimetre.SubsystemDisableChanceMultiplier);
    AssertApproximately(2, AmmunitionCatalog.FourteenPointFiveMillimetre.ArmourDamageMultiplier);
    AssertEqual(
        VehicleSubsystemTargets.Tracks,
        AmmunitionCatalog.FourteenPointFiveMillimetre.DisableableSubsystems);
    AssertTrue(!AmmunitionCatalog.TremolaGrenade.RequiresTankArmourPenetration);
    AssertTrue(!AmmunitionCatalog.TremolaGrenade.DegradesTankArmour);
    AssertApproximately(
        700,
        AmmunitionCatalog.ThreeCHighExplosiveRocket.MinimumRawDamage);
    AssertEqual(
        DamageType.HighExplosive,
        AmmunitionCatalog.ThreeCHighExplosiveRocket.DamageType);
}

void TestFieldWeaponCatalog()
{
    AssertEqual(16, FieldWeaponCatalog.All.Count);
    AssertEqual(8, FieldWeaponCatalog.Colonials.Count);
    AssertEqual(8, FieldWeaponCatalog.Wardens.Count);
    AssertEqual(
        2,
        FieldWeaponCatalog.All.Count(item =>
            ReferenceEquals(
                item.Resistances,
                ResistanceCatalog.LightArmour)));
    AssertTrue(FieldWeaponCatalog.All.All(item =>
        item.CrewSize == 2 &&
        item.DisableThresholdPercent == 0.30 &&
        item.Weapon.CompatibleAmmunition.Count == 1));

    var smelter = FieldWeaponCatalog.All.Single(item =>
        item.Name.Contains("Smelter", StringComparison.Ordinal));
    AssertApproximately(4000, smelter.MaximumHealth);
    AssertApproximately(45, smelter.Weapon.MaximumRangeMetres);
    AssertApproximately(1.35, smelter.Weapon.DamageMultiplier);

    var stockade = FieldWeaponCatalog.All.Single(item => item.Name == "Balfour Stockade 75mm");
    AssertApproximately(42.5, stockade.Weapon.EffectiveRangeMetres);
    AssertApproximately(47.5, stockade.Weapon.MaximumRangeMetres);

    var waspNest = FieldWeaponCatalog.All.Single(item =>
        item.Name.Contains("Wasp Nest", StringComparison.Ordinal));
    AssertTrue(waspNest.RequiresDeployment);
    AssertTrue(waspNest.Weapon.ReloadIsPerRound);
    AssertEqual(12, waspNest.Weapon.MagazineCapacity);
    AssertApproximately(375, waspNest.Weapon.MinimumRangeMetres);
    AssertApproximately(450, waspNest.Weapon.MaximumRangeMetres);
}

void TestFieldWeaponEffectiveness()
{
    var smelter = FieldWeaponCatalog.All.Single(item =>
        item.Name.Contains("Smelter", StringComparison.Ordinal));
    var target = TankCatalog.All.Single(item =>
        item.CommonName == "Silverhand");
    var result = WeaponEffectivenessCalculator.Calculate(
        target,
        VehicleCombatState.Intact(target.Durability),
        smelter.Weapon,
        AmmunitionCatalog.FortyMillimetre,
        new ShotContext(
            DistanceMetres: 30,
            AngleBonusPercent: 40));

    AssertTrue(result.IsInRange);
    AssertApproximately(15, result.SustainedRoundsPerMinute);
    AssertApproximately(12_150, result.RawDamagePerMinute);
    AssertTrue(
        result.ExpectedDamagePerMinute > 0 &&
        result.ExpectedDamagePerMinute < result.RawDamagePerMinute);
    AssertTrue(
        double.IsFinite(result.ExpectedTimeToDestroySeconds) &&
        result.ExpectedTimeToDestroySeconds > 0);

    var constantChanceShots =
        Math.Ceiling(5 / 0.65);
    AssertTrue(result.ExpectedShotsToDestroy < constantChanceShots);

    var outOfRange = WeaponEffectivenessCalculator.Calculate(
        target,
        VehicleCombatState.Intact(target.Durability),
        smelter.Weapon,
        AmmunitionCatalog.FortyMillimetre,
        new ShotContext(DistanceMetres: 50));
    AssertTrue(!outOfRange.IsInRange);
    AssertTrue(double.IsPositiveInfinity(
        outOfRange.ExpectedTimeToDestroySeconds));
}

void TestExpectedReloadTime()
{
    var target = TankCatalog.SilverhandMkIV;
    var ammo = CreateShell("Test AP", 2) with
    {
        ReceivesRangeBonus = false, DegradesTankArmour = false, MinimumRawDamage = 10, MaximumRawDamage = 10
    };
    var weapon = new WeaponProfile("Test gun", [ammo], 40, 40, 2, 6, 1);
    var state = new VehicleCombatState(1, target.Durability.MaximumArmour);
    var shot = new ShotContext(40);
    var fullMagazine = WeaponEffectivenessCalculator.Calculate(target, state, weapon, ammo, shot);
    var oneAtATime = WeaponEffectivenessCalculator.Calculate(target, state, weapon with { ReloadIsPerRound = true }, ammo, shot);
    // At p=1/2, E[shots]=2, but P(shots>2)=1/4 still incurs a reload.
    // E[full reloads]=1/4+1/16+...=1/3; E[round reloads]=1/2.
    AssertApproximately(2, fullMagazine.ExpectedShotsToDestroy);
    AssertApproximately(3, fullMagazine.ExpectedTimeToDestroySeconds);
    AssertApproximately(4, oneAtATime.ExpectedTimeToDestroySeconds);
    var exactTremola = WeaponEffectivenessCalculator.Calculate(target, state,
        weapon with { CompatibleAmmunition = [AmmunitionCatalog.TremolaGrenade] },
        AmmunitionCatalog.TremolaGrenade, shot);
    AssertApproximately(1, exactTremola.ExpectedShotsToDestroy);
    AssertApproximately(4, exactTremola.ExpectedTimeToDestroySeconds);
}

void TestSuperTankDisableThreshold()
{
    AssertApproximately(4625, ((ICombatTargetProfile)TankCatalog.AresO75b).DisabledBelowHealth);
    AssertApproximately(6000, ((ICombatTargetProfile)TankCatalog.CullenPredatorMkIII).DisabledBelowHealth);
}

void TestSmallArmsMinimumDamage()
{
    var damage = DamageCalculator.AfterResistance(
        AmmunitionCatalog.TwelvePointSevenMillimetre.AverageRawDamage,
        AmmunitionCatalog.TwelvePointSevenMillimetre,
        ResistanceCatalog.HeavyArmour);

    AssertApproximately(1, damage);
}

void TestSmallArmsResistanceClasses()
{
    var ammunition = AmmunitionCatalog.TwelvePointSevenMillimetre;
    var rawDamage = ammunition.AverageRawDamage;
    var unarmouredDamage = DamageCalculator.AfterResistance(
        rawDamage,
        ammunition,
        ResistanceCatalog.Unarmoured);
    var lightArmourDamage = DamageCalculator.AfterResistance(
        rawDamage,
        ammunition,
        ResistanceCatalog.LightArmour);
    var heavyArmourDamage = DamageCalculator.AfterResistance(
        rawDamage,
        ammunition,
        ResistanceCatalog.HeavyArmour);

    AssertApproximately(rawDamage * 0.60, unarmouredDamage);
    AssertApproximately(rawDamage * 0.15, lightArmourDamage);
    AssertApproximately(1, heavyArmourDamage);
    AssertTrue(unarmouredDamage > lightArmourDamage);
    AssertTrue(lightArmourDamage > heavyArmourDamage);
}

void TestSmallArmsDoNotWearTankArmour()
{
    var target = TankCatalog.GallagherThornfallMkVI with
    {
        Resistances = ResistanceCatalog.LightArmour
    };
    var state = VehicleCombatState.Intact(target.Durability);
    var ammunition = AmmunitionCatalog.TwelvePointSevenMillimetre;
    var rawDamage = ammunition.AverageRawDamage;
    var result = ArmourWearCalculator.ApplyResolvedHit(
        target,
        state,
        ammunition,
        rawDamage,
        penetrated: false);

    AssertApproximately(rawDamage * 0.15, result.HealthDamageApplied);
    AssertApproximately(0, result.ArmourDamageApplied);
    AssertApproximately(state.Armour, result.StateAfter.Armour);
}

void TestWeaponDamageMultiplier()
{
    var outlaw = TankCatalog.GallagherOutlawMkII.Weapons
        .Single(weapon => weapon.Name == "40mm Long Barrel Cannon");
    var widow = TankCatalog.NobleWidowMkXIV.Weapons.Single();
    var lordscar = TankCatalog.SilverhandLordscarMkX.Weapons.Single();

    AssertApproximately(1.2, outlaw.DamageMultiplier);
    AssertApproximately(1.325, widow.DamageMultiplier);
    AssertApproximately(1.2, TankCatalog.Spatha85Ka.Weapons.Single().DamageMultiplier);
    AssertApproximately(0.686, lordscar.DamageMultiplier);

    var outlawTank = TankCatalog.GallagherOutlawMkII;
    var bardiche = TankCatalog.Bardiche86Ka;
    var result = TankDuelSimulator.Run(new DuelScenario(
        First: DuelParticipantSetup.Standard(
            "Outlaw",
            outlawTank,
            outlaw.Name,
            AmmunitionCatalog.FortyMillimetre,
            0),
        Second: DuelParticipantSetup.Standard(
            "Bardiche",
            bardiche,
            "68mm Short-Barrel Cannon",
            AmmunitionCatalog.SixtyEightMillimetre,
            0),
        InitialDistanceMetres: 40,
        RandomSeed: 123,
        MaximumDurationSeconds: 1,
        GrantLongerRangeOpeningShot: true));

    AssertApproximately(720, result.Shots.First().RawDamage);
}

void TestSameFactionDuelRejected()
{
    var brigand = TankCatalog.GallagherBrigandMkI;
    var thornfall = TankCatalog.GallagherThornfallMkVI;
    var scenario = new DuelScenario(
        First: DuelParticipantSetup.Standard(
            "Brigand",
            brigand,
            "30mm Cannon",
            AmmunitionCatalog.ThirtyMillimetre,
            0),
        Second: DuelParticipantSetup.Standard(
            "Thornfall",
            thornfall,
            "Bonesaw Mortar Launchers",
            AmmunitionCatalog.ArcRpg,
            0),
        InitialDistanceMetres: 30,
        RandomSeed: 1);

    AssertThrows<ArgumentException>(scenario.Validate);
}

void TestThornfallReport()
{
    var variants = new[]
    {
        new ArmourComparisonVariant("100/100", 100, 100),
        new ArmourComparisonVariant("100/60", 100, 60),
        new ArmourComparisonVariant("60/60", 60, 60)
    };
    var rows = WardenComparisonReportRunner.Run(
        TankCombatLoadout.Primary(TankCatalog.GallagherThornfallMkVI),
        TankCatalog.Colonials.Select(TankCombatLoadout.Primary).ToArray(),
        variants,
        iterations: 10,
        baseRandomSeed: 1000);

    AssertEqual(51, rows.Count);
    AssertEqual(17, rows.Select(row => row.Colonial.Tank).Distinct().Count());

    foreach (var colonialGroup in rows.GroupBy(row => row.Colonial.Tank))
    {
        AssertEqual(3, colonialGroup.Count());
        AssertEqual(3, colonialGroup.Select(row => row.Variant).Distinct().Count());
    }

    foreach (var row in rows)
    {
        var accountedFor =
            row.Result.FirstWins +
            row.Result.SecondWins +
            row.Result.MutualDestructions +
            row.Result.Timeouts;
        AssertEqual(10, accountedFor);
        AssertEqual(Faction.Warden, row.Warden.Tank.Faction);
        AssertEqual(Faction.Colonial, row.Colonial.Tank.Faction);
    }
}

void TestFullWardenReportCoverage()
{
    var variants = new[]
    {
        new ArmourComparisonVariant("100/100", 100, 100),
        new ArmourComparisonVariant("100/60", 100, 60),
        new ArmourComparisonVariant("60/60", 60, 60)
    };
    var colonials = TankCatalog.Colonials
        .Select(TankCombatLoadout.Primary)
        .ToArray();
    var rows = TankCatalog.Wardens
        .SelectMany((tank, index) => WardenComparisonReportRunner.Run(
            TankCombatLoadout.Primary(tank),
            colonials,
            variants,
            iterations: 1,
            baseRandomSeed: 2000 + index * 100))
        .ToArray();

    AssertEqual(1020, rows.Length);
    AssertEqual(20, rows.Select(row => row.Warden.Tank).Distinct().Count());
    AssertEqual(340, rows
        .Select(row => (row.Warden.Tank, row.Colonial.Tank))
        .Distinct()
        .Count());
    AssertEqual(3, rows.Select(row => row.Variant).Distinct().Count());
    AssertTrue(rows.All(row => row.Result.Stage.Iterations == 1));
}

void TestSilverhandMultipleWeapons()
{
    var silverhand = TankCatalog.SilverhandMkIV;
    var falchion = TankCatalog.Falchion85Kb;
    var result = TankDuelSimulator.Run(new DuelScenario(
        First: DuelParticipantSetup.StandardAllWeapons(
            "Silverhand",
            silverhand,
            approachSpeedMetresPerSecond: 0),
        Second: DuelParticipantSetup.StandardAllWeapons(
            "Falchion",
            falchion,
            approachSpeedMetresPerSecond: 0),
        InitialDistanceMetres: 30,
        RandomSeed: 1234,
        TickSeconds: 1,
        MaximumDurationSeconds: 1,
        CaptureTimeline: true));
    var silverhandShots = result.Shots
        .Where(shot => shot.ShooterId == "Silverhand")
        .ToArray();

    AssertEqual(2, result.First.Weapons.Count);
    AssertEqual(2, silverhandShots.Length);
    AssertTrue(silverhandShots.Any(shot => shot.WeaponName == "40mm Cannon"));
    AssertTrue(silverhandShots.Any(shot => shot.WeaponName == "68mm Cannon"));
    AssertEqual(0, result.First.Weapons[0].RoundsInMagazine);
    AssertEqual(1, result.First.Weapons[1].RoundsInMagazine);
}

void TestSilverhandFullMagazineReload()
{
    var cannon = TankCatalog.SilverhandMkIV.Weapons[1];
    var timeline = MagazineWeaponController.Advance(
        cannon, WeaponRuntimeState.FullyLoaded(cannon), tickSeconds: 10, shouldFire: true);

    AssertSequence([0, 1.5, 8, 9.5], timeline.Shots.Select(shot => shot.OffsetSeconds).ToArray());
    var reloadStart = timeline.Events.Single(item => item.Type == WeaponTimelineEventType.ReloadStarted);
    AssertApproximately(3, reloadStart.OffsetSeconds);
    var reload = timeline.Events.Single(item => item.Type == WeaponTimelineEventType.MagazineLoaded);
    AssertApproximately(8, reload.OffsetSeconds);
    AssertEqual(2, reload.RoundsInMagazine);
    AssertEqual(33, reload.RoundsInReserve);
    AssertApproximately(15, WeaponEffectivenessCalculator.SustainedRoundsPerMinute(cannon));
    AssertApproximately(8, WeaponEffectivenessCalculator.TimeToFireExpectedShots(cannon, 3));
}

void TestLoaderCannonCadence()
{
    var loadedByCrew = new (TankProfile Tank, double SecondsBetweenShots)[]
    {
        (TankCatalog.SilverhandLordscarMkX, 6),
        (TankCatalog.Talos85Vg, 6),
        (TankCatalog.Lance25Hasta, 6),
        (TankCatalog.Lance36, 6),
        (TankCatalog.FloodMkI, 6),
        (TankCatalog.FloodJuggernautMkVII, 6),
        (TankCatalog.CullenPredatorMkIII, 6),
        (TankCatalog.Lance46Sarissa, 3),
        (TankCatalog.FloodMkIXStain, 3)
    };

    foreach (var (tank, interval) in loadedByCrew)
    {
        var weapon = tank.Weapons[0];
        var timeline = MagazineWeaponController.Advance(
            weapon, WeaponRuntimeState.FullyLoaded(weapon),
            tickSeconds: interval * 2 + 0.1, shouldFire: true);

        AssertSequence([0, interval, interval * 2], timeline.Shots.Select(shot => shot.OffsetSeconds).ToArray());
        AssertApproximately(60 / interval, WeaponEffectivenessCalculator.SustainedRoundsPerMinute(weapon));
        AssertApproximately(interval * 2, WeaponEffectivenessCalculator.TimeToFireExpectedShots(weapon, 3));
    }

    var ares = TankCatalog.AresO75b.Weapons.Single();
    var aresTimeline = MagazineWeaponController.Advance(
        ares, WeaponRuntimeState.FullyLoaded(ares), tickSeconds: 6.7, shouldFire: true);
    AssertSequence([0, 0.2, 6.4, 6.6], aresTimeline.Shots.Select(shot => shot.OffsetSeconds).ToArray());
    AssertApproximately(18.75, WeaponEffectivenessCalculator.SustainedRoundsPerMinute(ares));
    AssertApproximately(0.2, WeaponEffectivenessCalculator.TimeToFireExpectedShots(ares, 2));
    AssertApproximately(6.4, WeaponEffectivenessCalculator.TimeToFireExpectedShots(ares, 3));
}

static DuelScenario CreateBrigandVsThornfallScenario(
    int seed,
    bool captureTimeline,
    bool grantOpeningShot)
{
    var brigand = TankCatalog.GallagherBrigandMkI;
    var bardiche = TankCatalog.Bardiche86Ka;

    return new DuelScenario(
        First: DuelParticipantSetup.Standard(
            id: "Brigand",
            tank: brigand,
            weaponName: "30mm Cannon",
            ammunition: AmmunitionCatalog.ThirtyMillimetre,
            approachSpeedMetresPerSecond: 0),
        Second: DuelParticipantSetup.Standard(
            id: "Bardiche",
            tank: bardiche,
            weaponName: "68mm Short-Barrel Cannon",
            ammunition: AmmunitionCatalog.SixtyEightMillimetre,
            approachSpeedMetresPerSecond: 0),
        InitialDistanceMetres: 30,
        RandomSeed: seed,
        TickSeconds: 1,
        MaximumDurationSeconds: 120,
        GrantLongerRangeOpeningShot: grantOpeningShot,
        CaptureTimeline: captureTimeline);
}

static SimpleSimulationStage CreateBatchStage(int iterations, int seed) =>
    new()
    {
        Name = "Test batch",
        FirstTank = TankCatalog.GallagherBrigandMkI,
        FirstWeaponName = "30mm Cannon",
        FirstAmmunition = AmmunitionCatalog.ThirtyMillimetre,
        SecondTank = TankCatalog.Bardiche86Ka,
        SecondWeaponName = "68mm Short-Barrel Cannon",
        SecondAmmunition = AmmunitionCatalog.SixtyEightMillimetre,
        CombatDistanceMetres = 30,
        FirstInitialArmourPercent = 100,
        SecondInitialArmourPercent = 80,
        AngleBonusRangePercent = new DoubleRange(0, 5),
        GrantLongerRangeOpeningShot = true,
        Iterations = iterations,
        RandomSeed = seed,
        MaximumDuelDurationSeconds = 120
    };

static SimpleSimulationStage CreateNemesisFilterStage(bool filterNemesis) =>
    new()
    {
        Name = "Nemesis ammunition filter",
        FirstTank = TankCatalog.Nemesis90Tv,
        FirstWeaponName = "68mm Cannon",
        FirstAmmunition = AmmunitionCatalog.SixtyEightMillimetre,
        SecondTank = TankCatalog.SilverhandMkIV,
        SecondWeaponName = "40mm Cannon",
        SecondAmmunition = AmmunitionCatalog.FortyMillimetre,
        UseAllTankWeapons = true,
        FirstArmouredCombatAmmunitionOnly = filterNemesis,
        CombatDistanceMetres = 30,
        AngleBonusRangePercent = new DoubleRange(0, 0),
        GrantLongerRangeOpeningShot = false,
        Iterations = 1,
        RandomSeed = 123,
        TickSeconds = 1,
        MaximumDuelDurationSeconds = 1
    };

static AmmoProfile CreateShell(string name, double penetrationMultiplier) =>
    new(
        Name: name,
        DamageType: DamageType.Explosive,
        MinimumRawDamage: 0,
        MaximumRawDamage: 0,
        PenetrationMultiplier: penetrationMultiplier);

static void AssertApproximately(double expected, double actual, double tolerance = 0.000001)
{
    if (Math.Abs(expected - actual) > tolerance)
    {
        throw new InvalidOperationException($"Expected {expected}, got {actual}.");
    }
}

static void AssertEqual<T>(T expected, T actual)
{
    if (!EqualityComparer<T>.Default.Equals(expected, actual))
    {
        throw new InvalidOperationException($"Expected {expected}, got {actual}.");
    }
}

static void AssertTrue(bool condition, string message = "Expected condition to be true.")
{
    if (!condition)
    {
        throw new InvalidOperationException(message);
    }
}

static void AssertSequence(
    IReadOnlyList<double> expected,
    IReadOnlyList<double> actual,
    double tolerance = 0.000001)
{
    AssertEqual(expected.Count, actual.Count);

    for (var index = 0; index < expected.Count; index++)
    {
        AssertApproximately(expected[index], actual[index], tolerance);
    }
}

static void AssertExactSequence<T>(
    IReadOnlyList<T> expected,
    IReadOnlyList<T> actual)
{
    AssertEqual(expected.Count, actual.Count);

    for (var index = 0; index < expected.Count; index++)
    {
        AssertEqual(expected[index], actual[index]);
    }
}

static void AssertThrows<TException>(Action action)
    where TException : Exception
{
    try
    {
        action();
    }
    catch (TException)
    {
        return;
    }

    throw new InvalidOperationException(
        $"Expected exception {typeof(TException).Name}.");
}
