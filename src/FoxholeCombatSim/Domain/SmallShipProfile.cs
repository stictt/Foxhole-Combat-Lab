namespace FoxholeCombatSim.Domain;

public enum SmallShipClass
{
    Motorboat, InfantryBoat, LightBoat, Gunship, Gunboat, LightSubmarine,
    SiegeBoat, Barge, Freighter, LightFreighter, MineBoat, LandingShip
}

public sealed record SmallShipProfile(
    string Name,
    Faction? Faction,
    SmallShipClass Class,
    double MaximumHealth,
    double DisableThresholdPercent,
    DamageResistanceProfile Resistances,
    bool HasUnquantifiedTankArmour,
    Uri Source) : ICombatTargetProfile
{
    public ArmouredVehicleProfile? TankArmour => null;
}
