using System.Collections;
using System.Resources;
using FoxholeCombatSim.Data;
using FoxholeCombatSim.Desktop.Localization;
using FoxholeCombatSim.Desktop.Settings;
using FoxholeCombatSim.Desktop.ViewModels;
using FoxholeCombatSim.Domain;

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
    Assert(
        LocalizationService.Get("WikiLabShotsLegend").Contains("armour wear after each penetration", StringComparison.Ordinal),
        "English lab explains wear in the shot estimate");
    viewModel.SelectedLanguage = viewModel.Languages.Single(
        language => language.Code == "ru");
    Assert(
        LocalizationService.Get("WikiLabShotsLegend").Contains("износа брони после каждого пробития", StringComparison.Ordinal),
        "Russian lab explains wear in the shot estimate");
    viewModel.SelectedLanguage = viewModel.Languages.Single(
        language => language.Code == "zh-Hans");
    Assert(
        LocalizationService.Get("RunSimulation") == "开始模拟",
        "Chinese localization");
    Assert(
        LocalizationService.Get("WikiLabShotsLegend").Contains("每次穿透后的装甲磨损", StringComparison.Ordinal),
        "Chinese lab explains wear in the shot estimate");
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
        wikiReference.Ammunition.Count == 35,
        "Wiki ammunition catalog");
    Assert(
        wikiReference.Resistances.Count == 13,
        "Wiki resistance catalog");
    Assert(
        wikiReference.Resistances
            .Select(item => item.DamageTypeIcon)
            .Distinct(StringComparer.Ordinal)
            .Count() == 12,
        "Wiki damage types use twelve icon resources; both HE types share an icon");
    var desktopAssembly = typeof(WikiReferenceViewModel).Assembly;
    var generatedResourcesName = desktopAssembly
        .GetManifestResourceNames()
        .Single(name => name.EndsWith(
            ".g.resources",
            StringComparison.OrdinalIgnoreCase));
    using (var generatedResourcesStream =
           desktopAssembly.GetManifestResourceStream(
               generatedResourcesName) ??
           throw new InvalidOperationException(
               "WPF generated resource stream is missing."))
    using (var resourceReader =
           new ResourceReader(generatedResourcesStream))
    {
        var packagedResources = resourceReader
            .Cast<DictionaryEntry>()
            .Select(entry => (string)entry.Key)
            .ToHashSet(StringComparer.OrdinalIgnoreCase);
        var imagePaths = wikiReference.Ammunition
            .Select(item => item.DamageTypeIcon)
            .Concat(wikiReference.Resistances.Select(
                item => item.DamageTypeIcon))
            .Append(wikiReference.AuthorFactionIcon)
            .Distinct(StringComparer.Ordinal);

        Assert(
            imagePaths.All(path =>
                path.StartsWith(
                    $"pack://application:,,,/{desktopAssembly.GetName().Name};component/",
                    StringComparison.Ordinal) &&
                packagedResources.Contains(PackResourceKey(path))),
            "Every Wiki image URI resolves to a packaged WPF resource");
    }
    var heavyKineticResistance = wikiReference.Resistances.Single(item =>
        item.WikiUri.AbsolutePath.EndsWith(
            "/Heavy_Kinetic",
            StringComparison.Ordinal));
    Assert(
        heavyKineticResistance.UnarmouredSortValue == 0.60 &&
        heavyKineticResistance.LightArmourSortValue == 0.15 &&
        heavyKineticResistance.HeavyArmourSortValue == 0.01,
        "Wiki compares all three vehicle resistance profiles");
    Assert(
        wikiReference.Tanks.Count == 66,
        "Wiki armoured vehicle catalog");
    var javelinWikiRow = wikiReference.Tanks.Single(item =>
        item.Name == "HH-a “Javelin”");
    Assert(
        javelinWikiRow.Weapons.Contains(
            "Lamentum mm.IV",
            StringComparison.Ordinal) &&
        javelinWikiRow.Weapons.Contains(
            "Mounted Fissura gd.I",
            StringComparison.Ordinal) &&
        javelinWikiRow.MinimumWeaponRangeSortValue == 0 &&
        javelinWikiRow.MaximumWeaponRangeSortValue == 0,
        "Wiki exposes an empty tripod mount and its compatible weapons");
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
        silverhandWikiRow.Resistance == "Heavy Armour" &&
        silverhandWikiRow.WeaponRange.Contains("35", StringComparison.Ordinal) &&
        silverhandWikiRow.WeaponRange.Contains("40", StringComparison.Ordinal),
        "Wiki tank range exposes minimum and maximum weapon sort values");
    Assert(wikiReference.Tanks.Single(item => item.Name == "85K-a “Spatha”").ArmourSortValue == 13550,
        "Wiki shows the Spatha's 1.68 release armour");
    Assert(
        wikiReference.Tanks
            .Where(item => !double.IsNaN(item.ArmourSortValue))
            .OrderBy(item => item.ArmourSortValue)
            .First()
            .ArmourSortValue == 2100 &&
        wikiReference.Tanks
            .OrderByDescending(item => item.ArmourSortValue)
            .First()
            .ArmourSortValue == 17650,
        "Wiki tank armour uses numeric sort values");
    Assert(
        wikiReference.Sources.Count == 12 &&
        wikiReference.Sources.Any(item =>
            item.Uri.AbsolutePath.EndsWith("/update-68-release-notes", StringComparison.Ordinal)) &&
        wikiReference.Sources.Any(item =>
            item.Uri.AbsolutePath.EndsWith(
                "/Mounted_Weapons",
                StringComparison.Ordinal)),
        "Wiki source catalog");
    Assert(
        wikiReference.Ammunition.Single(item =>
            item.Name == "Tremola Grenade GPb-1").MassOpponentAllowed == "否",
        "Wiki exposes Tremola mass-opponent restriction");
    var lab = wikiReference.Lab;
    Assert(
        lab.TargetTanks.Count == 101 &&
        lab.AttackerTanks.Count == 56,
        "Lab includes AFVs with fixed weapons as explicit shot sources");
    lab.SelectedTargetTank = lab.TargetTanks.Single(item => item.Name == "Kb-12 “Oracle”");
    lab.SelectedAmmunition = AmmunitionCatalog.BoltOfZeus;
    Assert(
        !lab.HasTargetArmour &&
        lab.TargetArmourHitPoints == 0 &&
        lab.FinalPenetrationChancePercent == 100 &&
        lab.DamageAfterResistanceDisplay == "1000",
        "Lab calculates Bolt of Zeus against an unarmoured vehicle without deflection");
    lab.SelectedAmmunition = AmmunitionCatalog.FortyMillimetre;
    lab.SelectedTargetTank = lab.TargetTanks.Single(item => item.Name == "Lance-50 “Lampades”");
    lab.AttackBearingDegrees = 0;
    lab.DistanceMetres = 40;
    Assert(!lab.HasTargetArmour && lab.FinalPenetrationChancePercent == 25 &&
        lab.DestroyExpectedShotsDisplay == "—", "Partial armour target shows only known intact chance");
    lab.SelectedTargetTank = lab.TargetTanks.Single(item =>
        item.Name == "T12 “Actaeon” Tankette");
    Assert(
        lab.SelectedTargetTank.ResistanceType ==
        VehicleResistanceType.HeavyArmour,
        "Lab can select an early armoured fighting vehicle target");
    lab.SelectedTargetTank = lab.TargetTanks.Single(item =>
        item.Name == "Silverhand - Mk. IV");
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
        Math.Abs(obliqueSide.AngleBonusPercent - 34.641016) < 0.001,
        "Lab sine-based side geometry");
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
        lab.SelectedAttackerTank.InstalledWeapons.Count &&
        lab.IsShotInWeaponRange,
        "Lab exposes attacker weapons and live range state");
    lab.SelectedTargetTank = lab.TargetTanks.Single(item => item.Name == "85K-a “Spatha”");
    lab.TargetArmourPercent = 100;
    lab.SelectedAttackerTank = lab.AttackerTanks.Single(item => item.Name == "Silverhand - Mk. IV");
    lab.SelectedAttackerWeapon = lab.AttackerWeaponOptions.Single(
        option => option.Ammunition == AmmunitionCatalog.SixtyEightMillimetre);
    Assert(
        lab.TargetArmourHitPoints == 13550 &&
        lab.SustainedRateDisplay == LocalizationService.Format("WikiLabRoundsPerMinute", "15") &&
        lab.RawDamagePerMinuteDisplay == "9000",
        "Lab calculates Silverhand hull-gun cadence against the Spatha's release armour");
    lab.SelectedAttackerTank = lab.AttackerTanks.Single(item =>
        item.Name == "Niska Mk. II Blinder");
    Assert(
        lab.AttackerWeaponRows.Count == 1 &&
        lab.AttackerWeaponRows.Single().Ammunition.Contains(
            "68mm",
            StringComparison.Ordinal),
        "Lab exposes fixed early-AFV weapons as shot sources");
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
    Assert(viewModel.VehicleFilters.Count == 4, "Duel vehicle filter count");
    Assert(
        viewModel.MassVehicleFilters.Count == 4,
        "Mass vehicle filter count");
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

    viewModel.SelectedWarden = viewModel.WardenTanks.Single(tank => tank.CommonName == "Silverhand");
    viewModel.SelectedColonial = viewModel.ColonialTanks.Single(tank => tank.CommonName == "Spatha");
    await viewModel.RunAsync();
    Assert(viewModel.Results.Count == 4, "UI simulation scenario count");
    Assert(viewModel.Results.All(result => result.Iterations == 1_000 &&
        result.AverageShots > 0 &&
        result.WardenWins + result.ColonialWins + result.MutualDestructions + result.Timeouts == result.Iterations),
        "Silverhand versus Spatha reports every simulated duel");
    Assert(
        viewModel.Results.Any(result =>
            result.WardenArmourPercent == 60 &&
            result.ColonialArmourPercent == 100),
        "UI simulation contains Warden 60 / Colonial 100");
    Assert(
        viewModel.Results.All(result => result.Scenario.Contains('装')),
        "Simulation result scenarios use Chinese");

    viewModel.SelectedVehicleFilter = viewModel.VehicleFilters.Single(
        filter =>
            filter.Code ==
            VehicleFilterCodes.ArmouredFightingVehicles);
    Assert(
        viewModel.WardenTanks.Count == 12 &&
        viewModel.ColonialTanks.Count == 12 &&
        viewModel.WardenTanks
            .Concat(viewModel.ColonialTanks)
            .All(vehicle =>
                vehicle is ArmouredFightingVehicleProfile),
        "AFV duel filter");
    viewModel.SelectedWarden = viewModel.WardenTanks.Single(vehicle =>
        vehicle.CommonName.Contains(
            "Niska Mk. I Gun",
            StringComparison.Ordinal));
    viewModel.SelectedColonial = viewModel.ColonialTanks.Single(vehicle =>
        vehicle.CommonName.Contains(
            "Gemini",
            StringComparison.Ordinal));
    viewModel.SelectedIterations = 10;
    await viewModel.RunAsync();
    Assert(
        viewModel.WardenWeapons.Count == 0 &&
        viewModel.ColonialWeapons.Count > 0 &&
        viewModel.Results.Count == 4 &&
        viewModel.Results.All(result => result.AverageShots > 0),
        "Unarmed AFV can duel an armed AFV");
    viewModel.SelectedWarden = viewModel.WardenTanks.Single(vehicle =>
        vehicle.CommonName == "O'Brien V.190 Knave");
    viewModel.SelectedColonial = viewModel.ColonialTanks.Single(vehicle =>
        vehicle.CommonName.Contains(
            "Acheron",
            StringComparison.Ordinal));
    viewModel.DistanceMetres = 30;
    Assert(
        viewModel.HasDuelRangeAdjustment &&
        viewModel.DuelRangeAdjustmentText.Contains("30", StringComparison.Ordinal) &&
        viewModel.DuelRangeAdjustmentText.Contains("28", StringComparison.Ordinal),
        "Duel UI warns when the selected distance exceeds weapon range");
    await viewModel.RunAsync();
    Assert(
        viewModel.Results.Count == 4,
        "Short-range warning does not block the duel calculation");

    viewModel.SelectedResearchMode = viewModel.ResearchModes.Single(
        mode => mode.Code == ResearchModeCodes.MassComparison);
    viewModel.SelectedMassFaction = viewModel.MassFactions.Single(
        faction => faction.Code == FactionCodes.Warden);
    viewModel.SelectedMassVehicleFilter =
        viewModel.MassVehicleFilters.Single(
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

    viewModel.SelectedIterations = 10;
    viewModel.SelectedMassVehicleFilter =
        viewModel.MassVehicleFilters.Single(
            filter =>
                filter.Code ==
                VehicleFilterCodes.ArmouredFightingVehicles);
    Assert(
        viewModel.MassOpponentsUseAllWeapons,
        "AFV mass roster enables every fixed weapon");
    Assert(
        viewModel.MassSubjectTanks.Count == 32 &&
        viewModel.MassSubjectTanks.Count(vehicle =>
            vehicle is ArmouredFightingVehicleProfile) == 12,
        "AFVs are available as mass-comparison subjects");
    viewModel.SelectedMassTank = viewModel.MassSubjectTanks.Single(vehicle =>
        vehicle.CommonName == "O'Brien V.190 Knave");
    Assert(
        viewModel.HasMassRangeAdjustment &&
        viewModel.MassRangeAdjustmentText.Contains("30", StringComparison.Ordinal) &&
        viewModel.MassRangeAdjustmentText.Contains("28", StringComparison.Ordinal),
        "Mass UI warns when the selected vehicle cannot reach the start distance");
    await viewModel.RunMassAsync();
    Assert(
        viewModel.MassResults.Count == 12,
        "Mass AFV opponent count");
    Assert(
        viewModel.MassResults.All(result =>
            result.Opponent is ArmouredFightingVehicleProfile),
        "Mass AFV filter contains only armoured fighting vehicles");
    Assert(
        viewModel.MassResults.Any(result =>
            result.Opponent.CommonName.Contains(
                "Javelin",
                StringComparison.Ordinal) &&
            result.Opponent.InstalledWeapons.Count == 0),
        "Empty tripod carrier remains unarmed in mass simulation");
    var xiphosResult = viewModel.MassResults.Single(result =>
        result.Opponent.CommonName.Contains(
            "Xiphos",
            StringComparison.Ordinal));
    var javelinResult = viewModel.MassResults.Single(result =>
        result.Opponent.CommonName.Contains(
            "Javelin",
            StringComparison.Ordinal));
    var doruResult = viewModel.MassResults.Single(result =>
        result.Opponent.CommonName.Contains(
            "Doru",
            StringComparison.Ordinal));
    var acheronResult = viewModel.MassResults.Single(result =>
        result.Opponent.CommonName.Contains(
            "Acheron",
            StringComparison.Ordinal));
    Assert(
        xiphosResult.Scenarios.Average(result => result.AverageShots) >
        javelinResult.Scenarios.Average(result => result.AverageShots),
        "AFV machine-gun fire is included in mass simulation");
    Assert(
        doruResult.Scenarios.All(result =>
            result.SubjectWinPercent == 100 &&
            result.TimeoutPercent == 0),
        "Knave closes to 28 m and defeats Doru in every armour scenario");
    Assert(
        acheronResult.Scenarios.All(result =>
            result.SubjectWinPercent == 100 &&
            result.TimeoutPercent == 0),
        "Knave keeps firing after its opening grenade against unarmed Acheron");
    var restartedAfvMode = new MainWindowViewModel(simulationStore);
    Assert(
        restartedAfvMode.SelectedMassVehicleFilter.Code ==
        VehicleFilterCodes.ArmouredFightingVehicles,
        "AFV mass filter restored after restart");
    Assert(
        restartedAfvMode.SelectedVehicleFilter.Code ==
        VehicleFilterCodes.ArmouredFightingVehicles &&
        restartedAfvMode.SelectedMassTank?.CommonName ==
        "O'Brien V.190 Knave",
        "AFV duel filter and AFV mass subject restored after restart");

    Console.WriteLine("PASS  Four default armour scenarios");
    Console.WriteLine("PASS  Desktop settings JSON round trip");
    Console.WriteLine("PASS  English and Chinese runtime localization");
    Console.WriteLine("PASS  Language selection persistence");
    Console.WriteLine("PASS  Localized Wiki reference uses live catalogs");
    Console.WriteLine("PASS  Localized Wiki authors profile");
    Console.WriteLine("PASS  Wiki damage icons and numeric tank sorting");
    Console.WriteLine("PASS  Wiki links, weapon ranges, and lab ammunition icon");
    Console.WriteLine("PASS  Interactive penetration laboratory");
    var airLab = new PenetrationLabViewModel();
    airLab.SelectedSourceMode = airLab.SourceModes.Single(item => item.Code == "aircraft");
    airLab.SelectedTargetTank = airLab.TargetTanks.Single(item => item.Name.Contains("Koronides", StringComparison.Ordinal));
    Assert(airLab.AirPayloadChoices.SequenceEqual([1, 2]) && !airLab.ShowLaunchDistance &&
        airLab.DamageAfterResistanceDisplay == "937" && !airLab.HasTargetArmour,
        "Myrmidon bombs available against a field gun without Tank Armour");
    airLab.SelectedAircraft = airLab.Aircraft.Single(item => item.Name == "Tulka S2 Wyvern");
    airLab.AirPayloadSpent = 4;
    Assert(airLab.ShowLaunchDistance && airLab.AirPayloadChoices.Count == 12 &&
        airLab.DamageAfterResistanceDisplay == "220" && airLab.AirStrikeSummary.Contains("120", StringComparison.Ordinal),
        "Wyvern can disable Koronides in four impacts but leaves it alive");
    airLab.DistanceMetres = 76;
    Assert(airLab.DamageAfterResistanceDisplay == "0" && airLab.AirBlastDamageDisplay == "0%",
        "Out-of-range air strikes do no damage");
    airLab.SelectedTargetCategory = airLab.TargetCategories.Single(item => item.Code == "SmallShips");
    Assert(airLab.TargetChoices.Count == 19 && airLab.TargetChoices.All(target => target is SmallShipProfile),
        "Target category separates all small ships from land vehicles");
    airLab.SelectedTargetTank = airLab.TargetChoices.Single(target => target.Name.Contains("Charon", StringComparison.Ordinal));
    airLab.DistanceMetres = 30;
    airLab.AirPayloadSpent = 12;
    Assert(airLab.DamageAfterResistanceDisplay == "110" &&
        airLab.AirStrikeSummary.Contains("530", StringComparison.Ordinal) &&
        airLab.AirStrikeSummary.Contains("17", StringComparison.Ordinal),
        "Armoured Ship resistance and theoretical hit count are shown separately from the attack");
    airLab.SelectedAircraftAttack = airLab.AircraftAttackOptions.Single(attack => attack.IsDirectFire);
    Assert(airLab.IsAirDirectMode && airLab.AirPayloadChoices.Count == 75 &&
        airLab.DamageAfterResistanceDisplay == "1", "Auxiliary weapon applies naval small-arms resistance");
    airLab.SelectedSourceMode = airLab.SourceModes[0];
    Assert(airLab.FinalPenetrationChanceDisplay == "—" && airLab.DestroyExpectedShotsDisplay == "—",
        "Unquantified naval Tank Armour is not treated as guaranteed penetration");
    Console.WriteLine("PASS  Field weapon DPM and destruction-time laboratory");
    Console.WriteLine("PASS  Aircraft attack mode and field weapon targets");
    Console.WriteLine("PASS  Vehicle roster filter persistence");
    Console.WriteLine("PASS  Four duel and mass vehicle roster filters");
    Console.WriteLine("PASS  UI simulation runs all four scenarios");
    Console.WriteLine("PASS  Mass comparison and AFV roster persist independently");
    Console.WriteLine();
    Console.WriteLine("15/15 checks passed.");
    return 0;
}
finally
{
    if (Directory.Exists(temporaryDirectory))
    {
        Directory.Delete(temporaryDirectory, recursive: true);
    }
}

static string PackResourceKey(string packUri)
{
    const string componentMarker = ";component/";
    var markerIndex = packUri.IndexOf(
        componentMarker,
        StringComparison.OrdinalIgnoreCase);
    if (markerIndex < 0)
    {
        throw new InvalidOperationException(
            $"Invalid WPF component resource URI: {packUri}");
    }

    return Uri.UnescapeDataString(
        packUri[(markerIndex + componentMarker.Length)..]);
}

static void Assert(bool condition, string message)
{
    if (!condition)
    {
        throw new InvalidOperationException(message);
    }
}
