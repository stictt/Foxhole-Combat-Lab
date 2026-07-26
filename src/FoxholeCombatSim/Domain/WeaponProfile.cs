namespace FoxholeCombatSim.Domain;

public enum DedicatedAmmoStorageUnit
{
    Rounds,
    Magazines
}

public sealed record WeaponProfile(
    string Name,
    IReadOnlyList<AmmoProfile> CompatibleAmmunition,
    double EffectiveRangeMetres,
    double MaximumRangeMetres,
    int MagazineCapacity,
    double ReloadSeconds,
    double FiringCycleSeconds,
    double? FireRateRoundsPerMinute = null,
    double? SalvoDurationSeconds = null,
    int? DedicatedAmmoCapacity = null,
    DedicatedAmmoStorageUnit DedicatedAmmoUnit = DedicatedAmmoStorageUnit.Rounds,
    bool ReloadIsPerRound = false,
    double DamageMultiplier = 1,
    double MinimumRangeMetres = 0)
{
    public void Validate()
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(Name);
        ArgumentNullException.ThrowIfNull(CompatibleAmmunition);
        ArgumentOutOfRangeException.ThrowIfNegative(EffectiveRangeMetres);
        ArgumentOutOfRangeException.ThrowIfNegative(MaximumRangeMetres);
        ArgumentOutOfRangeException.ThrowIfNegative(MinimumRangeMetres);
        ArgumentOutOfRangeException.ThrowIfNegativeOrZero(MagazineCapacity);
        ArgumentOutOfRangeException.ThrowIfNegative(ReloadSeconds);
        ArgumentOutOfRangeException.ThrowIfNegative(FiringCycleSeconds);
        ArgumentOutOfRangeException.ThrowIfNegativeOrZero(DamageMultiplier);

        if (CompatibleAmmunition.Count == 0)
        {
            throw new ArgumentException(
                "A weapon must support at least one ammunition type.",
                nameof(CompatibleAmmunition));
        }

        if (MaximumRangeMetres < EffectiveRangeMetres)
        {
            throw new ArgumentException(
                "Maximum range cannot be lower than effective range.");
        }

        if (MaximumRangeMetres < MinimumRangeMetres)
        {
            throw new ArgumentException(
                "Maximum range cannot be lower than minimum range.");
        }

        if (FireRateRoundsPerMinute is <= 0)
        {
            throw new ArgumentOutOfRangeException(nameof(FireRateRoundsPerMinute));
        }

        if (SalvoDurationSeconds is < 0)
        {
            throw new ArgumentOutOfRangeException(nameof(SalvoDurationSeconds));
        }

        if (DedicatedAmmoCapacity is <= 0)
        {
            throw new ArgumentOutOfRangeException(nameof(DedicatedAmmoCapacity));
        }

        foreach (var ammunition in CompatibleAmmunition)
        {
            ammunition.Validate();
        }
    }
}
