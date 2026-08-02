using FoxholeCombatSim.Domain;

namespace FoxholeCombatSim.Simulation;

public sealed record DuelWeaponSetup(
    WeaponProfile Weapon,
    AmmoProfile Ammunition,
    WeaponRuntimeState InitialState)
{
    public static DuelWeaponSetup FullyLoaded(
        WeaponProfile weapon,
        AmmoProfile ammunition) =>
        new(weapon, ammunition, WeaponRuntimeState.FullyLoaded(weapon));

    public void Validate(IArmouredCombatVehicleProfile tank)
    {
        ArgumentNullException.ThrowIfNull(tank);
        ArgumentNullException.ThrowIfNull(Weapon);
        ArgumentNullException.ThrowIfNull(Ammunition);
        ArgumentNullException.ThrowIfNull(InitialState);
        Weapon.Validate();
        Ammunition.Validate();
        InitialState.Validate(Weapon);

        if (!tank.InstalledWeapons.Contains(Weapon))
        {
            throw new ArgumentException(
                $"Weapon '{Weapon.Name}' is not mounted on '{tank.Name}'.");
        }

        if (!Weapon.CompatibleAmmunition.Contains(Ammunition))
        {
            throw new ArgumentException(
                $"Ammunition '{Ammunition.Name}' is not compatible with '{Weapon.Name}'.");
        }
    }
}
