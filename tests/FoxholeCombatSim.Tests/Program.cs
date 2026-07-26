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
    ("Heavy Armour contains every damage type", TestHeavyArmourCompleteness),
    ("Heavy Armour multipliers match wiki", TestHeavyArmourValues),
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
    ("Weapons respect their minimum firing range", TestMinimumFiringRange),
    ("Batch simulation aggregates every duel", TestBatchAggregation),
    ("Batch simulation is reproducible by seed", TestBatchReproducibility),
    ("Tank catalog contains every current wiki Tanks vehicle", TestTankCatalogCompleteness),
    ("Catalog tags separate main, battle, and super tanks", TestMainBattleTankCatalogTag),
    ("Catalog ammunition contains current anti-tank calibres", TestAmmunitionCatalog),
    ("Field weapon catalog contains all current push guns", TestFieldWeaponCatalog),
    ("Field weapon DPM and time model includes reload and armour wear", TestFieldWeaponEffectiveness),
    ("One-percent small-arms resistance resolves to one damage", TestSmallArmsMinimumDamage),
    ("Weapon velocity modifiers change damage", TestWeaponDamageMultiplier),
    ("Same-faction duel is rejected", TestSameFactionDuelRejected),
    ("Thornfall report covers every Colonial and armour variant", TestThornfallReport),
    ("Full report covers every cross-faction pair", TestFullWardenReportCoverage),
    ("Silverhand fires 40mm and 68mm independently", TestSilverhandMultipleWeapons),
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

    AssertApproximately(47.5, result.FinalChancePercent);
}

void TestWikiDirectSideExample()
{
    var ammo = CreateShell("30mm", penetrationMultiplier: 1);
    var state = new VehicleCombatState(
        Health: silverhand.MaximumHealth,
        Armour: silverhand.MaximumArmour * 0.55);
    var shot = new ShotContext(DistanceMetres: 30, AngleBonusPercent: 40);
    var result = PenetrationCalculator.Calculate(silverhand, state, ammo, shot);

    AssertApproximately(85, result.FinalChancePercent);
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
    AssertApproximately(97, result.FinalChancePercent);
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

void TestHeavyArmourCompleteness()
{
    var expectedTypes = Enum.GetValues<DamageType>();
    var actualTypes = ResistanceCatalog.HeavyArmour.DamageTakenMultipliers.Keys;

    AssertEqual(expectedTypes.Length, actualTypes.Count());
    foreach (var damageType in expectedTypes)
    {
        AssertTrue(actualTypes.Contains(damageType), $"Missing resistance for {damageType}.");
    }
}

void TestHeavyArmourValues()
{
    var profile = ResistanceCatalog.HeavyArmour;

    AssertApproximately(1.00, profile.GetDamageTakenMultiplier(DamageType.ArmourPiercing));
    AssertApproximately(0.15, profile.GetDamageTakenMultiplier(DamageType.AntiTankKinetic));
    AssertApproximately(0.85, profile.GetDamageTakenMultiplier(DamageType.Explosive));
    AssertApproximately(0.30, profile.GetDamageTakenMultiplier(DamageType.HighExplosive));
    AssertApproximately(0.01, profile.GetDamageTakenMultiplier(DamageType.LightKinetic));
    AssertApproximately(0.00, profile.GetDamageTakenMultiplier(DamageType.Incendiary));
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
    AssertEqual("1.65", tank.GameVersion);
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
        grantOpeningShot: true);

    var result = TankDuelSimulator.Run(scenario);
    var openingTick = result.Ticks.First();
    var openingShot = openingTick.Shots.Single();

    AssertApproximately(0, openingTick.TimeSeconds);
    AssertEqual("Brigand", openingShot.ShooterId);
    AssertApproximately(40, openingShot.DistanceMetres);
    AssertEqual(2, openingTick.First.Weapon.RoundsInMagazine);
    AssertEqual(3, openingTick.Second.Weapon.RoundsInMagazine);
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

void TestTankCatalogCompleteness()
{
    AssertEqual(37, TankCatalog.All.Count);
    AssertEqual(17, TankCatalog.Colonials.Count);
    AssertEqual(20, TankCatalog.Wardens.Count);
    AssertTrue(TankCatalog.All.All(tank => tank.GameVersion == "1.65"));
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
        ["85K-a “Spatha”"] = (3650, 10500, 33, 70),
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

void TestAmmunitionCatalog()
{
    AssertEqual(27, AmmunitionCatalog.All.Count);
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

void TestSmallArmsMinimumDamage()
{
    var damage = DamageCalculator.AfterResistance(
        AmmunitionCatalog.TwelvePointSevenMillimetre.AverageRawDamage,
        AmmunitionCatalog.TwelvePointSevenMillimetre,
        ResistanceCatalog.HeavyArmour);

    AssertApproximately(1, damage);
}

void TestWeaponDamageMultiplier()
{
    var outlaw = TankCatalog.GallagherOutlawMkII.Weapons
        .Single(weapon => weapon.Name == "40mm Long Barrel Cannon");
    var widow = TankCatalog.NobleWidowMkXIV.Weapons.Single();
    var lordscar = TankCatalog.SilverhandLordscarMkX.Weapons.Single();

    AssertApproximately(1.2, outlaw.DamageMultiplier);
    AssertApproximately(1.75, widow.DamageMultiplier);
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
    AssertTrue(result.First.Weapons.All(state => state.RoundsInMagazine == 0));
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
