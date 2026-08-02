using FoxholeCombatSim.Domain;

namespace FoxholeCombatSim.Simulation;

public sealed record DuelParticipantSetup(
    string Id,
    IArmouredCombatVehicleProfile Tank,
    IReadOnlyList<DuelWeaponSetup> Weapons,
    double ApproachSpeedMetresPerSecond,
    VehicleCombatState InitialVehicleState)
{
    public static DuelParticipantSetup Standard(
        string id,
        IArmouredCombatVehicleProfile tank,
        string weaponName,
        AmmoProfile ammunition,
        double approachSpeedMetresPerSecond)
    {
        ArgumentNullException.ThrowIfNull(tank);

        var weapon = tank.InstalledWeapons.Single(
            item => item.Name == weaponName);
        return new DuelParticipantSetup(
            id,
            tank,
            [DuelWeaponSetup.FullyLoaded(weapon, ammunition)],
            approachSpeedMetresPerSecond,
            VehicleCombatState.Intact(tank.Durability));
    }

    public static DuelParticipantSetup StandardAllWeapons(
        string id,
        IArmouredCombatVehicleProfile tank,
        double approachSpeedMetresPerSecond)
    {
        ArgumentNullException.ThrowIfNull(tank);

        return new DuelParticipantSetup(
            id,
            tank,
            tank.InstalledWeapons
                .Select(weapon => DuelWeaponSetup.FullyLoaded(
                    weapon,
                    weapon.CompatibleAmmunition[0]))
                .ToArray(),
            approachSpeedMetresPerSecond,
            VehicleCombatState.Intact(tank.Durability));
    }

    public void Validate()
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(Id);
        ArgumentNullException.ThrowIfNull(Tank);
        ArgumentNullException.ThrowIfNull(Weapons);
        ArgumentOutOfRangeException.ThrowIfNegative(ApproachSpeedMetresPerSecond);

        Tank.Validate();

        if (Weapons.Select(item => item.Weapon).Distinct().Count() != Weapons.Count)
        {
            throw new ArgumentException(
                "A mounted weapon can only appear once in a participant loadout.",
                nameof(Weapons));
        }

        foreach (var weapon in Weapons)
        {
            weapon.Validate(Tank);
        }
    }
}
