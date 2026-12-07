using System.Collections.ObjectModel;

namespace FoxholeCombatSim.Domain;

/// <summary>
/// The vehicle damage-resistance family used after a hit has connected.
/// This is independent from Tank Armour, which controls penetration chance
/// and may wear down over time.
/// </summary>
public enum VehicleResistanceType
{
    Unarmoured,
    LightArmour,
    HeavyArmour,
    Ship,
    ArmouredShip
}

/// <summary>
/// Defines how much damage a target receives from every resistible damage type.
/// A multiplier of 0.15 means that 15% of raw damage is received (85% resisted).
/// </summary>
public sealed class DamageResistanceProfile
{
    private readonly IReadOnlyDictionary<DamageType, double> _damageTakenMultipliers;

    public DamageResistanceProfile(
        VehicleResistanceType type,
        string name,
        IReadOnlyDictionary<DamageType, double> damageTakenMultipliers)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(name);
        ArgumentNullException.ThrowIfNull(damageTakenMultipliers);

        Type = type;
        Name = name;

        var copy = new Dictionary<DamageType, double>();
        foreach (var damageType in Enum.GetValues<DamageType>())
        {
            if (!damageTakenMultipliers.TryGetValue(damageType, out var multiplier))
            {
                throw new ArgumentException(
                    $"Resistance profile '{name}' has no value for {damageType}.",
                    nameof(damageTakenMultipliers));
            }

            if (multiplier is < 0 or > 1)
            {
                throw new ArgumentOutOfRangeException(
                    nameof(damageTakenMultipliers),
                    multiplier,
                    $"Damage taken multiplier for {damageType} must be between 0 and 1.");
            }

            copy.Add(damageType, multiplier);
        }

        if (damageTakenMultipliers.Keys.Any(key => !Enum.IsDefined(key)))
        {
            throw new ArgumentException(
                "Resistance profile contains an unknown damage type.",
                nameof(damageTakenMultipliers));
        }

        _damageTakenMultipliers =
            new ReadOnlyDictionary<DamageType, double>(copy);
    }

    public VehicleResistanceType Type { get; }

    public string Name { get; }

    public IReadOnlyDictionary<DamageType, double> DamageTakenMultipliers =>
        _damageTakenMultipliers;

    public double GetDamageTakenMultiplier(DamageType damageType) =>
        _damageTakenMultipliers[damageType];

    public double GetResistancePercent(DamageType damageType) =>
        100 * (1 - GetDamageTakenMultiplier(damageType));

    public double ApplyTo(double rawDamage, DamageType damageType)
    {
        ArgumentOutOfRangeException.ThrowIfNegative(rawDamage);
        return rawDamage * GetDamageTakenMultiplier(damageType);
    }
}
