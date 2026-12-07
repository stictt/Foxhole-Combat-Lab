using FoxholeCombatSim.Domain;
using static FoxholeCombatSim.Domain.SmallShipClass;
using static FoxholeCombatSim.Domain.VehicleResistanceType;

namespace FoxholeCombatSim.Data;

/// <summary>Scout, combat, logistics, engineering and landing vessels from Ships (not Large Ships).</summary>
public static class SmallShipCatalog
{
    public static IReadOnlyList<SmallShipProfile> All { get; } =
    [
        Create("BMS - Grouper", null, Motorboat, 200, 0.50, Unarmoured, false, "Motor_Boat"),
        Create("K-81e “Sombre”", Faction.Colonial, InfantryBoat, 1500, 0.50, Ship, true, "K-81e_“Sombre”"),
        Create("68A-4 Ronan Fathomer", Faction.Warden, InfantryBoat, 1750, 0.30, Ship, true, "68A-4_Ronan_Fathomer"),
        Create("Type F - “Abyss Trawler”", Faction.Colonial, LightBoat, 1950, 0.30, Ship, true, "Abyss_Trawler"),
        Create("Rinnspeir Reefward Patrol Boat", Faction.Warden, LightBoat, 1750, 0.30, Ship, true, "Reefward"),
        Create("Strider", Faction.Colonial, Gunship, 2300, 0.30, Ship, true, "Strider"),
        Create("Rinnspeir Ornitier-Class Gunship", Faction.Warden, Gunship, 2050, 0.30, Ship, true, "Ornitier"),
        Create("Type C - “Charon”", Faction.Colonial, Gunboat, 1850, 0.30, ArmouredShip, true, "Charon"),
        Create("74b-1 Ronan Gunship", Faction.Warden, Gunboat, 1650, 0.30, ArmouredShip, true, "Ronan_Gunship"),
        // The damage-to-disable table uses 950/1900 and 875/1750 respectively.
        Create("AF-e “Palaemon”", Faction.Colonial, LightSubmarine, 1900, 0.50, Ship, true, "Palaemon"),
        Create("Hodari", Faction.Warden, LightSubmarine, 1750, 0.50, Ship, true, "Hodari"),
        Create("Type B - “Lucian”", Faction.Colonial, SiegeBoat, 1800, 0.30, ArmouredShip, true, "Lucian"),
        Create("81f-f Ronan Blackguard", Faction.Warden, SiegeBoat, 2000, 0.30, ArmouredShip, true, "Blackguard"),
        Create("BMS - Aquatipper", null, Barge, 950, 0.50, Ship, false, "Aquatipper"),
        Create("BMS - Ironship", null, Freighter, 2600, 0.50, Ship, false, "BMS_-_Ironship"),
        Create("Das Krokodil by VAC", null, LightFreighter, 1500, 0.40, Ship, false, "Krokodil"),
        Create("Bellweather by VAC", null, MineBoat, 950, 0.50, Ship, false, "Bellweather"),
        Create("MacConmara Shorerunner", Faction.Warden, LandingShip, 2250, 0.50, Ship, false, "Shorerunner"),
        Create("Interceptor PA-12", Faction.Colonial, LandingShip, 2250, 0.50, Ship, false, "Interceptor_PA-12")
    ];

    private static SmallShipProfile Create(
        string name, Faction? faction, SmallShipClass @class,
        double health, double disable, VehicleResistanceType resistance, bool hasHiddenArmour, string wiki) =>
        new(name, faction, @class, health, disable, ResistanceCatalog.Get(resistance), hasHiddenArmour,
            new Uri("https://foxhole.wiki.gg/wiki/" + wiki));
}
