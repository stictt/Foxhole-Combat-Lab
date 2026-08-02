using FoxholeCombatSim.Domain;
using FoxholeCombatSim.Simulation;

namespace FoxholeCombatSim.Web.Models;

public enum WebMode { Duel, Mass, Laboratory, Reference }

public enum VehicleRoster
{
    MainBattleTanks,
    BattleAndSuperTanks,
    ArmouredFightingVehicles,
    All
}

public sealed record ArmourScenario(
    int Number,
    int WardenArmourPercent,
    int ColonialArmourPercent);

public sealed record DuelScenarioResult(
    ArmourScenario Scenario,
    BatchSimulationResult Result);

public sealed record MassOpponentResult(
    IArmouredCombatVehicleProfile Opponent,
    IReadOnlyList<DuelScenarioResult> Scenarios,
    double AverageSubjectWinPercent);

public sealed record StoredWebSettings(
    string Language,
    WebMode Mode,
    VehicleRoster Roster,
    int Iterations,
    double Distance,
    double AngleBonus,
    bool OpeningShot,
    bool MassOpponentsUseAllWeapons,
    IReadOnlyList<ArmourScenario> Scenarios);

public enum AttackZone { Front, RightSide, Rear, LeftSide }

public sealed record AttackDirection(
    double BearingDegrees,
    AttackZone Zone,
    double ImpactAngleDegrees,
    double AngleBonusPercent);

public static class AttackDirectionGeometry
{
    public static AttackDirection Calculate(double degrees)
    {
        var bearing = ((degrees % 360) + 360) % 360;
        var (zone, centre) = bearing switch
        {
            < 45 or >= 315 => (AttackZone.Front, 0d),
            < 135 => (AttackZone.RightSide, 90d),
            < 225 => (AttackZone.Rear, 180d),
            _ => (AttackZone.LeftSide, 270d)
        };
        var difference = Math.Abs(bearing - centre) % 360;
        difference = Math.Min(difference, 360 - difference);
        var impact = Math.Clamp(90 - difference, 0, 90);
        var bonus = zone == AttackZone.Front || impact < 45
            ? 0
            : impact >= 75
                ? 40
                : 30 + (impact - 45) / 30 * 10;
        return new AttackDirection(bearing, zone, impact, bonus);
    }
}

public sealed record LabSourceOption(
    string Id,
    string Label,
    AmmoProfile Ammunition,
    WeaponProfile? Weapon,
    Faction? Faction,
    Uri? Source);
