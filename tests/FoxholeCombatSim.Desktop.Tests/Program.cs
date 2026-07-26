using FoxholeCombatSim.Data;
using FoxholeCombatSim.Desktop.Localization;
using FoxholeCombatSim.Desktop.Settings;
using FoxholeCombatSim.Desktop.ViewModels;

var temporaryDirectory = Path.Combine(
    Path.GetTempPath(),
    "FoxholeCombatSim.Desktop.Tests",
    Guid.NewGuid().ToString("N"));
var settingsPath = Path.Combine(temporaryDirectory, "desktop-settings.json");

try
{
    var store = new DesktopSettingsStore(settingsPath);
    var defaults = store.Load();
    Assert(defaults.ArmourScenarios.Count == 4, "Default scenario count");
    Assert(
        defaults.ArmourScenarios[2] == new ArmourScenarioSettings(60, 100),
        "Default fourth-direction armour comparison");

    var expected = new DesktopSettings(
        DesktopSettings.CurrentSchemaVersion,
        Iterations: 25_000,
        DistanceMetres: 24,
        AngleMaximumPercent: 10,
        GrantOpeningShot: false,
        ArmourScenarios:
        [
            new ArmourScenarioSettings(95, 85),
            new ArmourScenarioSettings(80, 70),
            new ArmourScenarioSettings(65, 55),
            new ArmourScenarioSettings(40, 30)
        ],
        LanguageCode: "en",
        VehicleFilterCode: VehicleFilterCodes.AllVehicles,
        ResearchModeCode: ResearchModeCodes.MassComparison,
        MassFactionCode: FactionCodes.Colonial,
        MassVehicleFilterCode: VehicleFilterCodes.BattleAndSuperTanks,
        MassSelectedTankName: "85K-b “Falchion”");
    store.Save(expected);

    var loaded = store.Load();
    Assert(loaded.SchemaVersion == expected.SchemaVersion, "Settings schema");
    Assert(loaded.Iterations == expected.Iterations, "Settings iterations");
    Assert(loaded.DistanceMetres == expected.DistanceMetres, "Settings distance");
    Assert(
        loaded.AngleMaximumPercent == expected.AngleMaximumPercent,
        "Settings angle");
    Assert(
        loaded.GrantOpeningShot == expected.GrantOpeningShot,
        "Settings opening shot");
    Assert(loaded.LanguageCode == "en", "Settings language");
    Assert(
        loaded.VehicleFilterCode == VehicleFilterCodes.AllVehicles,
        "Settings vehicle filter");
    Assert(
        loaded.ResearchModeCode == ResearchModeCodes.MassComparison,
        "Settings research mode");
    Assert(
        loaded.MassFactionCode == FactionCodes.Colonial,
        "Settings mass faction");
    Assert(
        loaded.MassVehicleFilterCode ==
        VehicleFilterCodes.BattleAndSuperTanks,
        "Settings mass opponent filter");
    Assert(
        loaded.MassSelectedTankName == "85K-b “Falchion”",
        "Settings mass selected tank");
    Assert(
        loaded.ArmourScenarios.SequenceEqual(expected.ArmourScenarios),
        "Settings scenarios");
    Assert(File.Exists(settingsPath), "Settings file exists");

    var simulationStore = new DesktopSettingsStore(
        Path.Combine(temporaryDirectory, "simulation-settings.json"));
    var viewModel = new MainWindowViewModel(simulationStore)
    {
        SelectedIterations = 1_000
    };
    viewModel.SelectedLanguage = viewModel.Languages.Single(
        language => language.Code == "en");
    Assert(
        LocalizationService.Get("RunSimulation") == "RUN SIMULATION",
        "English localization");
    viewModel.SelectedLanguage = viewModel.Languages.Single(
        language => language.Code == "zh-Hans");
    Assert(
        LocalizationService.Get("RunSimulation") == "开始模拟",
        "Chinese localization");
    Assert(
        simulationStore.Load().LanguageCode == "zh-Hans",
        "Language selection persisted");
    Assert(
        LocalizationService.Get("WikiTabPenetration") == "穿透",
        "Wiki interface localization");
    Assert(
        LocalizationService.Get("WikiTabAuthors") == "作者" &&
        LocalizationService.Get("WikiAuthorCommunicationValue") == "良好" &&
        LocalizationService.Get("WikiAuthorCommendsValue") == "∞",
        "Wiki authors localization");
    var wikiReference = new WikiReferenceViewModel();
    Assert(
        wikiReference.Ammunition.Count == 27,
        "Wiki ammunition catalog");
    Assert(
        wikiReference.Resistances.Count == 12,
        "Wiki resistance catalog");
    Assert(
        wikiReference.Resistances
            .Select(item => item.DamageTypeIcon)
            .Distinct(StringComparer.Ordinal)
            .Count() == 12,
        "Wiki damage types expose distinct icon resources");
    Assert(
        wikiReference.Tanks.Count == 37,
        "Wiki tank catalog");
    Assert(
        wikiReference.Ammunition.All(item =>
            item.WikiUri.Scheme == Uri.UriSchemeHttps &&
            item.WikiUri.Host == "foxhole.wiki.gg") &&
        wikiReference.Resistances.All(item =>
            item.WikiUri.Scheme == Uri.UriSchemeHttps &&
            item.WikiUri.Host == "foxhole.wiki.gg") &&
        wikiReference.Tanks.All(item =>
            item.WikiUri.Scheme == Uri.UriSchemeHttps &&
            item.WikiUri.Host == "foxhole.wiki.gg"),
        "Wiki rows expose official HTTPS links");
    Assert(
        Uri.UnescapeDataString(
            wikiReference.Ammunition.Single(item =>
                item.Name == "ARC/RPG").WikiUri.AbsoluteUri)
            .EndsWith("/ARC⧸RPG", StringComparison.Ordinal),
        "Wiki uses the canonical ARC/RPG page title");
    var silverhandWikiRow = wikiReference.Tanks.Single(item =>
        item.Name == "Silverhand - Mk. IV");
    Assert(
        silverhandWikiRow.MinimumWeaponRangeSortValue == 35 &&
        silverhandWikiRow.MaximumWeaponRangeSortValue == 40 &&
        silverhandWikiRow.WeaponRange.Contains("35", StringComparison.Ordinal) &&
        silverhandWikiRow.WeaponRange.Contains("40", StringComparison.Ordinal),
        "Wiki tank range exposes minimum and maximum weapon sort values");
    Assert(
        wikiReference.Tanks
            .OrderBy(item => item.ArmourSortValue)
            .First()
            .ArmourSortValue == 6500 &&
        wikiReference.Tanks
            .OrderByDescending(item => item.ArmourSortValue)
            .First()
            .ArmourSortValue == 17650,
        "Wiki tank armour uses numeric sort values");
    Assert(
        wikiReference.Sources.Count == 9,
        "Wiki source catalog");
    Assert(
        wikiReference.Ammunition.Single(item =>
            item.Name == "Tremola Grenade GPb-1").MassOpponentAllowed == "否",
        "Wiki exposes Tremola mass-opponent restriction");
    var lab = wikiReference.Lab;
    var front = AttackDirectionGeometry.Calculate(0);
    var side = AttackDirectionGeometry.Calculate(90);
    var obliqueSide = AttackDirectionGeometry.Calculate(60);
    var rear = AttackDirectionGeometry.Calculate(180);
    Assert(
        front.Zone == AttackZone.Front &&
        front.AngleBonusPercent == 0,
        "Lab front geometry");
    Assert(
        side.Zone == AttackZone.RightSide &&
        side.ImpactAngleDegrees == 90 &&
        side.AngleBonusPercent == 40,
        "Lab perpendicular side geometry");
    Assert(
        Math.Abs(obliqueSide.AngleBonusPercent - 35) < 0.001,
        "Lab interpolated side geometry");
    Assert(
        rear.Zone == AttackZone.Rear &&
        rear.AngleBonusPercent == 40,
        "Lab rear geometry");
    lab.TargetArmourPercent = 60;
    Assert(
        Math.Abs(
            lab.TargetArmourHitPoints -
            lab.TargetArmourMaximum * 0.6) < 0.001,
        "Lab armour percent to points synchronization");
    lab.TargetArmourHitPoints = lab.TargetArmourMaximum * 0.5;
    Assert(
        Math.Abs(lab.TargetArmourPercent - 50) < 0.001,
        "Lab armour points to percent synchronization");
    lab.SelectedSourceMode = lab.SourceModes.Single(
        mode => mode.Code == "ammunition");
    lab.SelectedAmmunition = AmmunitionCatalog.SixtyEightMillimetre;
    Assert(
        lab.CurrentDamageTypeIcon.EndsWith(
            ".png",
            StringComparison.OrdinalIgnoreCase),
        "Lab exposes the current ammunition damage icon");
    lab.AttackBearingDegrees = 0;
    lab.DistanceMetres = 20;
    var frontPenetrationChance = lab.FinalPenetrationChancePercent;
    lab.AttackBearingDegrees = 90;
    Assert(
        lab.FinalPenetrationChancePercent > frontPenetrationChance,
        "Lab direction updates penetration chance");
    lab.SelectedSourceMode = lab.SourceModes.Single(
        mode => mode.Code == "tank");
    lab.DistanceMetres = 250;
    Assert(
        !lab.IsShotInWeaponRange &&
        lab.FinalPenetrationChancePercent == 0,
        "Lab blocks mounted weapon outside its firing range");
    lab.DistanceMetres = 30;
    Assert(
        lab.AttackerWeaponRows.Count ==
        lab.SelectedAttackerTank.Weapons.Count &&
        lab.IsShotInWeaponRange,
        "Lab exposes attacker weapons and live range state");
    lab.SelectedSourceMode = lab.SourceModes.Single(
        mode => mode.Code == "fieldWeapon");
    lab.SelectedFieldWeapon = lab.FieldWeapons.Single(
        item => item.Name.Contains("Smelter", StringComparison.Ordinal));
    lab.DistanceMetres = 30;
    Assert(
        lab.FieldWeapons.Count == 16 &&
        lab.IsFieldWeaponMode &&
        lab.IsShotInWeaponRange,
        "Lab exposes all field weapons as an attack source");
    Assert(
        lab.SustainedRateDisplay != "—" &&
        lab.ExpectedDamagePerMinuteDisplay != "—" &&
        lab.ExpectedTimeToDestroyDisplay is not "—" and not "∞",
        "Lab calculates field weapon DPM and expected destruction time");
    Assert(viewModel.VehicleFilters.Count == 3, "Vehicle filter count");
    viewModel.SelectedVehicleFilter = viewModel.VehicleFilters.Single(
        filter => filter.Code == VehicleFilterCodes.BattleAndSuperTanks);
    Assert(
        viewModel.WardenTanks.Count == 4 &&
        viewModel.ColonialTanks.Count == 4,
        "Battle and Super Tank filter");
    var restartedWithHeavyFilter = new MainWindowViewModel(simulationStore);
    Assert(
        restartedWithHeavyFilter.SelectedVehicleFilter.Code ==
        VehicleFilterCodes.BattleAndSuperTanks,
        "Heavy filter restored after restart");
    Assert(
        restartedWithHeavyFilter.SelectedWarden is not null &&
        restartedWithHeavyFilter.SelectedColonial is not null,
        "Fallback tanks selected for restored filter");
    viewModel.SelectedVehicleFilter = viewModel.VehicleFilters.Single(
        filter => filter.Code == VehicleFilterCodes.AllVehicles);
    Assert(
        viewModel.WardenTanks.Count == 20 &&
        viewModel.ColonialTanks.Count == 17,
        "All tanks filter");
    Assert(
        simulationStore.Load().VehicleFilterCode ==
        VehicleFilterCodes.AllVehicles,
        "Vehicle filter selection persisted");

    await viewModel.RunAsync();
    Assert(viewModel.Results.Count == 4, "UI simulation scenario count");
    Assert(
        viewModel.Results.Any(result =>
            result.WardenArmourPercent == 60 &&
            result.ColonialArmourPercent == 100),
        "UI simulation contains Warden 60 / Colonial 100");
    Assert(
        viewModel.Results.All(result => result.Scenario.Contains('装')),
        "Simulation result scenarios use Chinese");

    viewModel.SelectedResearchMode = viewModel.ResearchModes.Single(
        mode => mode.Code == ResearchModeCodes.MassComparison);
    viewModel.SelectedMassFaction = viewModel.MassFactions.Single(
        faction => faction.Code == FactionCodes.Warden);
    viewModel.SelectedMassVehicleFilter = viewModel.VehicleFilters.Single(
        filter => filter.Code == VehicleFilterCodes.BattleAndSuperTanks);
    viewModel.SelectedMassTank = viewModel.MassSubjectTanks.Single(
        tank => tank.CommonName == "Silverhand");
    await viewModel.RunMassAsync();
    Assert(viewModel.MassResults.Count == 4, "Mass opponent count");
    Assert(
        viewModel.MassResults.All(result => result.Scenarios.Count == 4),
        "Mass armour scenario count");
    Assert(
        viewModel.MassResults
            .SelectMany(result => result.Scenarios)
            .Count() == 16,
        "Mass result row count");
    Assert(viewModel.Results.Count == 4, "Duel results preserved");
    Assert(viewModel.HasMassResults, "Mass result state");
    Assert(viewModel.CanExportMass, "Mass export state");
    var massCsvPath = Path.Combine(
        temporaryDirectory,
        "mass-comparison.csv");
    viewModel.ExportMass(massCsvPath);
    Assert(File.Exists(massCsvPath), "Mass CSV exists");
    Assert(
        File.ReadAllLines(massCsvPath).Length == 17,
        "Mass CSV contains header and 16 result rows");

    var restartedMassMode = new MainWindowViewModel(simulationStore);
    Assert(
        restartedMassMode.IsMassComparisonMode,
        "Mass mode restored after restart");
    Assert(
        restartedMassMode.SelectedMassFaction.Code == FactionCodes.Warden,
        "Mass faction restored after restart");
    Assert(
        restartedMassMode.SelectedMassVehicleFilter.Code ==
        VehicleFilterCodes.BattleAndSuperTanks,
        "Mass opponent filter restored after restart");
    Assert(
        restartedMassMode.SelectedMassTank?.CommonName == "Silverhand",
        "Mass subject tank restored after restart");

    Console.WriteLine("PASS  Four default armour scenarios");
    Console.WriteLine("PASS  Desktop settings JSON round trip");
    Console.WriteLine("PASS  English and Chinese runtime localization");
    Console.WriteLine("PASS  Language selection persistence");
    Console.WriteLine("PASS  Localized Wiki reference uses live catalogs");
    Console.WriteLine("PASS  Localized Wiki authors profile");
    Console.WriteLine("PASS  Wiki damage icons and numeric tank sorting");
    Console.WriteLine("PASS  Wiki links, weapon ranges, and lab ammunition icon");
    Console.WriteLine("PASS  Interactive penetration laboratory");
    Console.WriteLine("PASS  Field weapon DPM and destruction-time laboratory");
    Console.WriteLine("PASS  Vehicle roster filter persistence");
    Console.WriteLine("PASS  Three vehicle roster filters");
    Console.WriteLine("PASS  UI simulation runs all four scenarios");
    Console.WriteLine("PASS  Mass comparison runs and persists independently");
    Console.WriteLine();
    Console.WriteLine("14/14 checks passed.");
    return 0;
}
finally
{
    if (Directory.Exists(temporaryDirectory))
    {
        Directory.Delete(temporaryDirectory, recursive: true);
    }
}

static void Assert(bool condition, string message)
{
    if (!condition)
    {
        throw new InvalidOperationException(message);
    }
}
