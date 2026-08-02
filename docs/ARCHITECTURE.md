# Architecture and simulation notes

This document describes the current Foxhole Combat Lab implementation. It is
intended for contributors who need to distinguish sourced game data from model
assumptions.

## Project structure

```text
FoxholeCombatLab.sln
├── src/FoxholeCombatSim
│   ├── Domain       immutable profiles and combat state
│   ├── Data         tank, early-AFV, ammunition, resistance, and field-weapon catalogues
│   ├── Simulation   penetration, damage, magazine, duel, and batch logic
│   └── Reporting    CSV comparison reports
├── src/FoxholeCombatSim.Desktop
│   ├── ViewModels   duel, mass comparison, Wiki, and penetration lab state
│   ├── Settings     persisted user settings
│   ├── Localization Russian, English, and Simplified Chinese resources
│   └── Assets       Wiki-derived damage and faction icons
└── tests
    ├── FoxholeCombatSim.Tests
    └── FoxholeCombatSim.Desktop.Tests
```

The core project is a platform-neutral library with no dependency on WPF or a
browser runtime. The console wrapper, WPF desktop application, and static
Blazor WebAssembly application all consume the same catalogues and simulation
APIs. This prevents the desktop and web implementations from drifting into
different combat formulas.

## Domain model

### `ICombatTargetProfile`

The shared target contract deliberately keeps three concepts separate:

- maximum health;
- a `DamageResistanceProfile` (`Unarmoured`, `Light Armour`, or
  `Heavy Armour`);
- optional Tank Armour.

`TankProfile` and `ArmouredFightingVehicleProfile` have Tank Armour, while the
current `FieldWeaponProfile` does not—even when the field weapon uses Light or
Heavy Armour resistance. In particular, Light Armour does not imply the
presence or absence of Tank Armour.

### `TankProfile`

A tank profile contains:

- identity, faction, class, game version, verification date, and source URL;
- maximum health and Tank Armour;
- base and maximum armour-derived penetration chances;
- damage resistances;
- disable threshold and base subsystem critical chances;
- crew, fuel, mobility, and repair data;
- one or more `WeaponProfile` instances;
- catalogue tags used by UI filters.

### `ArmouredFightingVehicleProfile`

The early-AFV catalogue is separate from `TankProfile` because an armoured
car, tankette, landing APC, or half-track is not interchangeable with a tank
loadout. Each profile contains:

- an explicit vehicle class and Light or Heavy Armour resistance profile;
- its own health, Tank Armour pool, and penetration range;
- crew/passenger, inventory, mobility, fuel, repair, and subsystem data;
- zero or more `VehicleWeaponInstallationProfile` records;
- deployment requirements for platforms that must deploy before firing.

A weapon installation is either a fixed weapon with a concrete
`WeaponProfile`, or an empty detachable tripod mount with an explicit
compatibility list. The base profiles for the Javelin, Hoplite, and Niska Mk. I
therefore do not silently receive a chosen mounted weapon. This preserves the
source data and allows a later UI to require a real loadout selection.

### `WeaponProfile`

A weapon owns:

- compatible ammunition;
- minimum and maximum range;
- magazine capacity and reserve capacity;
- firing-cycle duration;
- reload duration;
- reload mode: full magazine or per round;
- a weapon-specific damage multiplier.

### `AmmoProfile`

An ammunition profile separates raw damage from interaction rules:

- damage type and raw damage range;
- penetration multiplier;
- range and angle modifier support;
- Tank Armour penetration requirement;
- armour-degradation and subsystem-disable capability;
- armour damage and critical chance multipliers;
- a mass-comparison eligibility flag.

This separation allows one weapon to support multiple ammunition types without
copying weapon timing data.

## Penetration pipeline

`PenetrationCalculator` returns an inspectable breakdown rather than a single
opaque probability.

1. Calculate the percentage of Tank Armour already stripped.
2. Clamp that value between the vehicle's base and maximum armour-derived
   penetration chances.
3. Multiply by the ammunition penetration multiplier.
4. Add close-range and angle bonuses when the ammunition supports them.
5. Clamp the final probability to `[0, 100]`.

```text
armour chance = max(Pbase, min(stripped %, Pmax))
final chance  = clamp(armour chance × multiplier + range + angle, 0, 100)
```

ARC/RPG explicitly disables both range and angle bonuses.

## Damage and armour wear

The penetration roll and damage application are separate operations.

1. Roll penetration when the ammunition requires Tank Armour penetration.
2. On a deflection, apply no health, armour, or subsystem damage.
3. On a damaging hit, multiply raw damage by the target's resistance for that
   damage type.
4. Apply the resisted damage to health.
5. If the ammunition degrades armour, apply its armour damage multiplier and
   subtract the result from Tank Armour.

The next penetration calculation reads the updated `VehicleCombatState`.

The resistance catalogue is type-safe and contains all three land-target
profiles. Catalogue factories resolve a `VehicleResistanceType` instead of
using a boolean “light armour” switch. An ordinary vehicle can use
`Unarmoured`, an armoured car can combine `LightArmour` resistance with Tank
Armour, a tankette can use `HeavyArmour`, and a field weapon can have an armour
resistance profile without having Tank Armour.

## Weapon timeline

`MagazineWeaponController` is a small state machine:

```mermaid
stateDiagram-v2
    [*] --> Ready
    Ready --> FiringCooldown: fire / consume round
    FiringCooldown --> Ready: firing cycle complete
    Ready --> Reloading: magazine not full and reserve exists
    Reloading --> Ready: load one round or full magazine
```

The controller can process multiple events inside one outer tick and returns
their fractional offsets. This prevents timer rounding from changing DPM.

Every mounted weapon receives its own `WeaponRuntimeState`. A Silverhand's
40mm and 68mm cannons therefore fire and reload independently.

## Duel timeline

`TankDuelSimulator` performs the following work:

1. optionally resolves a free opening shot for a range advantage;
2. advances each participant's weapon states over the next tick;
3. splits a tick when a closing vehicle crosses a weapon's minimum or maximum
   range boundary;
4. merges scheduled shots from both participants;
5. resolves shots occurring at the same event time as simultaneous fire;
6. applies penetration, damage, and armour wear;
7. stops at destruction or the configured timeout.

The engine supports participant approach speeds. The batch abstraction instead
uses the selected distance as the encounter start, grants the optional single
range-advantage shot, and then clamps the regular duel distance to the maximum
range of the shorter-ranged armed participant. Continuous movement, kiting, and
disengagement are still outside the current model.

## Monte Carlo batches

`BatchSimulationRunner` derives reproducible duel seeds from a stage seed.
Each iteration samples the configured angle-bonus range, creates fresh vehicle
and weapon states, runs a duel, and aggregates:

- wins, mutual destructions, and timeouts;
- mean duration;
- mean shots and penetrations;
- mean surviving health and armour for each winner.

The desktop application uses 10,000 iterations per armour scenario by default.

## Interactive laboratory

The penetration laboratory does not run a full duel. It evaluates the current
target/source configuration immediately whenever a slider or selection changes.

It combines:

- target health and Tank Armour state;
- any of the 37 tank or 24 early-AFV target profiles;
- standalone ammunition, fixed weapons from 56 armed vehicle profiles, or
  field weapons;
- approximate front/side/rear geometry;
- weapon range validation;
- penetration and next-shot armour state;
- sustained firing rate and DPM;
- expected penetrations, shots, and time to disable/destroy;
- conditional subsystem critical chances.

This makes the lab useful for understanding why a batch result changes, while
the batch simulator measures how the complete timing model behaves over many
duels.

Both duel and mass comparison use `IArmouredCombatVehicleProfile` for their
participants. The normal tank rosters remain tank-only, while the dedicated
Armoured Fighting Vehicles roster contributes all 24 early AFVs, 12 per
faction. In mass mode the same-faction AFVs are added to the subject selector
when that roster is active. An AFV with no fixed weapon produces an empty
runtime loadout instead of receiving a synthetic weapon; it can still be
targeted and destroyed normally. Unlike the tank rosters, the AFV roster does
not apply the armoured-combat-ammunition filter: machine guns and other light
fixed weapons remain active because the resistance model allows them to damage
Light Armour targets.

## Data and UI boundaries

The catalogue currently lives in typed C# records. JSON import/export is a
future extension. Desktop settings are stored under:

```text
%LOCALAPPDATA%\FoxholeCombatResearch\desktop-settings.json
```

Generated CSV research output and local settings are intentionally excluded
from Git.

## Known modelling boundaries

- Subsystem critical rolls are displayed in the laboratory but do not yet
  change duel behaviour.
- Physical projectile travel, aiming error, and hitboxes are abstracted.
- Angle bonuses in batch simulations are sampled model inputs, not a full
  collision calculation.
- The laboratory maps a circular bearing to approximate hit zones.
- Artillery deployment, fire damage over time, and delayed Tremola detonation
  are not implemented.
- Detachable tripod mounts and compatibility lists are modelled, but a mounted
  weapon cannot yet be selected as a vehicle loadout. Their base profiles remain
  unarmed in duel and mass comparison.
- Live balance changes can invalidate catalogue values.

Any change that narrows these boundaries should include a deterministic test
and a source or clearly marked inference.
