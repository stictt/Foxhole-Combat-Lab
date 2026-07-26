using FoxholeCombatSim.Domain;

namespace FoxholeCombatSim.Simulation;

public static class DamageCalculator
{
    public static double AfterResistance(
        double rawDamage,
        AmmoProfile ammunition,
        DamageResistanceProfile resistance)
    {
        ArgumentOutOfRangeException.ThrowIfNegative(rawDamage);
        ammunition.Validate();
        ArgumentNullException.ThrowIfNull(resistance);

        var multiplier = resistance.GetDamageTakenMultiplier(
            ammunition.DamageType);

        // The armour resistance table defines 1% entries for small-arms
        // damage as a fixed one point of damage, rather than an arbitrary
        // fraction below (or above) one.
        if (rawDamage > 0 &&
            Math.Abs(multiplier - 0.01) < 0.000001 &&
            ammunition.DamageType is
                DamageType.LightKinetic or
                DamageType.HeavyKinetic or
                DamageType.Shrapnel)
        {
            return 1;
        }

        return rawDamage * multiplier;
    }

    public static DamageRange AfterResistance(
        AmmoProfile ammunition,
        DamageResistanceProfile resistance)
    {
        ammunition.Validate();
        ArgumentNullException.ThrowIfNull(resistance);

        return new DamageRange(
            Minimum: AfterResistance(
                ammunition.MinimumRawDamage,
                ammunition,
                resistance),
            Maximum: AfterResistance(
                ammunition.MaximumRawDamage,
                ammunition,
                resistance));
    }
}
