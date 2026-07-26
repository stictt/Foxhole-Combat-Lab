using FoxholeCombatSim.Domain;

namespace FoxholeCombatSim.Reporting;

public sealed record TankCombatLoadout(
    TankProfile Tank,
    WeaponProfile Weapon,
    AmmoProfile Ammunition)
{
    /// <summary>
    /// The first weapon in TankCatalog is the vehicle's primary anti-tank
    /// armament. Its first compatible ammunition is the normal combat load.
    /// </summary>
    public static TankCombatLoadout Primary(TankProfile tank)
    {
        ArgumentNullException.ThrowIfNull(tank);
        tank.Validate();

        var weapon = tank.Weapons[0];
        return new TankCombatLoadout(
            tank,
            weapon,
            weapon.CompatibleAmmunition[0]);
    }

    /// <summary>
    /// Creates the reporting loadout whose selected weapon is the primary
    /// armament, while the report runner enables every mounted weapon.
    /// </summary>
    public static TankCombatLoadout Full(TankProfile tank) => Primary(tank);

    public string WeaponSummary =>
        string.Join(" + ", Tank.Weapons.Select(item => item.Name));

    public string AmmunitionSummary =>
        string.Join(" + ", Tank.Weapons.Select(
            item => item.CompatibleAmmunition[0].Name));

    public void Validate()
    {
        ArgumentNullException.ThrowIfNull(Tank);
        ArgumentNullException.ThrowIfNull(Weapon);
        ArgumentNullException.ThrowIfNull(Ammunition);
        Tank.Validate();
        Weapon.Validate();
        Ammunition.Validate();

        if (!Tank.Weapons.Contains(Weapon))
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
