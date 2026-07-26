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
            .OrderBy(item => item.Faction)
            .ThenBy(item => item.Class)
            .ThenBy(item => item.Name, StringComparer.Ordinal)
            .Select(CreateTankRow)
            .ToArray();

        Sources =
        [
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
        var received = ResistanceCatalog.HeavyArmour
            .GetDamageTakenMultiplier(damageType);
        var receivedPercent = received * 100;
        var mitigationPercent = (1 - received) * 100;

        return new WikiResistanceRow(
            LocalizeDamageType(damageType),
            DamageTypeIconCatalog.GetResourcePath(damageType),
            $"{Number(receivedPercent)}%",
            $"{Number(mitigationPercent)}%",
            LocalizeResistanceUse(damageType),
            DamageTypeWikiPage(damageType));
    }

    private static WikiTankRow CreateTankRow(TankProfile tank)
    {
        var weapons = string.Join(
            "  •  ",
            tank.Weapons.Select(weapon =>
            {
                var ammunition = string.Join(
                    "/",
                    weapon.CompatibleAmmunition.Select(item => item.Name));
                return $"{weapon.Name} [{ammunition}]";
            }));
        var minimumWeaponRange = tank.Weapons.Min(
            weapon => weapon.MaximumRangeMetres);
        var maximumWeaponRange = tank.Weapons.Max(
            weapon => weapon.MaximumRangeMetres);
        var weaponRange = string.Join(
            "  •  ",
            tank.Weapons.Select(weapon =>
                weapon.MinimumRangeMetres > 0
                    ? $"{Number(weapon.MinimumRangeMetres)}–" +
                      $"{Number(weapon.MaximumRangeMetres)} m"
                    : $"{Number(weapon.MaximumRangeMetres)} m"));

        return new WikiTankRow(
            tank.Name,
            LocalizeFaction(tank.Faction),
            LocalizationService.Get($"TankClass{tank.Class}"),
            weaponRange,
            Number(tank.Durability.MaximumHealth),
            Number(tank.Durability.MaximumArmour),
            $"{Number(tank.Durability.BasePenetrationChancePercent)}–" +
            $"{Number(tank.Durability.MaximumPenetrationChancePercent)}%",
            $"{Number(tank.DisableThresholdPercent * 100)}%",
            weapons,
            minimumWeaponRange,
            maximumWeaponRange,
            tank.Durability.MaximumHealth,
            tank.Durability.MaximumArmour,
            tank.Durability.BasePenetrationChancePercent * 1000 +
            tank.Durability.MaximumPenetrationChancePercent,
            tank.DisableThresholdPercent,
            tank.Source);
    }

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

    private static string LocalizeResistanceUse(DamageType damageType) =>
        LocalizationService.Get($"WikiResistanceUse{damageType}");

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
    string DamageReceived,
    string DamageMitigated,
    string PracticalUse,
    Uri WikiUri);

public sealed record WikiTankRow(
    string Name,
    string Faction,
    string Class,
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
