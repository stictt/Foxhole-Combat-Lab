using System.Globalization;
using FoxholeCombatSim.Data;
using FoxholeCombatSim.Desktop.Data;
using FoxholeCombatSim.Desktop.Localization;
using FoxholeCombatSim.Domain;

namespace FoxholeCombatSim.Desktop.ViewModels;

public sealed class WikiReferenceViewModel
{
    public WikiReferenceViewModel()
    {
        Lab = new PenetrationLabViewModel();

        Ammunition = AmmunitionCatalog.All
            .OrderByDescending(item => item.IsArmouredCombatAmmunition)
            .ThenByDescending(item => item.RequiresTankArmourPenetration)
            .ThenBy(item => item.Name, StringComparer.Ordinal)
            .Select(CreateAmmunitionRow)
            .ToArray();

        Resistances = Enum.GetValues<DamageType>()
            .Select(CreateResistanceRow)
            .OrderBy(item => item.DamageType, StringComparer.CurrentCulture)
            .ToArray();

        Tanks = TankCatalog.All
            .Select(CreateTankRow)
            .Concat(
                ArmouredFightingVehicleCatalog.All.Select(
                    CreateArmouredFightingVehicleRow))
            .Concat(LandVehicleReferenceCatalog.All.Select(CreateReferenceOnlyVehicleRow))
            .OrderBy(item => item.Faction, StringComparer.CurrentCulture)
            .ThenBy(item => item.Class, StringComparer.CurrentCulture)
            .ThenBy(item => item.Name, StringComparer.Ordinal)
            .ToArray();

        Sources =
        [
            Source(
                "WikiSourceEnginesOfWar",
                "WikiSourceEnginesOfWarDescription",
                "https://www.foxholegame.com/post/update-68-dev-branch-released"),
            Source(
                "WikiSourceWhiteEmber",
                "WikiSourceWhiteEmberDescription",
                "https://foxhole.wiki.gg/wiki/White_Ember_Bomblet"),
            Source(
                "WikiSourceTankArmour",
                "WikiSourceTankArmourDescription",
                "https://foxhole.wiki.gg/wiki/Tank_Armour"),
            Source(
                "WikiSourcePenetration",
                "WikiSourcePenetrationDescription",
                "https://foxhole.wiki.gg/wiki/Vehicle_Penetration_Chance"),
            Source(
                "WikiSourceAmmunition",
                "WikiSourceAmmunitionDescription",
                "https://foxhole.wiki.gg/wiki/Ammunition"),
            Source(
                "WikiSourceDamageTypes",
                "WikiSourceDamageTypesDescription",
                "https://foxhole.wiki.gg/wiki/Damage_Types"),
            Source(
                "WikiSourceResistance",
                "WikiSourceResistanceDescription",
                "https://foxhole.wiki.gg/wiki/Damage_Resistance"),
            Source(
                "WikiSourceSubsystems",
                "WikiSourceSubsystemsDescription",
                "https://foxhole.wiki.gg/wiki/Vehicle_Subsystems"),
            Source(
                "WikiSourceHealth",
                "WikiSourceHealthDescription",
                "https://foxhole.wiki.gg/wiki/Vehicle_Health"),
            Source(
                "WikiSourceVehicles",
                "WikiSourceVehiclesDescription",
                "https://foxhole.wiki.gg/wiki/Land_Vehicles"),
            Source(
                "WikiSourceMountedWeapons",
                "WikiSourceMountedWeaponsDescription",
                "https://foxhole.wiki.gg/wiki/Mounted_Weapons"),
            Source(
                "WikiSourceTiers",
                "WikiSourceTiersDescription",
                "https://foxhole.wiki.gg/wiki/Vehicle_Tiers")
        ];
    }

    public IReadOnlyList<WikiAmmunitionRow> Ammunition { get; }

    public PenetrationLabViewModel Lab { get; }

    public IReadOnlyList<WikiResistanceRow> Resistances { get; }

    public IReadOnlyList<WikiTankRow> Tanks { get; }

    public IReadOnlyList<WikiSourceRow> Sources { get; }

    public string AuthorFactionIcon { get; } =
        DamageTypeIconCatalog.GetWardenFactionResourcePath();

    private static WikiAmmunitionRow CreateAmmunitionRow(AmmoProfile ammunition)
    {
        var rawDamage = ammunition.MinimumRawDamage == ammunition.MaximumRawDamage
            ? Number(ammunition.MinimumRawDamage)
            : $"{Number(ammunition.MinimumRawDamage)}–{Number(ammunition.MaximumRawDamage)}";
        var penetrationMultiplier = ammunition.RequiresTankArmourPenetration
            ? $"{Number(ammunition.PenetrationMultiplier)}×"
            : "—";
        var bonusStart = ammunition.ReceivesRangeBonus
            ? LocalizationService.Format(
                "WikiBelowMetres",
                Number(ammunition.RangeBonusStartMetres))
            : LocalizationService.Get("WikiNone");

        return new WikiAmmunitionRow(
            ammunition.Name,
            rawDamage,
            LocalizeDamageType(ammunition.DamageType),
            DamageTypeIconCatalog.GetResourcePath(ammunition.DamageType),
            penetrationMultiplier,
            bonusStart,
            YesNo(ammunition.ReceivesAngleBonus),
            ammunition.RequiresTankArmourPenetration
                ? LocalizationService.Get("WikiArmourCanDeflect")
                : LocalizationService.Get("WikiArmourBypasses"),
            YesNo(ammunition.DegradesTankArmour),
            YesNo(ammunition.CanDisableSubsystems),
            YesNo(ammunition.IsArmouredCombatAmmunition),
            AmmunitionWikiPage(ammunition));
    }

    private static WikiResistanceRow CreateResistanceRow(DamageType damageType)
    {
        return new WikiResistanceRow(
            LocalizeDamageType(damageType),
            DamageTypeIconCatalog.GetResourcePath(damageType),
            PercentReceived(ResistanceCatalog.Unarmoured, damageType),
            PercentReceived(ResistanceCatalog.LightArmour, damageType),
            PercentReceived(ResistanceCatalog.HeavyArmour, damageType),
            PercentReceived(ResistanceCatalog.Ship, damageType),
            PercentReceived(ResistanceCatalog.ArmouredShip, damageType),
            ResistanceCatalog.Unarmoured.GetDamageTakenMultiplier(damageType),
            ResistanceCatalog.LightArmour.GetDamageTakenMultiplier(damageType),
            ResistanceCatalog.HeavyArmour.GetDamageTakenMultiplier(damageType),
            ResistanceCatalog.Ship.GetDamageTakenMultiplier(damageType),
            ResistanceCatalog.ArmouredShip.GetDamageTakenMultiplier(damageType),
            DamageTypeWikiPage(damageType));
    }

    private static WikiTankRow CreateTankRow(TankProfile tank)
    {
        return CreateVehicleRow(
            tank.Name,
            tank.Faction,
            LocalizationService.Get($"TankClass{tank.Class}"),
            tank.Durability,
            tank.DisableThresholdPercent,
            tank.ResistanceType,
            tank.Weapons,
            WeaponDescription(tank.Weapons),
            tank.Source);
    }

    private static WikiTankRow CreateArmouredFightingVehicleRow(
        ArmouredFightingVehicleProfile vehicle)
    {
        var installations = vehicle.WeaponInstallations.Count == 0
            ? LocalizationService.Get("WikiNoArmament")
            : string.Join(
                "  •  ",
                vehicle.WeaponInstallations.Select(installation =>
                    installation.InstallationType ==
                    VehicleWeaponInstallationType.DetachableTripodMount
                        ? LocalizationService.Format(
                            "WikiDetachableTripodMount",
                            string.Join(
                                ", ",
                                installation.CompatibleMountedEquipment))
                        : WeaponDescription(
                            [installation.InstalledWeapon!])));

        return CreateVehicleRow(
            vehicle.Name,
            vehicle.Faction,
            LocalizationService.Get(
                $"ArmouredFightingVehicleClass{vehicle.Class}"),
            vehicle.Durability,
            vehicle.DisableThresholdPercent,
            vehicle.ResistanceType,
            vehicle.InstalledWeapons,
            installations,
            vehicle.Source);
    }

    private static WikiTankRow CreateReferenceOnlyVehicleRow(LandVehicleReference vehicle)
    {
        var weapons = vehicle.IsCombatDataIncomplete
            ? $"{vehicle.GroundWeapon}  •  {vehicle.AntiAircraftWeapon}  •  " +
              LocalizationService.Get("WikiVehicleCombatDataPending")
            : LocalizationService.Get("WikiNoArmament");

        return new WikiTankRow(
            vehicle.Name,
            vehicle.Faction is { } faction
                ? LocalizeFaction(faction)
                : LocalizationService.Get("WikiVehicleBothFactions"),
            LocalizationService.Get($"WikiVehicleReferenceClass{vehicle.Class}"),
            LocalizeResistanceType(vehicle.ResistanceType),
            "—",
            Number(vehicle.MaximumHealth),
            "—",
            "—",
            $"{Number(vehicle.DisableThresholdPercent * 100)}%",
            weapons,
            double.NaN,
            double.NaN,
            vehicle.MaximumHealth,
            double.NaN,
            double.NaN,
            vehicle.DisableThresholdPercent,
            vehicle.Source);
    }

    private static WikiTankRow CreateVehicleRow(
        string name,
        Faction faction,
        string className,
        ArmouredVehicleProfile durability,
        double disableThresholdPercent,
        VehicleResistanceType resistanceType,
        IReadOnlyList<WeaponProfile> weapons,
        string weaponDescription,
        Uri source)
    {
        var minimumWeaponRange = weapons.Count > 0
            ? weapons.Min(weapon => weapon.MaximumRangeMetres)
            : 0;
        var maximumWeaponRange = weapons.Count > 0
            ? weapons.Max(weapon => weapon.MaximumRangeMetres)
            : 0;
        var weaponRange = weapons.Count > 0
            ? string.Join(
                "  •  ",
                weapons.Select(weapon =>
                    weapon.MinimumRangeMetres > 0
                        ? $"{Number(weapon.MinimumRangeMetres)}–" +
                          $"{Number(weapon.MaximumRangeMetres)} m"
                        : $"{Number(weapon.MaximumRangeMetres)} m"))
            : LocalizationService.Get("WikiNone");

        return new WikiTankRow(
            name,
            LocalizeFaction(faction),
            className,
            LocalizeResistanceType(resistanceType),
            weaponRange,
            Number(durability.MaximumHealth),
            Number(durability.MaximumArmour),
            $"{Number(durability.BasePenetrationChancePercent)}–" +
            $"{Number(durability.MaximumPenetrationChancePercent)}%",
            $"{Number(disableThresholdPercent * 100)}%",
            weaponDescription,
            minimumWeaponRange,
            maximumWeaponRange,
            durability.MaximumHealth,
            durability.MaximumArmour,
            durability.BasePenetrationChancePercent * 1000 +
            durability.MaximumPenetrationChancePercent,
            disableThresholdPercent,
            source);
    }

    private static string WeaponDescription(
        IReadOnlyList<WeaponProfile> weapons) =>
        string.Join(
            "  •  ",
            weapons.Select(weapon =>
            {
                var ammunition = string.Join(
                    "/",
                    weapon.CompatibleAmmunition.Select(item => item.Name));
                return $"{weapon.Name} [{ammunition}]";
            }));

    private static WikiSourceRow Source(
        string titleKey,
        string descriptionKey,
        string uri) =>
        new(
            LocalizationService.Get(titleKey),
            LocalizationService.Get(descriptionKey),
            new Uri(uri));

    private static string LocalizeFaction(Faction faction) =>
        LocalizationService.Get(faction.ToString());

    private static string LocalizeDamageType(DamageType damageType) =>
        LocalizationService.Get($"WikiDamageType{damageType}");

    private static string LocalizeResistanceType(
        VehicleResistanceType resistanceType) =>
        LocalizationService.Get($"VehicleResistanceType{resistanceType}");

    private static string PercentReceived(
        DamageResistanceProfile profile,
        DamageType damageType) =>
        $"{Number(profile.GetDamageTakenMultiplier(damageType) * 100)}%";

    private static Uri WikiPage(string pageTitle)
    {
        var encodedTitle = Uri.EscapeDataString(
                pageTitle.Replace(' ', '_'))
            .Replace("%2F", "/", StringComparison.OrdinalIgnoreCase);
        return new Uri($"https://foxhole.wiki.gg/wiki/{encodedTitle}");
    }

    private static Uri AmmunitionWikiPage(AmmoProfile ammunition) =>
        WikiPage(ammunition.Name switch
        {
            "ARC/RPG" => "ARC⧸RPG",
            _ => ammunition.Name
        });

    private static Uri DamageTypeWikiPage(DamageType damageType) =>
        WikiPage(damageType switch
        {
            DamageType.AntiTankExplosive => "Anti-Tank_Explosive",
            DamageType.AntiTankKinetic => "Anti-Tank_Kinetic",
            DamageType.ArmourPiercing => "Armour_Piercing",
            DamageType.Demolition => "Demolition",
            DamageType.Explosive => "Explosive",
            DamageType.Fire => "Fire",
            DamageType.HeavyKinetic => "Heavy_Kinetic",
            DamageType.HighExplosive => "High_Explosive",
            DamageType.BombHighExplosive => "Bomb_High_Explosive",
            DamageType.Incendiary => "Incendiary",
            DamageType.IncendiaryHighExplosive =>
                "Incendiary_High_Explosive",
            DamageType.LightKinetic => "Light_Kinetic",
            DamageType.Shrapnel => "Shrapnel",
            _ => throw new ArgumentOutOfRangeException(
                nameof(damageType),
                damageType,
                "Unknown damage type.")
        });

    private static string YesNo(bool value) =>
        LocalizationService.Get(value ? "WikiYes" : "WikiNo");

    private static string Number(double value) =>
        value.ToString("0.##", CultureInfo.CurrentCulture);
}

public sealed record WikiAmmunitionRow(
    string Name,
    string RawDamage,
    string DamageType,
    string DamageTypeIcon,
    string PenetrationMultiplier,
    string RangeBonus,
    string AngleBonus,
    string TankArmourInteraction,
    string DegradesArmour,
    string CanDisableSubsystems,
    string MassOpponentAllowed,
    Uri WikiUri);

public sealed record WikiResistanceRow(
    string DamageType,
    string DamageTypeIcon,
    string UnarmouredDamageReceived,
    string LightArmourDamageReceived,
    string HeavyArmourDamageReceived,
    string ShipDamageReceived,
    string ArmouredShipDamageReceived,
    double UnarmouredSortValue,
    double LightArmourSortValue,
    double HeavyArmourSortValue,
    double ShipSortValue,
    double ArmouredShipSortValue,
    Uri WikiUri);

public sealed record WikiTankRow(
    string Name,
    string Faction,
    string Class,
    string Resistance,
    string WeaponRange,
    string Health,
    string Armour,
    string PenetrationChance,
    string DisableThreshold,
    string Weapons,
    double MinimumWeaponRangeSortValue,
    double MaximumWeaponRangeSortValue,
    double HealthSortValue,
    double ArmourSortValue,
    double PenetrationSortValue,
    double DisableThresholdSortValue,
    Uri WikiUri);

public sealed record WikiSourceRow(
    string Title,
    string Description,
    Uri Uri);
