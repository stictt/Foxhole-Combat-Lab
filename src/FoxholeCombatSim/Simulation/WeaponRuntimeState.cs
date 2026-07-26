using FoxholeCombatSim.Domain;

namespace FoxholeCombatSim.Simulation;

public sealed record WeaponRuntimeState(
    int RoundsInMagazine,
    int RoundsInReserve,
    WeaponAction Action,
    double ActionRemainingSeconds)
{
    public static WeaponRuntimeState FullyLoaded(WeaponProfile weapon)
    {
        weapon.Validate();

        var reserveRounds = weapon.DedicatedAmmoCapacity ?? 0;
        if (weapon.DedicatedAmmoUnit == DedicatedAmmoStorageUnit.Magazines)
        {
            reserveRounds *= weapon.MagazineCapacity;
        }

        return new WeaponRuntimeState(
            RoundsInMagazine: weapon.MagazineCapacity,
            RoundsInReserve: reserveRounds,
            Action: WeaponAction.Ready,
            ActionRemainingSeconds: 0);
    }

    public void Validate(WeaponProfile weapon)
    {
        weapon.Validate();
        ArgumentOutOfRangeException.ThrowIfNegative(RoundsInMagazine);
        ArgumentOutOfRangeException.ThrowIfNegative(RoundsInReserve);
        ArgumentOutOfRangeException.ThrowIfNegative(ActionRemainingSeconds);

        if (RoundsInMagazine > weapon.MagazineCapacity)
        {
            throw new ArgumentOutOfRangeException(
                nameof(RoundsInMagazine),
                RoundsInMagazine,
                "Loaded rounds exceed weapon magazine capacity.");
        }

        if (Action == WeaponAction.Ready && ActionRemainingSeconds > 0)
        {
            throw new ArgumentException(
                "A ready weapon cannot have action time remaining.");
        }
    }
}
