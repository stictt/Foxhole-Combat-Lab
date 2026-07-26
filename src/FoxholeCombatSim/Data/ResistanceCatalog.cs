using FoxholeCombatSim.Domain;

namespace FoxholeCombatSim.Data;

public static class ResistanceCatalog
{
    /// <summary>
    /// Foxhole "Light Armour" / internal "Tier1Tank" resistance profile.
    /// It differs from Heavy Armour for Anti-Tank Kinetic, Heavy Kinetic,
    /// and Shrapnel damage.
    /// </summary>
    public static DamageResistanceProfile LightArmour { get; } = new(
        name: "Light Armour",
        damageTakenMultipliers: new Dictionary<DamageType, double>
        {
            [DamageType.AntiTankExplosive] = 1.00,
            [DamageType.AntiTankKinetic] = 0.65,
            [DamageType.ArmourPiercing] = 1.00,
            [DamageType.Demolition] = 0.30,
            [DamageType.Explosive] = 0.85,
            [DamageType.Fire] = 0.01,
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
}
