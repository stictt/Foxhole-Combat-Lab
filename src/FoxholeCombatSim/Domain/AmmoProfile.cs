namespace FoxholeCombatSim.Domain;

public sealed record AmmoProfile(
    string Name,
    DamageType DamageType,
    double MinimumRawDamage,
    double MaximumRawDamage,
    double PenetrationMultiplier,
    double RangeBonusStartMetres = 35,
    bool ReceivesRangeBonus = true,
    bool ReceivesAngleBonus = true,
    bool RequiresTankArmourPenetration = true,
    bool DegradesTankArmour = true,
    bool CanDisableSubsystems = false,
    double ArmourDamageMultiplier = 1,
    double SubsystemDisableChanceMultiplier = 1,
    VehicleSubsystemTargets DisableableSubsystems = VehicleSubsystemTargets.All,
    bool IsArmouredCombatAmmunition = false,
    double? TurretDisableChanceMultiplier = null,
    double ImpactDelaySeconds = 0)
{
    public double AverageRawDamage => (MinimumRawDamage + MaximumRawDamage) / 2;

    public double GetSubsystemDisableChanceMultiplier(VehicleSubsystem subsystem) =>
        subsystem == VehicleSubsystem.TurretOrCannon
            ? TurretDisableChanceMultiplier ?? SubsystemDisableChanceMultiplier
            : SubsystemDisableChanceMultiplier;

    public void Validate()
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(Name);
        ArgumentOutOfRangeException.ThrowIfNegative(MinimumRawDamage);
        ArgumentOutOfRangeException.ThrowIfNegative(MaximumRawDamage);
        ArgumentOutOfRangeException.ThrowIfNegativeOrZero(PenetrationMultiplier);
        ArgumentOutOfRangeException.ThrowIfNegative(RangeBonusStartMetres);
        ArgumentOutOfRangeException.ThrowIfNegative(ImpactDelaySeconds);
        ArgumentOutOfRangeException.ThrowIfNegative(ArmourDamageMultiplier);
        ArgumentOutOfRangeException.ThrowIfNegative(SubsystemDisableChanceMultiplier);
        if (TurretDisableChanceMultiplier is { } turretMultiplier)
        {
            ArgumentOutOfRangeException.ThrowIfNegative(
                turretMultiplier, nameof(TurretDisableChanceMultiplier));
        }

        if (MaximumRawDamage < MinimumRawDamage)
        {
            throw new ArgumentException(
                "Maximum raw damage cannot be lower than minimum raw damage.");
        }

        if ((DisableableSubsystems & ~VehicleSubsystemTargets.All) != 0)
        {
            throw new ArgumentOutOfRangeException(
                nameof(DisableableSubsystems),
                DisableableSubsystems,
                "Unknown vehicle subsystem target.");
        }
    }
}
