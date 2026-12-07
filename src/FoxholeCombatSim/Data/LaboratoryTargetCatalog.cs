using FoxholeCombatSim.Domain;

namespace FoxholeCombatSim.Data;

public enum LaboratoryTargetCategory { Tanks, OtherVehicles, FieldWeapons, SmallShips }

public static class LaboratoryTargetCatalog
{
    private static readonly IReadOnlyDictionary<LaboratoryTargetCategory, IReadOnlyList<ICombatTargetProfile>> Targets =
        Enum.GetValues<LaboratoryTargetCategory>().ToDictionary(category => category, Build);

    public static IReadOnlyList<ICombatTargetProfile> Get(LaboratoryTargetCategory category) =>
        Targets.TryGetValue(category, out var targets)
            ? targets : throw new ArgumentOutOfRangeException(nameof(category));

    private static IReadOnlyList<ICombatTargetProfile> Build(LaboratoryTargetCategory category) =>
        (category switch
        {
            LaboratoryTargetCategory.Tanks => TankCatalog.All.Cast<ICombatTargetProfile>()
                .Concat(LandVehicleReferenceCatalog.All.Where(vehicle => vehicle.HasUnquantifiedTankArmour)),
            LaboratoryTargetCategory.OtherVehicles => ArmouredFightingVehicleCatalog.All.Cast<ICombatTargetProfile>()
                .Concat(LandVehicleReferenceCatalog.UnarmouredTargets),
            LaboratoryTargetCategory.FieldWeapons => FieldWeaponCatalog.All,
            LaboratoryTargetCategory.SmallShips => SmallShipCatalog.All,
            _ => throw new ArgumentOutOfRangeException(nameof(category))
        }).OrderBy(vehicle => vehicle.Name, StringComparer.Ordinal).ToArray();

    public static LaboratoryTargetCategory CategoryOf(ICombatTargetProfile target) => target switch
    {
        TankProfile or LandVehicleReference { HasUnquantifiedTankArmour: true } => LaboratoryTargetCategory.Tanks,
        FieldWeaponProfile => LaboratoryTargetCategory.FieldWeapons,
        SmallShipProfile => LaboratoryTargetCategory.SmallShips,
        _ => LaboratoryTargetCategory.OtherVehicles
    };
}
