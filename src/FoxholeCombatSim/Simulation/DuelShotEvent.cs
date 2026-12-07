namespace FoxholeCombatSim.Simulation;

public sealed record DuelShotEvent(
    double TimeSeconds,
    string ShooterId,
    string TargetId,
    string WeaponName,
    string AmmunitionName,
    double DistanceMetres,
    double PenetrationChancePercent,
    double PenetrationRollPercent,
    bool Penetrated,
    double RawDamage,
    double HealthDamage,
    double ArmourDamage,
    double TargetHealthAfter,
    double TargetArmourAfter,
    double? FiredAtSeconds = null);
