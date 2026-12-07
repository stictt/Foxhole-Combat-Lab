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

public sealed record SimulationRunSettings(
    int Iterations, double Distance, double AngleMaximum, bool OpeningShot,
    IReadOnlyList<ArmourScenario> Scenarios, Faction? RestrictedFaction = null)
{
    public const int MaximumDistanceMetres = 250;

    public SimpleSimulationStage CreateStage(
        IArmouredCombatVehicleProfile warden, IArmouredCombatVehicleProfile colonial,
        ArmourScenario scenario, int seedOffset)
    {
        var firstWeapon = warden.InstalledWeapons.FirstOrDefault();
        var secondWeapon = colonial.InstalledWeapons.FirstOrDefault();
        return new SimpleSimulationStage
        {
            Name = $"Web #{scenario.Number}",
            FirstTank = warden,
            FirstWeaponName = firstWeapon?.Name,
            FirstAmmunition = firstWeapon?.CompatibleAmmunition[0],
            SecondTank = colonial,
            SecondWeaponName = secondWeapon?.Name,
            SecondAmmunition = secondWeapon?.CompatibleAmmunition[0],
            UseAllTankWeapons = true,
            FirstArmouredCombatAmmunitionOnly = RestrictedFaction == Faction.Warden,
            SecondArmouredCombatAmmunitionOnly = RestrictedFaction == Faction.Colonial,
            CombatDistanceMetres = Distance,
            FirstInitialArmourPercent = scenario.WardenArmourPercent,
            SecondInitialArmourPercent = scenario.ColonialArmourPercent,
            AngleBonusRangePercent = new DoubleRange(0, AngleMaximum),
            GrantLongerRangeOpeningShot = OpeningShot,
            Iterations = Iterations,
            RandomSeed = 26_072_026 + seedOffset,
            TickSeconds = 300,
            MaximumDuelDurationSeconds = 300
        };
    }
}

public sealed record DuelScenarioResult(
    ArmourScenario Scenario,
    BatchSimulationResult Result);

public sealed record MassOpponentResult(
    IArmouredCombatVehicleProfile Opponent,
    IReadOnlyList<DuelScenarioResult> Scenarios,
    Faction SubjectFaction)
{
    public double AverageSubjectWinPercent =>
        Scenarios.Average(row => SubjectWinPercent(row.Result));

    public double SubjectWinPercent(BatchSimulationResult result) =>
        SubjectFaction == Faction.Warden ? result.FirstWinPercent : result.SecondWinPercent;

    public double OpponentWinPercent(BatchSimulationResult result) =>
        SubjectFaction == Faction.Warden ? result.SecondWinPercent : result.FirstWinPercent;
}

public sealed record MassSimulationReport(
    IArmouredCombatVehicleProfile Subject,
    int RunsPerScenario,
    IReadOnlyList<MassOpponentResult> Opponents)
{
    public int TotalBattles => Opponents.Sum(item => item.Scenarios.Sum(row => row.Result.Stage.Iterations));
}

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
        var bonus = zone == AttackZone.Front
            ? 0
            : PenetrationCalculator.SideOrRearAngleBonus(impact);
        return new AttackDirection(bearing, zone, impact, bonus);
    }
}

public sealed record LabSourceOption(
    string Id,
    string Label,
    AmmoProfile Ammunition,
    WeaponProfile? Weapon,
    Faction? Faction,
    Uri? Source,
    AircraftGroundAttack? AirAttack = null);
