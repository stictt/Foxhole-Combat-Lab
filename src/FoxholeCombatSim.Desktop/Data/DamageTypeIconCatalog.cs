using FoxholeCombatSim.Domain;

namespace FoxholeCombatSim.Desktop.Data;

internal static class DamageTypeIconCatalog
{
    private static readonly string ResourceRoot =
        $"pack://application:,,,/{typeof(DamageTypeIconCatalog).Assembly.GetName().Name};component/Assets/";

    public static string GetResourcePath(DamageType damageType) =>
        ResourceRoot + "DamageTypes/" + (damageType switch
        {
            DamageType.AntiTankExplosive => "SubtypeATIcon.png",
            DamageType.AntiTankKinetic => "SubtypeAntiTank.png",
            DamageType.ArmourPiercing => "SubtypeAPIcon.png",
            DamageType.Demolition => "SubtypeLRAIcon.png",
            DamageType.Explosive => "SubtypeSEIcon.png",
            DamageType.Fire => "IconStatusFireState.png",
            DamageType.HeavyKinetic => "SubtypeHBIcon.png",
            DamageType.HighExplosive or DamageType.BombHighExplosive => "SubtypeHEIcon.png",
            DamageType.Incendiary => "SubtypeFireIcon.png",
            DamageType.IncendiaryHighExplosive => "SubtypeIHEIcon.png",
            DamageType.LightKinetic => "SubtypeSBIcon.png",
            DamageType.Shrapnel => "SubtypeSHIcon.png",
            _ => throw new ArgumentOutOfRangeException(
                nameof(damageType),
                damageType,
                "No wiki icon is registered for this damage type.")
        });

    public static string GetWardenFactionResourcePath() =>
        ResourceRoot + "Factions/LogoWarden64.png";
}
