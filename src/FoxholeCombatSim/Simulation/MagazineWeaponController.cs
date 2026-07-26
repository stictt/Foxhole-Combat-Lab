using FoxholeCombatSim.Domain;

namespace FoxholeCombatSim.Simulation;

/// <summary>
/// Advances a magazine-fed weapon through a fixed-duration simulation tick.
/// Fractional events are preserved inside the tick, so a one-second outer tick
/// does not round 1.5s or 2.5s actions up to whole seconds.
/// </summary>
public static class MagazineWeaponController
{
    private const double Epsilon = 0.000000001;

    public static WeaponTickResult Advance(
        WeaponProfile weapon,
        WeaponRuntimeState initialState,
        double tickSeconds,
        bool shouldFire)
    {
        weapon.Validate();
        initialState.Validate(weapon);
        ArgumentOutOfRangeException.ThrowIfNegativeOrZero(tickSeconds);

        var magazine = initialState.RoundsInMagazine;
        var reserve = initialState.RoundsInReserve;
        var action = initialState.Action;
        var actionRemaining = initialState.ActionRemainingSeconds;
        var tickRemaining = tickSeconds;
        var elapsed = 0d;
        var events = new List<WeaponTimelineEvent>();

        for (var guard = 0; guard < 10_000; guard++)
        {
            if (action != WeaponAction.Ready)
            {
                var elapsedForAction = Math.Min(tickRemaining, actionRemaining);
                actionRemaining -= elapsedForAction;
                tickRemaining -= elapsedForAction;
                elapsed += elapsedForAction;

                if (actionRemaining > Epsilon)
                {
                    break;
                }

                actionRemaining = 0;

                if (action == WeaponAction.Reloading)
                {
                    if (weapon.ReloadIsPerRound)
                    {
                        if (magazine < weapon.MagazineCapacity && reserve > 0)
                        {
                            magazine++;
                            reserve--;
                        }

                        events.Add(new WeaponTimelineEvent(
                            elapsed,
                            WeaponTimelineEventType.RoundLoaded,
                            magazine,
                            reserve));
                    }
                    else
                    {
                        var roundsNeeded = weapon.MagazineCapacity - magazine;
                        var roundsLoaded = Math.Min(roundsNeeded, reserve);
                        magazine += roundsLoaded;
                        reserve -= roundsLoaded;

                        events.Add(new WeaponTimelineEvent(
                            elapsed,
                            WeaponTimelineEventType.MagazineLoaded,
                            magazine,
                            reserve));
                    }
                }

                action = WeaponAction.Ready;
            }

            if (action == WeaponAction.Ready)
            {
                if (shouldFire && magazine > 0)
                {
                    magazine--;
                    events.Add(new WeaponTimelineEvent(
                        elapsed,
                        WeaponTimelineEventType.ShotFired,
                        magazine,
                        reserve));

                    action = WeaponAction.FiringCooldown;
                    actionRemaining = weapon.FiringCycleSeconds;
                }
                else if (magazine < weapon.MagazineCapacity && reserve > 0)
                {
                    action = WeaponAction.Reloading;
                    actionRemaining = weapon.ReloadSeconds;
                    events.Add(new WeaponTimelineEvent(
                        elapsed,
                        WeaponTimelineEventType.ReloadStarted,
                        magazine,
                        reserve));
                }
                else
                {
                    break;
                }
            }

            if (tickRemaining <= Epsilon)
            {
                break;
            }
        }

        var finalState = new WeaponRuntimeState(
            magazine,
            reserve,
            action,
            actionRemaining);
        finalState.Validate(weapon);

        return new WeaponTickResult(finalState, events);
    }
}
