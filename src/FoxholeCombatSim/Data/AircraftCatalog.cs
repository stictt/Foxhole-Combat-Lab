using FoxholeCombatSim.Domain;

namespace FoxholeCombatSim.Data;

public static class AircraftCatalog
{
    public static IReadOnlyList<AircraftProfile> All { get; } =
    [
        new(
            "Mergo-4 “Myrmidon”", GameData.Version, Faction.Colonial, 5500,
            new Uri("https://foxhole.wiki.gg/wiki/Mergo-4_%E2%80%9CMyrmidon%E2%80%9D"),
            new AircraftGroundAttack(
                AmmunitionCatalog.ShrikeBomb, PayloadCapacity: 2,
                FullDamageRadiusMetres: 2, MaximumBlastRadiusMetres: 6,
                HasVerifiedSubsystemChances: true, ShotIntervalSeconds: 6),
            [DefensiveMachineGun(35, 50)]),
        new(
            "Tulka S2 Wyvern", GameData.Version, Faction.Warden, 5750,
            new Uri("https://foxhole.wiki.gg/wiki/Rocket-Armed_Aircraft"),
            new AircraftGroundAttack(
                AmmunitionCatalog.CloudToothRocket, PayloadCapacity: 12,
                FullDamageRadiusMetres: 0.5, MaximumBlastRadiusMetres: 2,
                EffectiveRangeMetres: 50, MaximumRangeMetres: 75, ShotIntervalSeconds: 0.5),
            [DefensiveMachineGun(50, 70)]),
        new(
            "Tulka I1.9 White Raven", GameData.Version, Faction.Warden, 5750,
            new Uri("https://foxhole.wiki.gg/wiki/White_Raven"),
            new AircraftGroundAttack(
                AmmunitionCatalog.TwentyMillimetre, PayloadCapacity: 50,
                FullDamageRadiusMetres: 0, MaximumBlastRadiusMetres: 0,
                EffectiveRangeMetres: 50, MaximumRangeMetres: 70,
                HasVerifiedSubsystemChances: true, MountName: "20mm Triple Machine Gun",
                DamageMultiplier: 1.25, ShotIntervalSeconds: 0.2, ReloadSeconds: 5)),
        new(
            "Daimon aK-5 “Harpy”", GameData.Version, Faction.Colonial, 6500,
            new Uri("https://foxhole.wiki.gg/wiki/Daimon_aK-5_%E2%80%9CHarpy%E2%80%9D"),
            new AircraftGroundAttack(AmmunitionCatalog.FourteenPointFiveMillimetre,
                PayloadCapacity: 1, FullDamageRadiusMetres: 0, MaximumBlastRadiusMetres: 0,
                HasVerifiedSubsystemChances: true, MountName: "Quad 14.5mm Anti Tank Rifles",
                DamageMultiplier: 1.25, SingleImpactSample: true),
            [new(AmmunitionCatalog.TwentyMillimetre, 1, 0, 0, MountName: "Twin 20mm Defensive Machine Guns",
                SingleImpactSample: true)]),
        HeavyBomber("V-1 Tzykalia", Faction.Colonial, "Tzykalia", hasForwardGun: true),
        HeavyBomber("Tulka P4 Welkinrive", Faction.Warden, "Welkinrive", hasForwardGun: false),
        new(
            "Daimon eO-1 “Siren”", GameData.Version, Faction.Colonial, 7000,
            new Uri("https://foxhole.wiki.gg/wiki/Siren"),
            new AircraftGroundAttack(AmmunitionCatalog.TentaTorpedo, 2, 6.5, 7.5,
                NavalTargetsOnly: true),
            [new(AmmunitionCatalog.TwelvePointSevenMillimetre, 1, 0, 0,
                MountName: "Rear 12.7mm Defensive Machine Gun", SingleImpactSample: true)])
    ];

    public static bool IsAircraftPayload(AmmoProfile ammunition) =>
        All.Any(aircraft => aircraft.AttackOptions.Any(attack =>
            !attack.IsDirectFire && attack.Ammunition == ammunition));

    private static AircraftGroundAttack DefensiveMachineGun(double effective, double maximum) =>
        new(AmmunitionCatalog.TwelvePointSevenMillimetre, PayloadCapacity: 75,
            FullDamageRadiusMetres: 0, MaximumBlastRadiusMetres: 0,
            EffectiveRangeMetres: effective, MaximumRangeMetres: maximum,
            HasVerifiedSubsystemChances: true, MountName: "Dual 12.7mm Defensive Machine Gun",
            ShotIntervalSeconds: 0.25, ReloadSeconds: 3.5);

    private static AircraftProfile HeavyBomber(string name, Faction faction, string wiki, bool hasForwardGun)
    {
        var gun = DefensiveMachineGun(35, 50);
        var mounts = new List<AircraftGroundAttack>
        {
            gun with { MountName = "12.7mm Defensive MG Turret" },
            gun with { MountName = "Rear 12.7mm Defensive Machine Gun" }
        };
        if (hasForwardGun)
            mounts.Add(gun with { MountName = "Forward 12.7mm Defensive Machine Gun" });
        return new(name, GameData.Version, faction, 10000, new Uri("https://foxhole.wiki.gg/wiki/" + wiki),
            new AircraftGroundAttack(AmmunitionCatalog.RaidbreakerBomb, 35, 7, 11.25), mounts.AsReadOnly());
    }
}
