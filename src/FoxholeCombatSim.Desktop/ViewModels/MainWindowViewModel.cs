using System.Collections.ObjectModel;
using System.ComponentModel;
using System.IO;
using System.Runtime.CompilerServices;
using FoxholeCombatSim.Data;
using FoxholeCombatSim.Desktop.Localization;
using FoxholeCombatSim.Desktop.Settings;
using FoxholeCombatSim.Domain;
using FoxholeCombatSim.Reporting;
using FoxholeCombatSim.Simulation;

namespace FoxholeCombatSim.Desktop.ViewModels;

public sealed class MainWindowViewModel : INotifyPropertyChanged
{
    private readonly DesktopSettingsStore _settingsStore;
    private LanguageOption _selectedLanguage = LocalizationService.Languages[0];
    private LocalizedChoiceOption _selectedResearchMode = null!;
    private VehicleFilterOption _selectedVehicleFilter = null!;
    private FactionOption _selectedMassFaction = null!;
    private VehicleFilterOption _selectedMassVehicleFilter = null!;
    private IArmouredCombatVehicleProfile? _selectedWarden;
    private IArmouredCombatVehicleProfile? _selectedColonial;
    private IArmouredCombatVehicleProfile? _selectedMassTank;
    private bool _grantOpeningShot = true;
    private int _selectedIterations = 10_000;
    private double _distanceMetres = 30;
    private double _angleMaximumPercent = 5;
    private bool _isBusy;
    private string _statusText = string.Empty;
    private SimulationResultViewModel? _selectedResult;
    private IReadOnlyList<TankComparisonReportRow> _reportRows = [];
    private IReadOnlyList<TankComparisonReportRow> _massReportRows = [];
    private string _lastDurationText = "—";
    private double? _lastDurationSeconds;
    private string _massLastDurationText = "—";
    private double? _massLastDurationSeconds;

    public MainWindowViewModel(DesktopSettingsStore? settingsStore = null)
    {
        _settingsStore = settingsStore ?? new DesktopSettingsStore();
        var settings = _settingsStore.Load();
        LocalizationService.ApplyLanguage(settings.LanguageCode);
        _selectedLanguage = LocalizationService.Languages.First(
            item => item.Code == LocalizationService.CurrentLanguageCode);
        _statusText = LocalizationService.Get("StatusReady");

        IterationOptions = [1_000, 5_000, 10_000, 25_000, 50_000];
        ArmourOptions = Enumerable.Range(0, 101).ToArray();

        ResearchModes.Add(new LocalizedChoiceOption(
            ResearchModeCodes.Duel,
            "DuelMode"));
        ResearchModes.Add(new LocalizedChoiceOption(
            ResearchModeCodes.MassComparison,
            "MassComparisonMode"));
        _selectedResearchMode = ResearchModes.First(
            item => item.Code == settings.ResearchModeCode);

        MassFactions.Add(new FactionOption(
            FactionCodes.Warden,
            "Warden",
            Faction.Warden));
        MassFactions.Add(new FactionOption(
            FactionCodes.Colonial,
            "Colonial",
            Faction.Colonial));
        _selectedMassFaction = MassFactions.First(
            item => item.Code == settings.MassFactionCode);

        VehicleFilters.Add(new VehicleFilterOption(
            VehicleFilterCodes.MainBattleTanks,
            "MainBattleTanks",
            VehicleCatalogTag.MainBattleTank));
        VehicleFilters.Add(new VehicleFilterOption(
            VehicleFilterCodes.BattleAndSuperTanks,
            "BattleAndSuperTanks",
            VehicleCatalogTag.BattleOrSuperTank));
        VehicleFilters.Add(new VehicleFilterOption(
            VehicleFilterCodes.AllVehicles,
            "AllVehicles",
            VehicleCatalogTag.None));
        VehicleFilters.Add(new VehicleFilterOption(
            VehicleFilterCodes.ArmouredFightingVehicles,
            "ArmouredFightingVehicles",
            VehicleCatalogTag.None));
        foreach (var filter in VehicleFilters)
        {
            MassVehicleFilters.Add(filter);
        }
        _selectedVehicleFilter = VehicleFilters.First(
            item => item.Code == settings.VehicleFilterCode);
        _selectedMassVehicleFilter = MassVehicleFilters.First(
            item => item.Code == settings.MassVehicleFilterCode);
        PopulateTankLists();

        _selectedIterations = settings.Iterations;
        _distanceMetres = settings.DistanceMetres;
        _angleMaximumPercent = settings.AngleMaximumPercent;
        _grantOpeningShot = settings.GrantOpeningShot;

        for (var index = 0; index < settings.ArmourScenarios.Count; index++)
        {
            var scenario = new ArmourScenarioViewModel(
                index + 1,
                settings.ArmourScenarios[index],
                ArmourOptions);
            scenario.PropertyChanged += ScenarioSettingsChanged;
            ArmourScenarios.Add(scenario);
        }

        SelectedWarden = WardenTanks.FirstOrDefault(
            tank => tank.CommonName == "Silverhand") ??
            WardenTanks.FirstOrDefault();
        SelectedColonial = ColonialTanks.FirstOrDefault(
            tank => tank.CommonName == "Nemesis") ??
            ColonialTanks.FirstOrDefault();
        PopulateMassSubjectTanks(settings.MassSelectedTankName);
    }

    public ObservableCollection<IArmouredCombatVehicleProfile> WardenTanks { get; } = [];

    public ObservableCollection<IArmouredCombatVehicleProfile> ColonialTanks { get; } = [];

    public IReadOnlyList<int> IterationOptions { get; }

    public IReadOnlyList<int> ArmourOptions { get; }

    public IReadOnlyList<LanguageOption> Languages =>
        LocalizationService.Languages;

    public ObservableCollection<WeaponSelectionViewModel> WardenWeapons { get; } = [];

    public ObservableCollection<WeaponSelectionViewModel> ColonialWeapons { get; } = [];

    public ObservableCollection<SimulationResultViewModel> Results { get; } = [];

    public ObservableCollection<MassOpponentResultViewModel> MassResults { get; } = [];

    public ObservableCollection<ArmourScenarioViewModel> ArmourScenarios { get; } = [];

    public ObservableCollection<VehicleFilterOption> VehicleFilters { get; } = [];

    public ObservableCollection<VehicleFilterOption> MassVehicleFilters { get; } = [];

    public ObservableCollection<LocalizedChoiceOption> ResearchModes { get; } = [];

    public ObservableCollection<FactionOption> MassFactions { get; } = [];

    public ObservableCollection<IArmouredCombatVehicleProfile> MassSubjectTanks { get; } = [];

    public ObservableCollection<WeaponSelectionViewModel> MassWeapons { get; } = [];

    public string SettingsPath => _settingsStore.SettingsPath;

    public string VehicleRosterSummary => LocalizationService.Format(
        "VehicleRosterSummary",
        WardenTanks.Count,
        ColonialTanks.Count);

    public LocalizedChoiceOption SelectedResearchMode
    {
        get => _selectedResearchMode;
        set
        {
            if (value is null || _selectedResearchMode == value)
            {
                return;
            }

            _selectedResearchMode = value;
            OnPropertyChanged();
            OnPropertyChanged(nameof(IsDuelMode));
            OnPropertyChanged(nameof(IsMassComparisonMode));
            PersistSettings();
        }
    }

    public bool IsDuelMode =>
        SelectedResearchMode.Code == ResearchModeCodes.Duel;

    public bool IsMassComparisonMode =>
        SelectedResearchMode.Code == ResearchModeCodes.MassComparison;

    public LanguageOption SelectedLanguage
    {
        get => _selectedLanguage;
        set
        {
            if (value is null || _selectedLanguage == value)
            {
                return;
            }

            _selectedLanguage = value;
            LocalizationService.ApplyLanguage(value.Code);
            OnPropertyChanged();
            RefreshLocalization();
            PersistSettings();
        }
    }

    public VehicleFilterOption SelectedVehicleFilter
    {
        get => _selectedVehicleFilter;
        set
        {
            if (value is null || _selectedVehicleFilter == value)
            {
                return;
            }

            _selectedVehicleFilter = value;
            OnPropertyChanged();
            PopulateTankLists(preserveSelection: true);
            ClearResults();
            PersistSettings();
        }
    }

    public FactionOption SelectedMassFaction
    {
        get => _selectedMassFaction;
        set
        {
            if (value is null || _selectedMassFaction == value)
            {
                return;
            }

            _selectedMassFaction = value;
            OnPropertyChanged();
            PopulateMassSubjectTanks();
            NotifyRangeAdjustment();
            ClearMassResults();
            PersistSettings();
        }
    }

    public VehicleFilterOption SelectedMassVehicleFilter
    {
        get => _selectedMassVehicleFilter;
        set
        {
            if (value is null || _selectedMassVehicleFilter == value)
            {
                return;
            }

            _selectedMassVehicleFilter = value;
            OnPropertyChanged();
            PopulateMassSubjectVehicles();
            OnPropertyChanged(nameof(MassOpponentCountText));
            OnPropertyChanged(nameof(MassOpponentsUseAllWeapons));
            OnPropertyChanged(nameof(MassOpponentAmmunitionText));
            NotifyRangeAdjustment();
            ClearMassResults();
            PersistSettings();
        }
    }

    public IArmouredCombatVehicleProfile? SelectedMassTank
    {
        get => _selectedMassTank;
        set
        {
            if (ReferenceEquals(_selectedMassTank, value))
            {
                return;
            }

            _selectedMassTank = value;
            ReplaceWeapons(MassWeapons, value);
            OnPropertyChanged();
            OnPropertyChanged(nameof(MassTankSummary));
            OnPropertyChanged(nameof(MassHeaderTitle));
            NotifyRangeAdjustment();
            ClearMassResults();
            PersistSettings();
        }
    }

    public string MassTankSummary => TankSummary(SelectedMassTank);

    public string MassOpponentCountText => LocalizationService.Format(
        "MassOpponentCount",
        GetMassOpponents().Count);

    public bool MassOpponentsUseAllWeapons =>
        SelectedMassVehicleFilter.Code ==
        VehicleFilterCodes.ArmouredFightingVehicles;

    public string MassOpponentAmmunitionText => LocalizationService.Get(
        MassOpponentsUseAllWeapons
            ? "MassOpponentAllWeapons"
            : "MassOpponentAmmoRestriction");

    public bool HasMassRangeAdjustment =>
        GetMassRangeAdjustment().AffectedOpponents > 0;

    public string MassRangeAdjustmentText
    {
        get
        {
            var adjustment = GetMassRangeAdjustment();
            return adjustment.AffectedOpponents == 0
                ? string.Empty
                : adjustment.SubjectMaximumRange is not null &&
                  adjustment.SubjectMaximumRange <
                  DistanceMetres - 0.000000001
                    ? LocalizationService.Format(
                        "MassSelectedRangeAdjustmentWarning",
                        adjustment.SubjectMaximumRange,
                        DistanceMetres,
                        adjustment.AffectedOpponents,
                        adjustment.TotalOpponents,
                        adjustment.MinimumEngagementDistance)
                    : LocalizationService.Format(
                        "MassRangeAdjustmentWarning",
                        adjustment.AffectedOpponents,
                        adjustment.TotalOpponents,
                        DistanceMetres,
                        adjustment.MinimumEngagementDistance);
        }
    }

    public IArmouredCombatVehicleProfile? SelectedWarden
    {
        get => _selectedWarden;
        set
        {
            if (ReferenceEquals(_selectedWarden, value))
            {
                return;
            }

            _selectedWarden = value;
            ReplaceWeapons(WardenWeapons, value);
            OnPropertyChanged();
            OnPropertyChanged(nameof(WardenSummary));
            NotifyRangeAdjustment();
            ClearResults();
        }
    }

    public IArmouredCombatVehicleProfile? SelectedColonial
    {
        get => _selectedColonial;
        set
        {
            if (ReferenceEquals(_selectedColonial, value))
            {
                return;
            }

            _selectedColonial = value;
            ReplaceWeapons(ColonialWeapons, value);
            OnPropertyChanged();
            OnPropertyChanged(nameof(ColonialSummary));
            NotifyRangeAdjustment();
            ClearResults();
        }
    }

    public string WardenSummary => TankSummary(SelectedWarden);

    public string ColonialSummary => TankSummary(SelectedColonial);

    public bool HasDuelRangeAdjustment =>
        GetDuelEngagementDistance() < DistanceMetres - 0.000000001;

    public string DuelRangeAdjustmentText
    {
        get
        {
            var engagementDistance = GetDuelEngagementDistance();
            return engagementDistance >= DistanceMetres - 0.000000001
                ? string.Empty
                : LocalizationService.Format(
                    "DuelRangeAdjustmentWarning",
                    DistanceMetres,
                    engagementDistance);
        }
    }

    public bool GrantOpeningShot
    {
        get => _grantOpeningShot;
        set
        {
            if (SetField(ref _grantOpeningShot, value))
            {
                ClearResults();
                ClearMassResults();
                PersistSettings();
            }
        }
    }

    public int SelectedIterations
    {
        get => _selectedIterations;
        set
        {
            if (SetField(ref _selectedIterations, value))
            {
                ClearResults();
                ClearMassResults();
                PersistSettings();
            }
        }
    }

    public double DistanceMetres
    {
        get => _distanceMetres;
        set
        {
            if (SetField(ref _distanceMetres, value))
            {
                NotifyRangeAdjustment();
                ClearResults();
                ClearMassResults();
                PersistSettings();
            }
        }
    }

    public double AngleMaximumPercent
    {
        get => _angleMaximumPercent;
        set
        {
            if (SetField(ref _angleMaximumPercent, value))
            {
                ClearResults();
                ClearMassResults();
                PersistSettings();
            }
        }
    }

    public bool IsBusy
    {
        get => _isBusy;
        private set
        {
            if (SetField(ref _isBusy, value))
            {
                OnPropertyChanged(nameof(IsNotBusy));
            }
        }
    }

    public bool IsNotBusy => !IsBusy;

    public bool HasResults => Results.Count > 0;

    public bool CanExport => HasResults && !IsBusy;

    public bool HasMassResults => MassResults.Count > 0;

    public bool CanExportMass => HasMassResults && !IsBusy;

    public string MassLastDurationText
    {
        get => _massLastDurationText;
        private set => SetField(ref _massLastDurationText, value);
    }

    public string MassHeaderTitle => SelectedMassTank is null
        ? LocalizationService.Get("TankNotSelected")
        : LocalizationService.Format(
            "MassHeaderTitle",
            SelectedMassTank.CommonName,
            MassResults.Count);

    public string MassAverageWinDisplay => MassResults.Count == 0
        ? "—"
        : $"{MassResults
            .SelectMany(item => item.Scenarios)
            .Average(item => item.SubjectWinPercent):0.00}%";

    public string MassTotalBattlesDisplay => _massReportRows.Count == 0
        ? "—"
        : _massReportRows
            .Sum(row => row.Result.Stage.Iterations)
            .ToString("N0");

    public string MassOpponentResultCountDisplay =>
        MassResults.Count.ToString("N0");

    public string StatusText
    {
        get => _statusText;
        private set => SetField(ref _statusText, value);
    }

    public string LastDurationText
    {
        get => _lastDurationText;
        private set => SetField(ref _lastDurationText, value);
    }

    public SimulationResultViewModel? SelectedResult
    {
        get => _selectedResult;
        set => SetField(ref _selectedResult, value);
    }

    public async Task RunAsync()
    {
        if (SelectedWarden is null || SelectedColonial is null)
        {
            throw new InvalidOperationException(
                LocalizationService.Get("ErrorSelectTanks"));
        }

        var selectedWardenWeapons = WardenWeapons
            .Where(item => item.IsSelected)
            .Select(item => item.Weapon)
            .ToArray();
        var selectedColonialWeapons = ColonialWeapons
            .Where(item => item.IsSelected)
            .Select(item => item.Weapon)
            .ToArray();

        if ((selectedWardenWeapons.Length == 0 &&
             SelectedWarden.InstalledWeapons.Count > 0) ||
            (selectedColonialWeapons.Length == 0 &&
             SelectedColonial.InstalledWeapons.Count > 0))
        {
            throw new InvalidOperationException(
                LocalizationService.Get("ErrorSelectWeapons"));
        }

        if (SelectedIterations <= 0)
        {
            throw new InvalidOperationException(
                LocalizationService.Get("ErrorIterations"));
        }

        var warden = CreateCombatProfile(SelectedWarden, selectedWardenWeapons);
        var colonial = CreateCombatProfile(SelectedColonial, selectedColonialWeapons);
        var variants = CreateVariants();
        var startedAt = DateTime.UtcNow;

        PersistSettings();
        ClearResults();
        IsBusy = true;
        StatusText = LocalizationService.Format(
            "StatusCalculating",
            variants.Count * SelectedIterations);

        try
        {
            var rows = await Task.Run(() =>
            {
                var calculatedRows = new List<TankComparisonReportRow>(variants.Count);
                var wardenLoadout = TankCombatLoadout.Full(warden);
                var colonialLoadout = TankCombatLoadout.Full(colonial);

                for (var index = 0; index < variants.Count; index++)
                {
                    var variant = variants[index];
                    var stage = new SimpleSimulationStage
                    {
                        Name = variant.Name,
                        FirstTank = warden,
                        FirstWeaponName =
                            warden.InstalledWeapons.FirstOrDefault()?.Name,
                        FirstAmmunition =
                            warden.InstalledWeapons.FirstOrDefault()?
                                .CompatibleAmmunition[0],
                        SecondTank = colonial,
                        SecondWeaponName =
                            colonial.InstalledWeapons.FirstOrDefault()?.Name,
                        SecondAmmunition =
                            colonial.InstalledWeapons.FirstOrDefault()?
                                .CompatibleAmmunition[0],
                        UseAllTankWeapons = true,
                        CombatDistanceMetres = DistanceMetres,
                        FirstInitialHealthPercent = 100,
                        FirstInitialArmourPercent = variant.WardenArmourPercent,
                        SecondInitialHealthPercent = 100,
                        SecondInitialArmourPercent = variant.ColonialArmourPercent,
                        AngleBonusRangePercent = new DoubleRange(
                            0,
                            AngleMaximumPercent),
                        GrantLongerRangeOpeningShot = GrantOpeningShot,
                        Iterations = SelectedIterations,
                        RandomSeed = 26_072_026 + index,
                        TickSeconds = 1,
                        MaximumDuelDurationSeconds = 300
                    };

                    calculatedRows.Add(new TankComparisonReportRow(
                        variant,
                        wardenLoadout,
                        colonialLoadout,
                        BatchSimulationRunner.Run(stage)));
                }

                return (IReadOnlyList<TankComparisonReportRow>)calculatedRows;
            });

            _reportRows = rows;
            foreach (var result in rows.Select(SimulationResultViewModel.From))
            {
                Results.Add(result);
            }

            SelectedResult = Results[0];
            _lastDurationSeconds =
                (DateTime.UtcNow - startedAt).TotalSeconds;
            LastDurationText =
                $"{_lastDurationSeconds:0.0}" +
                LocalizationService.Get("SecondsSuffix");
            StatusText = LocalizationService.Format(
                "StatusCompleted",
                variants.Count * SelectedIterations);
            NotifyResultState();
        }
        finally
        {
            IsBusy = false;
            OnPropertyChanged(nameof(CanExport));
        }
    }

    public async Task RunMassAsync()
    {
        if (SelectedMassTank is null)
        {
            throw new InvalidOperationException(
                LocalizationService.Get("ErrorSelectMassTank"));
        }

        var selectedWeapons = MassWeapons
            .Where(item => item.IsSelected)
            .Select(item => item.Weapon)
            .ToArray();
        if (selectedWeapons.Length == 0 &&
            SelectedMassTank.InstalledWeapons.Count > 0)
        {
            throw new InvalidOperationException(
                LocalizationService.Get("ErrorSelectMassWeapons"));
        }

        if (SelectedIterations <= 0)
        {
            throw new InvalidOperationException(
                LocalizationService.Get("ErrorIterations"));
        }

        var subject = CreateCombatProfile(
            SelectedMassTank,
            selectedWeapons);
        var opponents = GetMassOpponents().ToArray();
        if (opponents.Length == 0)
        {
            throw new InvalidOperationException(
                LocalizationService.Get("ErrorNoMassOpponents"));
        }

        var variants = CreateVariants();
        var restrictOpponentAmmunition =
            !MassOpponentsUseAllWeapons;
        var totalBattles =
            opponents.Length *
            variants.Count *
            SelectedIterations;
        var startedAt = DateTime.UtcNow;

        PersistSettings();
        ClearMassResults();
        IsBusy = true;
        StatusText = LocalizationService.Format(
            "StatusCalculating",
            totalBattles);

        try
        {
            var rows = await Task.Run(() =>
            {
                var rowsByOpponent =
                    new TankComparisonReportRow[opponents.Length][];

                Parallel.For(
                    0,
                    opponents.Length,
                    opponentIndex =>
                    {
                        var opponent = opponents[opponentIndex];
                        IArmouredCombatVehicleProfile warden =
                            subject.Faction == Faction.Warden
                            ? subject
                            : opponent;
                        IArmouredCombatVehicleProfile colonial =
                            subject.Faction == Faction.Colonial
                            ? subject
                            : opponent;
                        var wardenLoadout = TankCombatLoadout.Full(warden);
                        var colonialLoadout = TankCombatLoadout.Full(colonial);
                        var opponentRows =
                            new TankComparisonReportRow[variants.Count];

                        for (var variantIndex = 0;
                             variantIndex < variants.Count;
                             variantIndex++)
                        {
                            var variant = variants[variantIndex];
                            var stage = new SimpleSimulationStage
                            {
                                Name = variant.Name,
                                FirstTank = warden,
                                FirstWeaponName =
                                    warden.InstalledWeapons
                                        .FirstOrDefault()?.Name,
                                FirstAmmunition =
                                    warden.InstalledWeapons
                                        .FirstOrDefault()?
                                        .CompatibleAmmunition[0],
                                SecondTank = colonial,
                                SecondWeaponName =
                                    colonial.InstalledWeapons
                                        .FirstOrDefault()?.Name,
                                SecondAmmunition =
                                    colonial.InstalledWeapons
                                        .FirstOrDefault()?
                                        .CompatibleAmmunition[0],
                                UseAllTankWeapons = true,
                                FirstArmouredCombatAmmunitionOnly =
                                    restrictOpponentAmmunition &&
                                    warden.Faction != subject.Faction,
                                SecondArmouredCombatAmmunitionOnly =
                                    restrictOpponentAmmunition &&
                                    colonial.Faction != subject.Faction,
                                CombatDistanceMetres = DistanceMetres,
                                FirstInitialHealthPercent = 100,
                                FirstInitialArmourPercent =
                                    variant.WardenArmourPercent,
                                SecondInitialHealthPercent = 100,
                                SecondInitialArmourPercent =
                                    variant.ColonialArmourPercent,
                                AngleBonusRangePercent = new DoubleRange(
                                    0,
                                    AngleMaximumPercent),
                                GrantLongerRangeOpeningShot = GrantOpeningShot,
                                Iterations = SelectedIterations,
                                RandomSeed =
                                    26_072_500 +
                                    opponentIndex * 100 +
                                    variantIndex,
                                TickSeconds = 1,
                                MaximumDuelDurationSeconds = 300
                            };

                            opponentRows[variantIndex] =
                                new TankComparisonReportRow(
                                    variant,
                                    wardenLoadout,
                                    colonialLoadout,
                                    BatchSimulationRunner.Run(stage));
                        }

                        rowsByOpponent[opponentIndex] = opponentRows;
                    });

                return (IReadOnlyList<TankComparisonReportRow>)rowsByOpponent
                    .SelectMany(item => item)
                    .ToArray();
            });

            _massReportRows = rows;
            PopulateMassResults(rows, subject.Faction);
            _massLastDurationSeconds =
                (DateTime.UtcNow - startedAt).TotalSeconds;
            MassLastDurationText =
                $"{_massLastDurationSeconds:0.0}" +
                LocalizationService.Get("SecondsSuffix");
            StatusText = LocalizationService.Format(
                "StatusCompleted",
                totalBattles);
            NotifyMassResultState();
        }
        finally
        {
            IsBusy = false;
            OnPropertyChanged(nameof(CanExport));
            OnPropertyChanged(nameof(CanExportMass));
        }
    }

    public void Export(string path)
    {
        if (_reportRows.Count == 0)
        {
            throw new InvalidOperationException(
                LocalizationService.Get("ErrorRunBeforeExport"));
        }

        TankComparisonCsvWriter.Write(path, LocalizedReportRows());
        StatusText = LocalizationService.Format("StatusCsvSaved", path);
    }

    public void ExportMass(string path)
    {
        if (_massReportRows.Count == 0)
        {
            throw new InvalidOperationException(
                LocalizationService.Get("ErrorRunBeforeExport"));
        }

        TankComparisonCsvWriter.Write(
            path,
            LocalizedReportRows(_massReportRows));
        StatusText = LocalizationService.Format("StatusCsvSaved", path);
    }

    public void SaveSettings() => PersistSettings();

    private IReadOnlyList<ArmourComparisonVariant> CreateVariants() =>
        ArmourScenarios
            .Select(scenario => new ArmourComparisonVariant(
                scenario.Name,
                scenario.WardenArmourPercent,
                scenario.ColonialArmourPercent))
            .ToArray();

    private static IArmouredCombatVehicleProfile CreateCombatProfile(
        IArmouredCombatVehicleProfile source,
        IReadOnlyList<WeaponProfile> weapons)
    {
        IArmouredCombatVehicleProfile profile = source switch
        {
            TankProfile tank => tank with { Weapons = weapons },
            ArmouredFightingVehicleProfile vehicle => vehicle with
            {
                WeaponInstallations = vehicle.WeaponInstallations
                    .Where(installation =>
                        installation.InstalledWeapon is null ||
                        weapons.Contains(installation.InstalledWeapon))
                    .ToArray()
            },
            _ => throw new ArgumentException(
                $"Unsupported armoured vehicle profile: {source.GetType().Name}.",
                nameof(source))
        };
        profile.Validate();
        return profile;
    }

    private void ReplaceWeapons(
        ObservableCollection<WeaponSelectionViewModel> destination,
        IArmouredCombatVehicleProfile? vehicle)
    {
        foreach (var existing in destination)
        {
            existing.PropertyChanged -= WeaponSelectionChanged;
        }

        destination.Clear();
        if (vehicle is null)
        {
            return;
        }

        foreach (var weapon in vehicle.InstalledWeapons)
        {
            var selection = new WeaponSelectionViewModel(weapon);
            selection.PropertyChanged += WeaponSelectionChanged;
            destination.Add(selection);
        }
    }

    private void WeaponSelectionChanged(
        object? sender,
        PropertyChangedEventArgs eventArgs)
    {
        if (eventArgs.PropertyName == nameof(WeaponSelectionViewModel.IsSelected))
        {
            NotifyRangeAdjustment();
            if (sender is WeaponSelectionViewModel weapon &&
                MassWeapons.Contains(weapon))
            {
                ClearMassResults();
            }
            else
            {
                ClearResults();
            }
        }
    }

    private void ScenarioSettingsChanged(
        object? sender,
        PropertyChangedEventArgs eventArgs)
    {
        if (eventArgs.PropertyName is
            nameof(ArmourScenarioViewModel.WardenArmourPercent) or
            nameof(ArmourScenarioViewModel.ColonialArmourPercent))
        {
            ClearResults();
            ClearMassResults();
            PersistSettings();
        }
    }

    private void PersistSettings()
    {
        var settings = new DesktopSettings(
            DesktopSettings.CurrentSchemaVersion,
            SelectedIterations,
            DistanceMetres,
            AngleMaximumPercent,
            GrantOpeningShot,
            ArmourScenarios.Select(item => item.ToSettings()).ToArray(),
            SelectedLanguage.Code,
            SelectedVehicleFilter.Code,
            SelectedResearchMode.Code,
            SelectedMassFaction.Code,
            SelectedMassVehicleFilter.Code,
            SelectedMassTank?.Name);

        try
        {
            _settingsStore.Save(settings);
        }
        catch (IOException exception)
        {
            StatusText = LocalizationService.Format(
                "StatusSettingsFailed",
                exception.Message);
        }
        catch (UnauthorizedAccessException exception)
        {
            StatusText = LocalizationService.Format(
                "StatusSettingsFailed",
                exception.Message);
        }
    }

    private void RefreshLocalization()
    {
        foreach (var scenario in ArmourScenarios)
        {
            scenario.RefreshLocalization();
        }

        foreach (var filter in MassVehicleFilters)
        {
            filter.RefreshLocalization();
        }

        foreach (var mode in ResearchModes)
        {
            mode.RefreshLocalization();
        }

        foreach (var faction in MassFactions)
        {
            faction.RefreshLocalization();
        }

        foreach (var weapon in WardenWeapons
                     .Concat(ColonialWeapons)
                     .Concat(MassWeapons))
        {
            weapon.RefreshLocalization();
        }

        OnPropertyChanged(nameof(WardenSummary));
        OnPropertyChanged(nameof(ColonialSummary));
        OnPropertyChanged(nameof(VehicleRosterSummary));
        OnPropertyChanged(nameof(MassTankSummary));
        OnPropertyChanged(nameof(MassOpponentCountText));
        OnPropertyChanged(nameof(MassOpponentAmmunitionText));
        NotifyRangeAdjustment();

        if (_reportRows.Count > 0)
        {
            var selectedIndex = Math.Max(0, Results.IndexOf(SelectedResult!));
            Results.Clear();
            foreach (var result in _reportRows.Select(
                         SimulationResultViewModel.From))
            {
                Results.Add(result);
            }

            SelectedResult = Results[Math.Min(selectedIndex, Results.Count - 1)];
            StatusText = LocalizationService.Format(
                "StatusCompleted",
                Results.Count * SelectedIterations);
        }

        if (_massReportRows.Count > 0 && SelectedMassTank is not null)
        {
            PopulateMassResults(
                _massReportRows,
                SelectedMassTank.Faction);
        }

        if (_reportRows.Count == 0 && _massReportRows.Count == 0)
        {
            StatusText = LocalizationService.Get("StatusLanguageChanged");
        }
        else if (IsMassComparisonMode && _massReportRows.Count > 0)
        {
            StatusText = LocalizationService.Format(
                "StatusCompleted",
                _massReportRows.Sum(row => row.Result.Stage.Iterations));
        }

        if (_lastDurationSeconds is not null)
        {
            LastDurationText =
                $"{_lastDurationSeconds:0.0}" +
                LocalizationService.Get("SecondsSuffix");
        }

        if (_massLastDurationSeconds is not null)
        {
            MassLastDurationText =
                $"{_massLastDurationSeconds:0.0}" +
                LocalizationService.Get("SecondsSuffix");
        }

        NotifyResultState();
        NotifyMassResultState();
    }

    private IReadOnlyList<TankComparisonReportRow> LocalizedReportRows() =>
        LocalizedReportRows(_reportRows);

    private static IReadOnlyList<TankComparisonReportRow> LocalizedReportRows(
        IReadOnlyList<TankComparisonReportRow> rows) =>
        rows
            .Select(row => row with
            {
                Variant = new ArmourComparisonVariant(
                    LocalizationService.FormatArmourScenario(
                        (int)row.Variant.WardenArmourPercent,
                        (int)row.Variant.ColonialArmourPercent),
                    row.Variant.WardenArmourPercent,
                    row.Variant.ColonialArmourPercent)
            })
            .ToArray();

    private void PopulateMassSubjectTanks(string? preferredTankName = null) =>
        PopulateMassSubjectVehicles(preferredTankName);

    private void PopulateMassSubjectVehicles(
        string? preferredVehicleName = null)
    {
        var previousName =
            preferredVehicleName ?? SelectedMassTank?.Name;
        var faction = SelectedMassFaction.Faction;
        var source = GetFactionVehicles(
            faction,
            includeAfvs: false);
        if (SelectedMassVehicleFilter.Code ==
            VehicleFilterCodes.ArmouredFightingVehicles)
        {
            source = source.Concat(
                GetFactionVehicles(faction, includeAfvs: true)
                    .Where(vehicle =>
                        vehicle is ArmouredFightingVehicleProfile));
        }

        ReplaceVehicleCollection(MassSubjectTanks, source);
        SelectedMassTank =
            MassSubjectTanks.FirstOrDefault(
                vehicle => vehicle.Name == previousName) ??
            MassSubjectTanks.FirstOrDefault();
        OnPropertyChanged(nameof(MassOpponentCountText));
    }

    private IReadOnlyList<IArmouredCombatVehicleProfile> GetMassOpponents()
    {
        var source = SelectedMassFaction.Faction == Faction.Warden
            ? TankCatalog.Colonials
                .Cast<IArmouredCombatVehicleProfile>()
                .Concat(ArmouredFightingVehicleCatalog.Colonials)
            : TankCatalog.Wardens
                .Cast<IArmouredCombatVehicleProfile>()
                .Concat(ArmouredFightingVehicleCatalog.Wardens);
        return source
            .Where(SelectedMassVehicleFilter.Matches)
            .ToArray();
    }

    private double GetDuelEngagementDistance() =>
        ResolveEngagementDistance(
            DistanceMetres,
            WardenWeapons
                .Where(item => item.IsSelected)
                .Select(item => item.Weapon),
            ColonialWeapons
                .Where(item => item.IsSelected)
                .Select(item => item.Weapon));

    private MassRangeAdjustment GetMassRangeAdjustment()
    {
        var opponents = GetMassOpponents();
        if (opponents.Count == 0)
        {
            return new MassRangeAdjustment(
                0,
                0,
                DistanceMetres,
                MaximumWeaponRange(MassWeapons
                    .Where(item => item.IsSelected)
                    .Select(item => item.Weapon)));
        }

        var subjectWeapons = MassWeapons
            .Where(item => item.IsSelected)
            .Select(item => item.Weapon)
            .ToArray();
        var subjectMaximumRange = MaximumWeaponRange(subjectWeapons);
        var affected = 0;
        var minimumDistance = DistanceMetres;

        foreach (var opponent in opponents)
        {
            var opponentWeapons = opponent.InstalledWeapons.Where(weapon =>
                MassOpponentsUseAllWeapons ||
                weapon.CompatibleAmmunition.Any(ammunition =>
                    ammunition.IsArmouredCombatAmmunition));
            var engagementDistance = ResolveEngagementDistance(
                DistanceMetres,
                subjectWeapons,
                opponentWeapons);
            if (engagementDistance >= DistanceMetres - 0.000000001)
            {
                continue;
            }

            affected++;
            minimumDistance = Math.Min(minimumDistance, engagementDistance);
        }

        return new MassRangeAdjustment(
            affected,
            opponents.Count,
            minimumDistance,
            subjectMaximumRange);
    }

    private static double ResolveEngagementDistance(
        double initialDistance,
        IEnumerable<WeaponProfile> firstWeapons,
        IEnumerable<WeaponProfile> secondWeapons)
    {
        var firstMaximumRange = MaximumWeaponRange(firstWeapons);
        var secondMaximumRange = MaximumWeaponRange(secondWeapons);
        var limitingRange = (firstMaximumRange, secondMaximumRange) switch
        {
            (not null, not null) =>
                Math.Min(firstMaximumRange.Value, secondMaximumRange.Value),
            (not null, null) => firstMaximumRange.Value,
            (null, not null) => secondMaximumRange.Value,
            _ => initialDistance
        };

        return Math.Min(initialDistance, limitingRange);
    }

    private static double? MaximumWeaponRange(
        IEnumerable<WeaponProfile> weapons)
    {
        var ranges = weapons
            .Select(weapon => weapon.MaximumRangeMetres)
            .ToArray();
        return ranges.Length == 0 ? null : ranges.Max();
    }

    private void NotifyRangeAdjustment()
    {
        OnPropertyChanged(nameof(HasDuelRangeAdjustment));
        OnPropertyChanged(nameof(DuelRangeAdjustmentText));
        OnPropertyChanged(nameof(HasMassRangeAdjustment));
        OnPropertyChanged(nameof(MassRangeAdjustmentText));
    }

    private sealed record MassRangeAdjustment(
        int AffectedOpponents,
        int TotalOpponents,
        double MinimumEngagementDistance,
        double? SubjectMaximumRange);

    private void PopulateMassResults(
        IReadOnlyList<TankComparisonReportRow> rows,
        Faction subjectFaction)
    {
        var grouped = rows
            .GroupBy(row => subjectFaction == Faction.Warden
                ? row.Colonial.Tank
                : row.Warden.Tank)
            .Select(group => new
            {
                Opponent = group.Key,
                Scenarios = group
                    .Select(row => MassScenarioResultViewModel.From(
                        row,
                        subjectFaction))
                    .ToArray()
            })
            .OrderByDescending(item =>
                item.Scenarios.Average(
                    scenario => scenario.SubjectWinPercent))
            .ThenBy(item => item.Opponent.Name)
            .ToArray();

        MassResults.Clear();
        for (var index = 0; index < grouped.Length; index++)
        {
            MassResults.Add(new MassOpponentResultViewModel(
                index + 1,
                grouped[index].Opponent,
                grouped[index].Scenarios));
        }

        NotifyMassResultState();
    }

    private void PopulateTankLists(bool preserveSelection = false)
    {
        var previousWardenName = SelectedWarden?.Name;
        var previousColonialName = SelectedColonial?.Name;

        ReplaceVehicleCollection(
            WardenTanks,
            GetFactionVehicles(Faction.Warden, includeAfvs: true)
                .Where(SelectedVehicleFilter.Matches));
        ReplaceVehicleCollection(
            ColonialTanks,
            GetFactionVehicles(Faction.Colonial, includeAfvs: true)
                .Where(SelectedVehicleFilter.Matches));

        if (preserveSelection)
        {
            SelectedWarden =
                WardenTanks.FirstOrDefault(
                    tank => tank.Name == previousWardenName) ??
                WardenTanks.FirstOrDefault();
            SelectedColonial =
                ColonialTanks.FirstOrDefault(
                    tank => tank.Name == previousColonialName) ??
                ColonialTanks.FirstOrDefault();
        }

        OnPropertyChanged(nameof(VehicleRosterSummary));
    }

    private static IEnumerable<IArmouredCombatVehicleProfile>
        GetFactionVehicles(
            Faction faction,
            bool includeAfvs)
    {
        IEnumerable<IArmouredCombatVehicleProfile> vehicles =
            faction == Faction.Warden
                ? TankCatalog.Wardens
                    .Cast<IArmouredCombatVehicleProfile>()
                : TankCatalog.Colonials
                    .Cast<IArmouredCombatVehicleProfile>();

        if (!includeAfvs)
        {
            return vehicles;
        }

        return vehicles.Concat(
            faction == Faction.Warden
                ? ArmouredFightingVehicleCatalog.Wardens
                : ArmouredFightingVehicleCatalog.Colonials);
    }

    private static void ReplaceVehicleCollection(
        ObservableCollection<IArmouredCombatVehicleProfile> destination,
        IEnumerable<IArmouredCombatVehicleProfile> source)
    {
        destination.Clear();
        foreach (var vehicle in source)
        {
            destination.Add(vehicle);
        }
    }

    private static string TankSummary(
        IArmouredCombatVehicleProfile? vehicle) =>
        vehicle is null
            ? LocalizationService.Get("TankNotSelected")
            : $"{vehicle.Durability.MaximumHealth:0} HP  ·  " +
              $"{vehicle.Durability.MaximumArmour:0} " +
              $"{LocalizationService.Get("Armour")}  ·  " +
              $"{vehicle.Durability.BasePenetrationChancePercent:0.#}–" +
              $"{vehicle.Durability.MaximumPenetrationChancePercent:0.#}% " +
              $"{LocalizationService.Get("PenetrationChance")}";

    private void ClearResults()
    {
        Results.Clear();
        SelectedResult = null;
        _reportRows = [];
        _lastDurationSeconds = null;
        LastDurationText = "—";
        NotifyResultState();
    }

    private void ClearMassResults()
    {
        MassResults.Clear();
        _massReportRows = [];
        _massLastDurationSeconds = null;
        MassLastDurationText = "—";
        NotifyMassResultState();
    }

    private void NotifyResultState()
    {
        OnPropertyChanged(nameof(HasResults));
        OnPropertyChanged(nameof(CanExport));
    }

    private void NotifyMassResultState()
    {
        OnPropertyChanged(nameof(HasMassResults));
        OnPropertyChanged(nameof(CanExportMass));
        OnPropertyChanged(nameof(MassHeaderTitle));
        OnPropertyChanged(nameof(MassAverageWinDisplay));
        OnPropertyChanged(nameof(MassTotalBattlesDisplay));
        OnPropertyChanged(nameof(MassOpponentResultCountDisplay));
    }

    public event PropertyChangedEventHandler? PropertyChanged;

    private bool SetField<T>(
        ref T field,
        T value,
        [CallerMemberName] string? propertyName = null)
    {
        if (EqualityComparer<T>.Default.Equals(field, value))
        {
            return false;
        }

        field = value;
        OnPropertyChanged(propertyName);
        return true;
    }

    private void OnPropertyChanged([CallerMemberName] string? propertyName = null) =>
        PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
}
