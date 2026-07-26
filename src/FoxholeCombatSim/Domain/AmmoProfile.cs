namespace FoxholeCombatSim.Domain;

public sealed record AmmoProfile(
    string Name,
    DamageType DamageType,
    double MinimumRawDamage,
    double MaximumRawDamage,
    double PenetrationMultiplier,
    double RangeBonusStartMetres = 30,
    bool ReceivesRangeBonus = true,
    bool ReceivesAngleBonus = true,
    bool RequiresTankArmourPenetration = true,
    bool DegradesTankArmour = true,
    bool CanDisableSubsystems = false,
    double ArmourDamageMultiplier = 1,
    double SubsystemDisableChanceMultiplier = 1,
    VehicleSubsystemTargets DisableableSubsystems = VehicleSubsystemTargets.All,
    bool IsArmouredCombatAmmunition = false)
{
    public double AverageRawDamage => (MinimumRawDamage + MaximumRawDamage) / 2;

    public void Validate()
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(Name);
        ArgumentOutOfRangeException.ThrowIfNegative(MinimumRawDamage);
        ArgumentOutOfRangeException.ThrowIfNegative(MaximumRawDamage);
        ArgumentOutOfRangeException.ThrowIfNegativeOrZero(PenetrationMultiplier);
        ArgumentOutOfRangeException.ThrowIfNegative(RangeBonusStartMetres);
        ArgumentOutOfRangeException.ThrowIfNegative(ArmourDamageMultiplier);
        ArgumentOutOfRangeException.ThrowIfNegative(SubsystemDisableChanceMultiplier);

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
