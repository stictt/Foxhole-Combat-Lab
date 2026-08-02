using FoxholeCombatSim.Domain;

namespace FoxholeCombatSim.Reporting;

public sealed record TankCombatLoadout(
    IArmouredCombatVehicleProfile Tank,
    WeaponProfile? Weapon,
    AmmoProfile? Ammunition)
{
    /// <summary>
    /// The first weapon in TankCatalog is the vehicle's primary anti-tank
    /// armament. Its first compatible ammunition is the normal combat load.
    /// </summary>
    public static TankCombatLoadout Primary(
        IArmouredCombatVehicleProfile tank)
    {
        ArgumentNullException.ThrowIfNull(tank);
        tank.Validate();

        var weapon = tank.InstalledWeapons.FirstOrDefault();
        return new TankCombatLoadout(
            tank,
            weapon,
            weapon?.CompatibleAmmunition[0]);
    }

    /// <summary>
    /// Creates the reporting loadout whose selected weapon is the primary
    /// armament, while the report runner enables every mounted weapon.
    /// </summary>
    public static TankCombatLoadout Full(
        IArmouredCombatVehicleProfile tank) =>
        Primary(tank);

    public string WeaponSummary =>
        Tank.InstalledWeapons.Count == 0
            ? "—"
            : string.Join(
                " + ",
                Tank.InstalledWeapons.Select(item => item.Name));

    public string AmmunitionSummary =>
        Tank.InstalledWeapons.Count == 0
            ? "—"
            : string.Join(
                " + ",
                Tank.InstalledWeapons.Select(
                    item => item.CompatibleAmmunition[0].Name));

    public void Validate()
    {
        ArgumentNullException.ThrowIfNull(Tank);
        Tank.Validate();

        if (Weapon is null || Ammunition is null)
        {
            if (Weapon is not null ||
                Ammunition is not null ||
                Tank.InstalledWeapons.Count > 0)
            {
                throw new ArgumentException(
                    $"Loadout for {Tank.Name} is incomplete.");
            }

            return;
        }

        Weapon.Validate();
        Ammunition.Validate();

        if (!Tank.InstalledWeapons.Contains(Weapon))
        {
            throw new ArgumentException(
                $"{Weapon.Name} does not belong to {Tank.Name}.");
        }

        if (!Weapon.CompatibleAmmunition.Contains(Ammunition))
        {
            throw new ArgumentException(
                $"{Ammunition.Name} is not compatible with {Weapon.Name}.");
        }
    }
}
