using FoxholeCombatSim.Domain;

namespace FoxholeCombatSim.Simulation;

/// <summary>
/// State transition produced after the armour roll has already been resolved.
/// This object does not perform a random penetration roll.
/// </summary>
public sealed record ResolvedHitResult(
    bool Penetrated,
    bool DamageWasApplied,
    double RawDamage,
    double DamageAfterResistance,
    double HealthDamageApplied,
    double ArmourDamageApplied,
    VehicleCombatState StateBefore,
    VehicleCombatState StateAfter);
