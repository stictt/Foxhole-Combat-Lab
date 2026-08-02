using FoxholeCombatSim.Domain;

namespace FoxholeCombatSim.Data;

public static class ResistanceCatalog
{
    /// <summary>
    /// Foxhole "Unarmoured" resistance profile used by ordinary vehicles and
    /// other targets without an armour resistance class.
    /// </summary>
    public static DamageResistanceProfile Unarmoured { get; } = new(
        type: VehicleResistanceType.Unarmoured,
        name: "Unarmoured",
        damageTakenMultipliers: new Dictionary<DamageType, double>
        {
            [DamageType.AntiTankExplosive] = 0.75,
            [DamageType.AntiTankKinetic] = 0.50,
            [DamageType.ArmourPiercing] = 1.00,
            [DamageType.Demolition] = 1.00,
            [DamageType.Explosive] = 0.70,
            [DamageType.Fire] = 1.00,
            [DamageType.HeavyKinetic] = 0.60,
            [DamageType.HighExplosive] = 0.30,
            [DamageType.Incendiary] = 1.00,
            [DamageType.IncendiaryHighExplosive] = 0.30,
            [DamageType.LightKinetic] = 0.60,
            [DamageType.Shrapnel] = 0.15
        });

    /// <summary>
    /// Foxhole "Light Armour" / internal "Tier1Tank" resistance profile.
    /// It differs from Heavy Armour for Anti-Tank Kinetic, Heavy Kinetic,
    /// and Shrapnel damage.
    /// </summary>
    public static DamageResistanceProfile LightArmour { get; } = new(
        type: VehicleResistanceType.LightArmour,
        name: "Light Armour",
        damageTakenMultipliers: new Dictionary<DamageType, double>
        {
            [DamageType.AntiTankExplosive] = 1.00,
            [DamageType.AntiTankKinetic] = 0.65,
            [DamageType.ArmourPiercing] = 1.00,
            [DamageType.Demolition] = 0.30,
            [DamageType.Explosive] = 0.85,
            [DamageType.Fire] = 0.20,
            [DamageType.HeavyKinetic] = 0.15,
            [DamageType.HighExplosive] = 0.30,
            [DamageType.Incendiary] = 0.00,
            [DamageType.IncendiaryHighExplosive] = 0.30,
            [DamageType.LightKinetic] = 0.01,
            [DamageType.Shrapnel] = 0.15
        });

    /// <summary>
    /// Foxhole "Heavy Armour" / internal "Tier2Tank" resistance profile.
    /// Values are the fraction of raw damage received.
    /// </summary>
    public static DamageResistanceProfile HeavyArmour { get; } = new(
        type: VehicleResistanceType.HeavyArmour,
        name: "Heavy Armour",
        damageTakenMultipliers: new Dictionary<DamageType, double>
        {
            [DamageType.AntiTankExplosive] = 1.00,
            [DamageType.AntiTankKinetic] = 0.15,
            [DamageType.ArmourPiercing] = 1.00,
            [DamageType.Demolition] = 0.30,
            [DamageType.Explosive] = 0.85,
            [DamageType.Fire] = 0.01,
            [DamageType.HeavyKinetic] = 0.01,
            [DamageType.HighExplosive] = 0.30,
            [DamageType.Incendiary] = 0.00,
            [DamageType.IncendiaryHighExplosive] = 0.30,
            [DamageType.LightKinetic] = 0.01,
            [DamageType.Shrapnel] = 0.01
        });

    public static IReadOnlyList<DamageResistanceProfile> All { get; } =
    [
        Unarmoured,
        LightArmour,
        HeavyArmour
    ];

    public static DamageResistanceProfile Get(VehicleResistanceType type) =>
        type switch
        {
            VehicleResistanceType.Unarmoured => Unarmoured,
            VehicleResistanceType.LightArmour => LightArmour,
            VehicleResistanceType.HeavyArmour => HeavyArmour,
            _ => throw new ArgumentOutOfRangeException(
                nameof(type),
                type,
                "Unknown vehicle resistance type.")
        };
}
