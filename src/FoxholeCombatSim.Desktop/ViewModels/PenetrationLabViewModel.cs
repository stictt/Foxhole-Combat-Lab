using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Globalization;
using System.Runtime.CompilerServices;
using FoxholeCombatSim.Data;
using FoxholeCombatSim.Desktop.Data;
using FoxholeCombatSim.Desktop.Localization;
using FoxholeCombatSim.Domain;
using FoxholeCombatSim.Simulation;

namespace FoxholeCombatSim.Desktop.ViewModels;

public sealed class PenetrationLabViewModel : INotifyPropertyChanged
{
    private const string DirectAmmunitionMode = "ammunition";
    private const string AttackerTankMode = "tank";
    private const string FieldWeaponMode = "fieldWeapon";
    private const string AircraftMode = "aircraft";

    private LocalizedChoiceOption _selectedSourceMode = null!;
    private ICombatTargetProfile _selectedTargetTank = null!;
    private AmmoProfile _selectedAmmunition = null!;
    private IArmouredCombatVehicleProfile _selectedAttackerTank = null!;
    private LabWeaponOption? _selectedAttackerWeapon;
    private FieldWeaponProfile _selectedFieldWeapon = null!;
    private AircraftProfile _selectedAircraft = AircraftCatalog.All[0];
    private AircraftGroundAttack _selectedAircraftAttack = AircraftCatalog.All[0].GroundAttack;
    private IReadOnlyList<ICombatTargetProfile> _targetChoices = LaboratoryTargetCatalog.Get(LaboratoryTargetCategory.Tanks);
    private int _airPayloadSpent = 2;
    private double _airBlastOffset;
    private double _distanceMetres = 30;
    private double _attackBearingDegrees = 90;
    private double _targetArmourPercent = 100;
    private double _targetArmourHitPoints;
    private double _targetHealthPercent = 100;
    private bool _synchronizingArmour;

    public PenetrationLabViewModel()
    {
        SourceModes =
        [
            new LocalizedChoiceOption(
                DirectAmmunitionMode,
                "WikiLabSourceAmmunition"),
            new LocalizedChoiceOption(
                AttackerTankMode,
                "WikiLabSourceTank"),
            new LocalizedChoiceOption(
                FieldWeaponMode,
                "WikiLabSourceFieldWeapon"),
            new LocalizedChoiceOption(AircraftMode, "WikiLabSourceAircraft")
        ];
        _selectedSourceMode = SourceModes[0];

        TargetCategories = Enum.GetValues<LaboratoryTargetCategory>()
            .Select(category => new LocalizedChoiceOption(category.ToString(), $"WikiLabCategory{category}"))
            .ToArray();
        TargetTanks = Enum.GetValues<LaboratoryTargetCategory>().SelectMany(LaboratoryTargetCatalog.Get).ToArray();
        Ammunition = AmmunitionCatalog.All
            .Where(item => !AircraftCatalog.IsAircraftPayload(item))
            .OrderByDescending(item => item.IsArmouredCombatAmmunition)
            .ThenBy(item => item.Name, StringComparer.Ordinal)
            .ToArray();
        AttackerTanks = TankCatalog.All
            .Cast<IArmouredCombatVehicleProfile>()
            .Concat(ArmouredFightingVehicleCatalog.All)
            .Where(item => item.InstalledWeapons.Count > 0)
            .OrderBy(item => item.Faction)
            .ThenBy(item => item.Name, StringComparer.Ordinal)
            .ToArray();
        FieldWeapons = FieldWeaponCatalog.All
            .OrderBy(item => item.Faction)
            .ThenBy(item => item.Name, StringComparer.Ordinal)
            .ToArray();

        _selectedTargetTank = TargetTanks.Single(
            item => item is TankProfile tank &&
                    tank.CommonName == "Silverhand");
        _selectedAmmunition = AmmunitionCatalog.FortyMillimetre;
        _selectedAttackerTank = AttackerTanks.Single(
            item => item is TankProfile tank &&
                    tank.CommonName == "Spatha");
        _selectedFieldWeapon = FieldWeapons.Single(
            item => item.Name == "Balfour Rampart 68mm");
        _targetArmourHitPoints = TargetArmourMaximum;
        ReplaceAttackerWeapons();
        Recalculate();
    }

    public IReadOnlyList<LocalizedChoiceOption> SourceModes { get; }

    public IReadOnlyList<ICombatTargetProfile> TargetTanks { get; }
    public IReadOnlyList<LocalizedChoiceOption> TargetCategories { get; }
    public IReadOnlyList<ICombatTargetProfile> TargetChoices => _targetChoices;
    public LocalizedChoiceOption SelectedTargetCategory
    {
        get => TargetCategories.Single(option =>
            option.Code == LaboratoryTargetCatalog.CategoryOf(SelectedTargetTank).ToString());
        set
        {
            if (value is null || value == SelectedTargetCategory) return;
            SelectedTargetTank = LaboratoryTargetCatalog.Get(Enum.Parse<LaboratoryTargetCategory>(value.Code))[0];
        }
    }

    public IReadOnlyList<AmmoProfile> Ammunition { get; }

    public IReadOnlyList<IArmouredCombatVehicleProfile> AttackerTanks { get; }

    public IReadOnlyList<FieldWeaponProfile> FieldWeapons { get; }
    public IReadOnlyList<AircraftProfile> Aircraft => AircraftCatalog.All;

    public ObservableCollection<LabWeaponOption> AttackerWeaponOptions { get; } = [];

    public ObservableCollection<LabWeaponSummaryRow> AttackerWeaponRows { get; } = [];

    public LocalizedChoiceOption SelectedSourceMode
    {
        get => _selectedSourceMode;
        set
        {
            if (ReferenceEquals(_selectedSourceMode, value))
            {
                return;
            }

            _selectedSourceMode = value;
            OnPropertyChanged();
            OnPropertyChanged(nameof(IsDirectAmmunitionMode));
            OnPropertyChanged(nameof(IsAttackerTankMode));
            OnPropertyChanged(nameof(IsFieldWeaponMode));
            OnPropertyChanged(nameof(IsAircraftMode));
            OnPropertyChanged(nameof(IsGroundShotMode));
            OnPropertyChanged(nameof(IsAirBlastMode));
            OnPropertyChanged(nameof(IsAirDirectMode));
            OnPropertyChanged(nameof(ShowLaunchDistance));
            OnPropertyChanged(nameof(ShowGroundArmourEvolution));
            Recalculate();
        }
    }

    public bool IsDirectAmmunitionMode =>
        SelectedSourceMode.Code == DirectAmmunitionMode;

    public bool IsAttackerTankMode =>
        SelectedSourceMode.Code == AttackerTankMode;

    public bool IsFieldWeaponMode =>
        SelectedSourceMode.Code == FieldWeaponMode;

    public bool IsAircraftMode => SelectedSourceMode.Code == AircraftMode;

    public bool IsGroundShotMode => !IsAircraftMode;

    public bool ShowLaunchDistance => !IsAircraftMode || SelectedAircraftAttack.MaximumRangeMetres.HasValue;
    public bool IsAirBlastMode => IsAircraftMode && !SelectedAircraftAttack.IsDirectFire;
    public bool IsAirDirectMode => IsAircraftMode && SelectedAircraftAttack.IsDirectFire;

    public AircraftProfile SelectedAircraft
    {
        get => _selectedAircraft;
        set
        {
            if (value is null || ReferenceEquals(_selectedAircraft, value)) return;
            _selectedAircraft = value;
            OnPropertyChanged();
            OnPropertyChanged(nameof(AircraftAttackOptions));
            SelectedAircraftAttack = value.GroundAttack;
        }
    }

    public IReadOnlyList<AircraftGroundAttack> AircraftAttackOptions => SelectedAircraft.AttackOptions.ToArray();
    public AircraftGroundAttack SelectedAircraftAttack
    {
        get => _selectedAircraftAttack;
        set
        {
            if (value is null || ReferenceEquals(_selectedAircraftAttack, value)) return;
            _selectedAircraftAttack = value;
            _airPayloadSpent = value.PayloadCapacity;
            _airBlastOffset = Math.Min(_airBlastOffset, AirBlastSliderMaximum);
            OnPropertyChanged();
            OnPropertyChanged(nameof(AirPayloadChoices));
            OnPropertyChanged(nameof(AirPayloadSpent));
            OnPropertyChanged(nameof(ShowLaunchDistance));
            OnPropertyChanged(nameof(IsAirBlastMode));
            OnPropertyChanged(nameof(IsAirDirectMode));
            OnPropertyChanged(nameof(AirBlastSliderMaximum));
            OnPropertyChanged(nameof(AirBlastOffset));
            Recalculate();
        }
    }

    public IReadOnlyList<int> AirPayloadChoices =>
        Enumerable.Range(1, SelectedAircraftAttack.PayloadCapacity).ToArray();

    public int AirPayloadSpent
    {
        get => _airPayloadSpent;
        set
        {
            if (value < 1 || value > SelectedAircraftAttack.PayloadCapacity || value == _airPayloadSpent) return;
            _airPayloadSpent = value;
            OnPropertyChanged();
            Recalculate();
        }
    }

    public double AirBlastOffset
    {
        get => _airBlastOffset;
        set
        {
            if (value == _airBlastOffset) return;
            _airBlastOffset = Math.Clamp(value, 0, AirBlastSliderMaximum);
            OnPropertyChanged();
            Recalculate();
        }
    }

    public string AirBlastOffsetDisplay => Number(AirBlastOffset) + " m";
    public double AirBlastSliderMaximum => Math.Max(7, Math.Ceiling(SelectedAircraftAttack.MaximumBlastRadiusMetres) + 1);

    public double AirInnerBlastDiameter => SelectedAircraftAttack.IsDirectFire ? 0 :
        180 * SelectedAircraftAttack.FullDamageRadiusMetres / SelectedAircraftAttack.MaximumBlastRadiusMetres;
    public double AirInnerBlastLeft => 124 - AirInnerBlastDiameter / 2;
    public double AirInnerBlastTop => 117 - AirInnerBlastDiameter / 2;
    public double AirTargetLeft => SelectedAircraftAttack.IsDirectFire ? 118 :
        118 + 90 * Math.Min(1.46, AirBlastOffset / SelectedAircraftAttack.MaximumBlastRadiusMetres);
    public string AirBlastDamageDisplay { get; private set; } = string.Empty;

    public string AirStrikeSummary { get; private set; } = string.Empty;
    public string AirAttackAssumptions => LocalizationService.Get(
        IsAirDirectMode ? "WikiLabAircraftDirectAssumptions" : "WikiLabAircraftAssumptions");

    public ICombatTargetProfile SelectedTargetTank
    {
        get => _selectedTargetTank;
        set
        {
            if (value is null || ReferenceEquals(_selectedTargetTank, value))
            {
                return;
            }

            var oldCategory = LaboratoryTargetCatalog.CategoryOf(_selectedTargetTank);
            var newCategory = LaboratoryTargetCatalog.CategoryOf(value);
            _selectedTargetTank = value;
            if (oldCategory != newCategory)
            {
                _targetChoices = LaboratoryTargetCatalog.Get(newCategory);
                OnPropertyChanged(nameof(TargetChoices));
                OnPropertyChanged(nameof(SelectedTargetCategory));
            }
            _synchronizingArmour = true;
            _targetArmourHitPoints =
                TargetArmourMaximum *
                _targetArmourPercent /
                100;
            _synchronizingArmour = false;
            OnPropertyChanged();
            OnPropertyChanged(nameof(TargetArmourMaximum));
            OnPropertyChanged(nameof(TargetArmourHitPoints));
            OnPropertyChanged(nameof(HasTargetArmour));
            OnPropertyChanged(nameof(ShowGroundArmourEvolution));
            OnPropertyChanged(nameof(HasTargetSubsystems));
            Recalculate();
        }
    }

    public AmmoProfile SelectedAmmunition
    {
        get => _selectedAmmunition;
        set
        {
            if (ReferenceEquals(_selectedAmmunition, value))
            {
                return;
            }

            _selectedAmmunition = value;
            OnPropertyChanged();
            Recalculate();
        }
    }

    public IArmouredCombatVehicleProfile SelectedAttackerTank
    {
        get => _selectedAttackerTank;
        set
        {
            if (ReferenceEquals(_selectedAttackerTank, value))
            {
                return;
            }

            _selectedAttackerTank = value;
            OnPropertyChanged();
            ReplaceAttackerWeapons();
            Recalculate();
        }
    }

    public LabWeaponOption? SelectedAttackerWeapon
    {
        get => _selectedAttackerWeapon;
        set
        {
            if (ReferenceEquals(_selectedAttackerWeapon, value))
            {
                return;
            }

            _selectedAttackerWeapon = value;
            OnPropertyChanged();
            Recalculate();
        }
    }

    public FieldWeaponProfile SelectedFieldWeapon
    {
        get => _selectedFieldWeapon;
        set
        {
            if (ReferenceEquals(_selectedFieldWeapon, value))
            {
                return;
            }

            _selectedFieldWeapon = value;
            OnPropertyChanged();
            Recalculate();
        }
    }

    public double DistanceMetres
    {
        get => _distanceMetres;
        set
        {
            var normalized = Math.Clamp(value, 0, 500);
            if (Math.Abs(_distanceMetres - normalized) < 0.001)
            {
                return;
            }

            _distanceMetres = normalized;
            OnPropertyChanged();
            Recalculate();
        }
    }

    public double AttackBearingDegrees
    {
        get => _attackBearingDegrees;
        set
        {
            var normalized = AttackDirectionGeometry.Normalize(value);
            if (Math.Abs(_attackBearingDegrees - normalized) < 0.001)
            {
                return;
            }

            _attackBearingDegrees = normalized;
            OnPropertyChanged();
            Recalculate();
        }
    }

    public double TargetArmourPercent
    {
        get => _targetArmourPercent;
        set
        {
            var normalized = Math.Clamp(value, 0, 100);
            if (Math.Abs(_targetArmourPercent - normalized) < 0.001)
            {
                return;
            }

            _targetArmourPercent = normalized;
            OnPropertyChanged();

            if (!_synchronizingArmour)
            {
                _synchronizingArmour = true;
                _targetArmourHitPoints =
                    TargetArmourMaximum *
                    normalized /
                    100;
                OnPropertyChanged(nameof(TargetArmourHitPoints));
                _synchronizingArmour = false;
            }

            Recalculate();
        }
    }

    public double TargetArmourHitPoints
    {
        get => _targetArmourHitPoints;
        set
        {
            var normalized = Math.Clamp(value, 0, TargetArmourMaximum);
            if (Math.Abs(_targetArmourHitPoints - normalized) < 0.001)
            {
                return;
            }

            _targetArmourHitPoints = normalized;
            OnPropertyChanged();

            if (!_synchronizingArmour)
            {
                _synchronizingArmour = true;
                _targetArmourPercent =
                    TargetArmourMaximum <= 0
                        ? 0
                        : normalized / TargetArmourMaximum * 100;
                OnPropertyChanged(nameof(TargetArmourPercent));
                _synchronizingArmour = false;
            }

            Recalculate();
        }
    }

    public double TargetHealthPercent
    {
        get => _targetHealthPercent;
        set
        {
            var normalized = Math.Clamp(value, 1, 100);
            if (Math.Abs(_targetHealthPercent - normalized) < 0.001)
            {
                return;
            }

            _targetHealthPercent = normalized;
            OnPropertyChanged();
            Recalculate();
        }
    }

    public double TargetArmourMaximum =>
        SelectedTargetTank.TankArmour?.MaximumArmour ?? 0;

    public bool HasTargetArmour => SelectedTargetTank.HasTankArmour;

    public bool ShowGroundArmourEvolution => IsGroundShotMode && HasTargetArmour;

    public bool HasTargetSubsystems => SelectedTargetTank is IArmouredCombatVehicleProfile;

    public string TargetSummary { get; private set; } = string.Empty;

    public string SelectedAttackSummary { get; private set; } = string.Empty;

    public string CurrentDamageTypeIcon { get; private set; } = string.Empty;

    public string BearingDisplay { get; private set; } = string.Empty;

    public string HitZoneDisplay { get; private set; } = string.Empty;

    public string ImpactAngleDisplay { get; private set; } = string.Empty;

    public string DistanceDisplay { get; private set; } = string.Empty;

    public string ArmourPercentDisplay { get; private set; } = string.Empty;

    public string ArmourHitPointsDisplay { get; private set; } = string.Empty;

    public string HealthPercentDisplay { get; private set; } = string.Empty;

    public bool IsShotInWeaponRange { get; private set; }

    public double FinalPenetrationChancePercent { get; private set; }

    public string FinalPenetrationChanceDisplay { get; private set; } = string.Empty;

    public string ArmourBasedChanceDisplay { get; private set; } = string.Empty;

    public string RangeBonusDisplay { get; private set; } = string.Empty;

    public string AngleBonusDisplay { get; private set; } = string.Empty;

    public string ArmourInteractionDisplay { get; private set; } = string.Empty;

    public string RawDamageDisplay { get; private set; } = string.Empty;

    public string DamageAfterResistanceDisplay { get; private set; } = string.Empty;

    public string ResistanceDisplay { get; private set; } = string.Empty;

    public string ArmourWearDisplay { get; private set; } = string.Empty;

    public string ArmourAfterHitDisplay { get; private set; } = string.Empty;

    public string NextPenetrationChanceDisplay { get; private set; } = string.Empty;

    public string DisablePenetrationsDisplay { get; private set; } = string.Empty;

    public string DestroyPenetrationsDisplay { get; private set; } = string.Empty;

    public string DisableExpectedShotsDisplay { get; private set; } = string.Empty;

    public string DestroyExpectedShotsDisplay { get; private set; } = string.Empty;

    public string SustainedRateDisplay { get; private set; } = string.Empty;

    public string RawDamagePerMinuteDisplay { get; private set; } = string.Empty;

    public string ExpectedDamagePerMinuteDisplay { get; private set; } = string.Empty;

    public string ExpectedTimeToDisableDisplay { get; private set; } = string.Empty;

    public string ExpectedTimeToDestroyDisplay { get; private set; } = string.Empty;

    public string TrackCriticalChanceDisplay { get; private set; } = string.Empty;

    public string FuelCriticalChanceDisplay { get; private set; } = string.Empty;

    public string TurretCriticalChanceDisplay { get; private set; } = string.Empty;

    public string CriticalChanceNote { get; private set; } = string.Empty;

    public event PropertyChangedEventHandler? PropertyChanged;

    private void ReplaceAttackerWeapons()
    {
        AttackerWeaponOptions.Clear();
        AttackerWeaponRows.Clear();

        foreach (var weapon in SelectedAttackerTank.InstalledWeapons)
        {
            foreach (var ammunition in weapon.CompatibleAmmunition)
            {
                AttackerWeaponOptions.Add(new LabWeaponOption(
                    weapon,
                    ammunition));
            }

            AttackerWeaponRows.Add(new LabWeaponSummaryRow(
                weapon.Name,
                string.Join(
                    " / ",
                    weapon.CompatibleAmmunition.Select(item => item.Name)),
                Range(weapon),
                weapon.MagazineCapacity.ToString(CultureInfo.CurrentCulture),
                Seconds(weapon.FiringCycleSeconds),
                Seconds(weapon.ReloadSeconds),
                weapon.DedicatedAmmoCapacity?.ToString(
                    CultureInfo.CurrentCulture) ?? "—"));
        }

        _selectedAttackerWeapon =
            AttackerWeaponOptions.FirstOrDefault(item =>
                item.Ammunition.IsArmouredCombatAmmunition) ??
            AttackerWeaponOptions.FirstOrDefault();
        OnPropertyChanged(nameof(SelectedAttackerWeapon));
    }

    private void Recalculate()
    {
        var ammunition = CurrentAmmunition;
        CurrentDamageTypeIcon =
            DamageTypeIconCatalog.GetResourcePath(ammunition.DamageType);
        var weaponMultiplier = CurrentWeapon?.DamageMultiplier ?? 1;
        var target = SelectedTargetTank;
        var targetHealth =
            target.MaximumHealth *
            TargetHealthPercent /
            100;
        var state = new VehicleCombatState(
            targetHealth,
            TargetArmourHitPoints);
        var airAttack = IsAircraftMode ? SelectedAircraftAttack : null;
        var airStrike = airAttack is null ? null : AirStrikeCalculator.Calculate(
            airAttack, target, state, AirPayloadSpent, DistanceMetres, AirBlastOffset);
        var geometry = AttackDirectionGeometry.Calculate(
            AttackBearingDegrees);
        IsShotInWeaponRange =
            airStrike?.IsInRange ?? (CurrentWeapon is null ||
            (DistanceMetres >= CurrentWeapon.MinimumRangeMetres &&
             DistanceMetres <= CurrentWeapon.MaximumRangeMetres));
        var armour = target.TankArmour;
        var shot = new ShotContext(DistanceMetres, geometry.AngleBonusPercent);
        var checksArmour = armour is not null && ammunition.RequiresTankArmourPenetration;
        var unknownPenetration = target.HasUnquantifiedTankArmour && ammunition.RequiresTankArmourPenetration;
        var intactChance = unknownPenetration ? target.IntactArmourPenetrationChancePercent : null;
        var breakdown = checksArmour
            ? PenetrationCalculator.Calculate(armour!, state, ammunition, shot)
            : intactChance is { } known
                ? PenetrationCalculator.CalculateForIntactArmour(known, ammunition, shot)
                : new PenetrationBreakdown(0, 100, 100, 0, 0, 100);

        FinalPenetrationChancePercent = (unknownPenetration && intactChance is null) || !IsShotInWeaponRange || airStrike?.BlastDamageMultiplier == 0
            ? 0
            : breakdown.FinalChancePercent;
        var damageMinimum = airStrike?.DamageAfterResistancePerImpact ?? DamageCalculator.AfterResistance(
            ammunition.MinimumRawDamage * weaponMultiplier,
            ammunition,
            target.Resistances);
        var damageMaximum = airStrike?.DamageAfterResistancePerImpact ?? DamageCalculator.AfterResistance(
            ammunition.MaximumRawDamage * weaponMultiplier,
            ammunition,
            target.Resistances);
        var averageRawDamage =
            ammunition.AverageRawDamage *
            weaponMultiplier;
        var averageDamage =
            (damageMinimum + damageMaximum) /
            2;
        var hit = airStrike?.FirstImpact ?? ArmourWearCalculator.ApplyResolvedHit(
            target,
            state,
            ammunition,
            averageRawDamage,
            penetrated: true);
        var nextChance = checksArmour
            ? PenetrationCalculator.Calculate(armour!, hit.StateAfter, ammunition, shot)
                .FinalChancePercent
            : 100;
        var resistanceMultiplier = target.Resistances
            .GetDamageTakenMultiplier(ammunition.DamageType);

        var disablePenetrations = HitsToDisable(
            targetHealth,
            target.DisabledBelowHealth,
            averageDamage);
        var destroyPenetrations = HitsToDestroy(
            targetHealth,
            averageDamage);
        var effectiveness = CurrentWeapon is { } selected && !unknownPenetration
            ? WeaponEffectivenessCalculator.Calculate(target, state, selected, ammunition, shot)
            : null;
        var expectedShots = effectiveness is not null
            ? new ShotEstimate(effectiveness.ExpectedShotsToDisable, effectiveness.ExpectedShotsToDestroy)
            : IsGroundShotMode && IsShotInWeaponRange && !unknownPenetration
                ? WeaponEffectivenessCalculator.EstimateShots(target, state, ammunition, shot, weaponMultiplier)
                : null;

        TargetSummary = armour is not null
            ? LocalizationService.Format(
                "WikiLabTargetSummary",
                Number(target.MaximumHealth),
                Number(armour.MaximumArmour),
                Number(armour.BasePenetrationChancePercent),
                Number(armour.MaximumPenetrationChancePercent),
                Number(target.DisableThresholdPercent * 100),
                LocalizeResistanceType(target.ResistanceType))
            : LocalizationService.Format(
                "WikiLabUnarmouredTargetSummary",
                Number(target.MaximumHealth),
                Number(target.DisableThresholdPercent * 100),
                LocalizeResistanceType(target.ResistanceType));
        if (target.HasUnquantifiedTankArmour)
            TargetSummary += "\n" + LocalizationService.Get(target.IntactArmourPenetrationChancePercent is null
                ? "WikiLabShipArmourUnknown" : "WikiLabIntactArmourOnly");
        if (target is SmallShipProfile { Class: SmallShipClass.LightSubmarine })
            TargetSummary += "\n" + LocalizationService.Get("WikiLabSurfaceOnly");
        SelectedAttackSummary = CurrentWeapon is null
            ? LocalizationService.Format(
                "WikiLabAmmunitionSummary",
                ammunition.Name,
                LocalizeDamageType(ammunition.DamageType))
            : IsFieldWeaponMode
                ? LocalizationService.Format(
                    "WikiLabFieldWeaponSummary",
                    Number(SelectedFieldWeapon.MaximumHealth),
                    SelectedFieldWeapon.Resistances.Name,
                    Number(
                        SelectedFieldWeapon.DisableThresholdPercent *
                        100),
                    SelectedFieldWeapon.RequiresDeployment
                        ? LocalizationService.Get(
                            "WikiLabDeploymentRequired")
                        : string.Empty)
            : LocalizationService.Format(
                "WikiLabWeaponSummary",
                CurrentWeapon.Name,
                ammunition.Name,
                Range(CurrentWeapon),
                CurrentWeapon.MagazineCapacity);
        if (ammunition == AmmunitionCatalog.BoltOfZeus)
        {
            SelectedAttackSummary += "\n" + LocalizationService.Get("WikiLabBoltOfZeusNote");
        }
        else if (ammunition == AmmunitionCatalog.WhiteArrow)
        {
            SelectedAttackSummary += "\n" + LocalizationService.Get("WikiLabWhiteArrowNote");
        }
        AirStrikeSummary = string.Empty;
        if (airAttack is not null && airStrike is not null)
        {
            var range = airAttack.MaximumRangeMetres is { } maximum
                ? LocalizationService.Format("WikiLabEffectiveAndMaximumRange",
                    Number(airAttack.EffectiveRangeMetres ?? maximum), Number(maximum))
                : LocalizationService.Get("WikiLabAircraftNoRange");
            SelectedAttackSummary += "\n" + (airAttack.SingleImpactSample
                ? LocalizationService.Get("WikiLabAirSample")
                : airAttack.IsDirectFire
                ? LocalizationService.Format("WikiLabAirMagazine", airAttack.PayloadCapacity, range)
                : LocalizationService.Format("WikiLabAircraftPayload",
                    airAttack.PayloadCapacity, Number(airAttack.FullDamageRadiusMetres),
                    Number(airAttack.MaximumBlastRadiusMetres), range));
            AirStrikeSummary = LocalizationService.Format("WikiLabAirStrikeSummary",
                Number(targetHealth - airStrike.FinalState.Health), Number(airStrike.FinalState.Health),
                target.HasUnquantifiedTankArmour ? "—" : Number(state.Armour - airStrike.FinalState.Armour),
                airStrike.ImpactToDisable?.ToString(CultureInfo.CurrentCulture) ?? "—",
                airStrike.ImpactToDestroy?.ToString(CultureInfo.CurrentCulture) ?? "—");
            AirStrikeSummary += "\n" + LocalizationService.Format("WikiLabAirHitsRequired",
                airStrike.HitsRequiredToDisable?.ToString(CultureInfo.CurrentCulture) ?? "—",
                airStrike.HitsRequiredToDestroy?.ToString(CultureInfo.CurrentCulture) ?? "—");
            if (airAttack.ShotIntervalSeconds is { } interval)
                SelectedAttackSummary += "\n" + LocalizationService.Format("WikiLabAirInterval", Number(interval));
            if (airAttack.ReloadSeconds is { } reload)
                SelectedAttackSummary += "\n" + LocalizationService.Format("WikiLabAirReload", Number(reload));
            if (airStrike.TimeToDisableSeconds is not null || airStrike.TimeToDestroySeconds is not null)
                AirStrikeSummary += "\n" + LocalizationService.Format("WikiLabAirTiming",
                    airStrike.TimeToDisableSeconds is { } toDisable ? Duration(toDisable) : "—",
                    airStrike.TimeToDestroySeconds is { } toDestroy ? Duration(toDestroy) : "—");
            if (airAttack.NavalTargetsOnly)
                AirStrikeSummary += "\n" + LocalizationService.Get("WikiLabAirNavalOnly");
            if (airStrike.CanTarget && (!airStrike.IsInRange || airStrike.BlastDamageMultiplier == 0))
            {
                AirStrikeSummary += "\n" + LocalizationService.Get(
                    !airStrike.IsInRange ? "WikiLabOutOfWeaponRange" : "WikiLabOutsideBlast");
            }
            else if (airAttack.EffectiveRangeMetres is { } effective && DistanceMetres > effective)
            {
                AirStrikeSummary += "\n" + LocalizationService.Get("WikiLabAirBeyondEffectiveRange");
            }
        }
        AirBlastDamageDisplay = airStrike is null ? string.Empty
            : Number(airStrike.BlastDamageMultiplier * 100) + "%";
        BearingDisplay = LocalizationService.Format(
            "WikiLabDegrees",
            Number(AttackBearingDegrees));
        HitZoneDisplay = LocalizationService.Get(
            $"WikiLabZone{geometry.Zone}");
        ImpactAngleDisplay = geometry.Zone == AttackZone.Front
            ? LocalizationService.Get("WikiLabFrontNoAngle")
            : LocalizationService.Format(
                "WikiLabImpactAngle",
                Number(geometry.ImpactAngleDegrees));
        DistanceDisplay = LocalizationService.Format(
            "WikiLabMetres",
            Number(DistanceMetres));
        ArmourPercentDisplay =
            $"{Number(TargetArmourPercent)}%";
        ArmourHitPointsDisplay = LocalizationService.Format(
            "WikiLabArmourHitPoints",
            Number(TargetArmourHitPoints),
            Number(TargetArmourMaximum));
        HealthPercentDisplay =
            $"{Number(TargetHealthPercent)}%";
        FinalPenetrationChanceDisplay = unknownPenetration && intactChance is null
            ? "—" : $"{Number(FinalPenetrationChancePercent)}%";
        ArmourBasedChanceDisplay =
            $"{Number(breakdown.ArmourBasedChancePercent)}%";
        RangeBonusDisplay =
            $"+{Number(breakdown.RangeBonusPercent)}";
        AngleBonusDisplay =
            $"+{Number(breakdown.AngleBonusPercent)}";
        ArmourInteractionDisplay = !IsShotInWeaponRange
            ? LocalizationService.Get("WikiLabOutOfWeaponRange")
            : unknownPenetration ? LocalizationService.Get(intactChance is null
                ? "WikiLabShipArmourUnknown" : "WikiLabIntactArmourOnly")
            : airStrike?.BlastDamageMultiplier == 0
                ? LocalizationService.Get("WikiLabOutsideBlast")
            : target.HasUnquantifiedTankArmour
                ? LocalizationService.Get("WikiArmourBypasses")
            : !HasTargetArmour
                ? LocalizationService.Get("WikiLabNoTankArmour")
                : checksArmour
                    ? LocalizationService.Get("WikiArmourCanDeflect")
                    : LocalizationService.Get("WikiArmourBypasses");
        RawDamageDisplay = airStrike is not null ? Number(airStrike.RawDamagePerImpact) : Damage(
            ammunition.MinimumRawDamage * weaponMultiplier,
            ammunition.MaximumRawDamage * weaponMultiplier);
        DamageAfterResistanceDisplay = Damage(
            damageMinimum,
            damageMaximum);
        ResistanceDisplay =
            $"{Number(resistanceMultiplier * 100)}%";
        ArmourWearDisplay =
            Number(hit.ArmourDamageApplied);
        ArmourAfterHitDisplay = armour is null
            ? "—"
            : LocalizationService.Format(
                "WikiLabArmourAfterHit",
                Number(hit.StateAfter.Armour),
                Number(hit.StateAfter.Armour / armour.MaximumArmour * 100));
        NextPenetrationChanceDisplay =
            $"{Number(nextChance)}%";
        DisablePenetrationsDisplay = HitCount(disablePenetrations);
        DestroyPenetrationsDisplay = HitCount(destroyPenetrations);
        DisableExpectedShotsDisplay = FormatExpectedShots(expectedShots?.ToDisable);
        DestroyExpectedShotsDisplay = FormatExpectedShots(expectedShots?.ToDestroy);

        if (effectiveness is null)
        {
            SustainedRateDisplay = "—";
            RawDamagePerMinuteDisplay = "—";
            ExpectedDamagePerMinuteDisplay = "—";
            ExpectedTimeToDisableDisplay = "—";
            ExpectedTimeToDestroyDisplay = "—";
        }
        else
        {
            SustainedRateDisplay = LocalizationService.Format(
                "WikiLabRoundsPerMinute",
                Number(effectiveness.SustainedRoundsPerMinute));
            RawDamagePerMinuteDisplay = Number(
                effectiveness.RawDamagePerMinute);
            ExpectedDamagePerMinuteDisplay = Number(
                effectiveness.ExpectedDamagePerMinute);
            ExpectedTimeToDisableDisplay = Duration(
                effectiveness.ExpectedTimeToDisableSeconds);
            ExpectedTimeToDestroyDisplay = Duration(
                effectiveness.ExpectedTimeToDestroySeconds);
        }

        TrackCriticalChanceDisplay = CriticalChance(
            VehicleSubsystem.Tracks,
            VehicleSubsystemTargets.Tracks,
            ammunition);
        FuelCriticalChanceDisplay = CriticalChance(
            VehicleSubsystem.FuelTank,
            VehicleSubsystemTargets.FuelTank,
            ammunition);
        TurretCriticalChanceDisplay = CriticalChance(
            VehicleSubsystem.TurretOrCannon,
            VehicleSubsystemTargets.TurretOrCannon,
            ammunition);
        CriticalChanceNote = airAttack is { HasVerifiedSubsystemChances: false }
            ? LocalizationService.Get("WikiLabAircraftUnknownCritical")
            : ammunition.CanDisableSubsystems
            ? LocalizationService.Get("WikiLabCriticalConditional")
            : LocalizationService.Get("WikiLabCriticalUnavailable");

        NotifyCalculatedProperties();
    }

    private AmmoProfile CurrentAmmunition =>
        IsAircraftMode ? SelectedAircraftAttack.Ammunition
        : IsDirectAmmunitionMode
            ? SelectedAmmunition
            : IsFieldWeaponMode
                ? SelectedFieldWeapon.Weapon.CompatibleAmmunition[0]
                : SelectedAttackerWeapon?.Ammunition ?? SelectedAmmunition;

    private WeaponProfile? CurrentWeapon =>
        IsAttackerTankMode
            ? SelectedAttackerWeapon?.Weapon
            : IsFieldWeaponMode
                ? SelectedFieldWeapon.Weapon
                : null;

    private string CriticalChance(
        VehicleSubsystem subsystem,
        VehicleSubsystemTargets targetFlag,
        AmmoProfile ammunition)
    {
        if (IsAircraftMode && !SelectedAircraftAttack.HasVerifiedSubsystemChances)
        {
            return "—";
        }
        if (IsAircraftMode && FinalPenetrationChancePercent == 0)
        {
            return "0%";
        }

        if (!ammunition.CanDisableSubsystems ||
            (ammunition.DisableableSubsystems & targetFlag) == 0 ||
            SelectedTargetTank is not IArmouredCombatVehicleProfile armouredTarget ||
            !armouredTarget.SubsystemDisableChances.TryGetValue(
                subsystem,
                out var baseChance))
        {
            return "0%";
        }

        return $"{Number(Math.Clamp(
            baseChance *
            ammunition.GetSubsystemDisableChanceMultiplier(subsystem) *
            100,
            0,
            100))}%";
    }

    private static int? HitsToDestroy(double health, double damage)
    {
        if (damage <= 0)
        {
            return null;
        }

        return Math.Max(0, (int)Math.Ceiling(health / damage));
    }

    private static int? HitsToDisable(
        double health,
        double disabledBelowHealth,
        double damage)
    {
        if (health < disabledBelowHealth)
        {
            return 0;
        }

        if (damage <= 0)
        {
            return null;
        }

        var difference = health - disabledBelowHealth;
        return Math.Max(1, (int)Math.Floor(difference / damage) + 1);
    }

    private static string HitCount(int? hits) =>
        hits?.ToString(CultureInfo.CurrentCulture) ?? "∞";

    private static string FormatExpectedShots(double? shots) => shots switch
    {
        null => "—",
        double.PositiveInfinity => "∞",
        double count => Number(count)
    };

    private static string Damage(double minimum, double maximum) =>
        Math.Abs(minimum - maximum) < 0.001
            ? Number(minimum)
            : $"{Number(minimum)}–{Number(maximum)}";

    private static string Range(WeaponProfile weapon)
    {
        if (weapon.EffectiveRangeMetres < weapon.MaximumRangeMetres)
        {
            return LocalizationService.Format(
                "WikiLabEffectiveAndMaximumRange",
                Number(weapon.EffectiveRangeMetres),
                Number(weapon.MaximumRangeMetres));
        }

        return weapon.MinimumRangeMetres > 0
            ? LocalizationService.Format(
                "WikiLabRangeBand",
                Number(weapon.MinimumRangeMetres),
                Number(weapon.MaximumRangeMetres))
            : LocalizationService.Format(
                "WikiLabRangeMaximum",
                Number(weapon.MaximumRangeMetres));
    }

    private static string Seconds(double value) =>
        LocalizationService.Format(
            "WikiLabSeconds",
            Number(value));

    private static string Duration(double seconds)
    {
        if (double.IsPositiveInfinity(seconds) ||
            double.IsNaN(seconds))
        {
            return "∞";
        }

        if (seconds < 60)
        {
            return Seconds(seconds);
        }

        var wholeMinutes = (int)(seconds / 60);
        var remainingSeconds = seconds - wholeMinutes * 60;
        return LocalizationService.Format(
            "WikiLabTimeMinutes",
            wholeMinutes,
            Number(remainingSeconds));
    }

    private static string LocalizeDamageType(DamageType damageType) =>
        LocalizationService.Get($"WikiDamageType{damageType}");

    private static string LocalizeResistanceType(
        VehicleResistanceType resistanceType) =>
        LocalizationService.Get($"VehicleResistanceType{resistanceType}");

    private static string Number(double value) =>
        value.ToString("0.##", CultureInfo.CurrentCulture);

    private void NotifyCalculatedProperties()
    {
        OnPropertyChanged(nameof(TargetSummary));
        OnPropertyChanged(nameof(SelectedAttackSummary));
        OnPropertyChanged(nameof(AirBlastOffsetDisplay));
        OnPropertyChanged(nameof(AirInnerBlastDiameter));
        OnPropertyChanged(nameof(AirInnerBlastLeft));
        OnPropertyChanged(nameof(AirInnerBlastTop));
        OnPropertyChanged(nameof(AirTargetLeft));
        OnPropertyChanged(nameof(AirBlastDamageDisplay));
        OnPropertyChanged(nameof(AirStrikeSummary));
        OnPropertyChanged(nameof(AirAttackAssumptions));
        OnPropertyChanged(nameof(CurrentDamageTypeIcon));
        OnPropertyChanged(nameof(BearingDisplay));
        OnPropertyChanged(nameof(HitZoneDisplay));
        OnPropertyChanged(nameof(ImpactAngleDisplay));
        OnPropertyChanged(nameof(DistanceDisplay));
        OnPropertyChanged(nameof(ArmourPercentDisplay));
        OnPropertyChanged(nameof(ArmourHitPointsDisplay));
        OnPropertyChanged(nameof(HealthPercentDisplay));
        OnPropertyChanged(nameof(IsShotInWeaponRange));
        OnPropertyChanged(nameof(FinalPenetrationChancePercent));
        OnPropertyChanged(nameof(FinalPenetrationChanceDisplay));
        OnPropertyChanged(nameof(ArmourBasedChanceDisplay));
        OnPropertyChanged(nameof(RangeBonusDisplay));
        OnPropertyChanged(nameof(AngleBonusDisplay));
        OnPropertyChanged(nameof(ArmourInteractionDisplay));
        OnPropertyChanged(nameof(RawDamageDisplay));
        OnPropertyChanged(nameof(DamageAfterResistanceDisplay));
        OnPropertyChanged(nameof(ResistanceDisplay));
        OnPropertyChanged(nameof(ArmourWearDisplay));
        OnPropertyChanged(nameof(ArmourAfterHitDisplay));
        OnPropertyChanged(nameof(NextPenetrationChanceDisplay));
        OnPropertyChanged(nameof(DisablePenetrationsDisplay));
        OnPropertyChanged(nameof(DestroyPenetrationsDisplay));
        OnPropertyChanged(nameof(DisableExpectedShotsDisplay));
        OnPropertyChanged(nameof(DestroyExpectedShotsDisplay));
        OnPropertyChanged(nameof(SustainedRateDisplay));
        OnPropertyChanged(nameof(RawDamagePerMinuteDisplay));
        OnPropertyChanged(nameof(ExpectedDamagePerMinuteDisplay));
        OnPropertyChanged(nameof(ExpectedTimeToDisableDisplay));
        OnPropertyChanged(nameof(ExpectedTimeToDestroyDisplay));
        OnPropertyChanged(nameof(TrackCriticalChanceDisplay));
        OnPropertyChanged(nameof(FuelCriticalChanceDisplay));
        OnPropertyChanged(nameof(TurretCriticalChanceDisplay));
        OnPropertyChanged(nameof(CriticalChanceNote));
    }

    private void OnPropertyChanged(
        [CallerMemberName] string? propertyName = null) =>
        PropertyChanged?.Invoke(
            this,
            new PropertyChangedEventArgs(propertyName));
}

public enum AttackZone
{
    Front,
    RightSide,
    Rear,
    LeftSide
}

public sealed record AttackDirectionResult(
    double BearingDegrees,
    AttackZone Zone,
    double ImpactAngleDegrees,
    double AngleBonusPercent);

public static class AttackDirectionGeometry
{
    public static AttackDirectionResult Calculate(double bearingDegrees)
    {
        var bearing = Normalize(bearingDegrees);
        AttackZone zone;
        double faceCentre;

        if (bearing < 45 || bearing >= 315)
        {
            zone = AttackZone.Front;
            faceCentre = 0;
        }
        else if (bearing < 135)
        {
            zone = AttackZone.RightSide;
            faceCentre = 90;
        }
        else if (bearing < 225)
        {
            zone = AttackZone.Rear;
            faceCentre = 180;
        }
        else
        {
            zone = AttackZone.LeftSide;
            faceCentre = 270;
        }

        var difference = SmallestDifference(bearing, faceCentre);
        var impactAngle = Math.Clamp(90 - difference, 0, 90);
        var angleBonus = zone == AttackZone.Front
            ? 0
            : PenetrationCalculator.SideOrRearAngleBonus(impactAngle);

        return new AttackDirectionResult(
            bearing,
            zone,
            impactAngle,
            angleBonus);
    }

    public static double Normalize(double degrees)
    {
        var normalized = degrees % 360;
        return normalized < 0
            ? normalized + 360
            : normalized;
    }

    private static double SmallestDifference(double first, double second)
    {
        var difference = Math.Abs(first - second) % 360;
        return Math.Min(difference, 360 - difference);
    }
}

public sealed record LabWeaponOption(
    WeaponProfile Weapon,
    AmmoProfile Ammunition)
{
    public string DisplayName =>
        $"{Weapon.Name}  •  {Ammunition.Name}";
}

public sealed record LabWeaponSummaryRow(
    string Weapon,
    string Ammunition,
    string Range,
    string Magazine,
    string FiringCycle,
    string Reload,
    string Reserve);
