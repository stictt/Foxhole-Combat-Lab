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

## Update 1.68 data

The catalog incorporates the [1.68 release notes](https://www.foxholegame.com/post/update-68-release-notes), the [1.67 Talos range change](https://www.foxholegame.com/post/update-67-release-notes), and the [1.66 landing APC health change](https://www.foxholegame.com/post/update-66-release-notes).

- The [1.68 Release 1 game-data extract](https://drive.google.com/file/d/1LBX4UkDqJnen6n6PU8W1T7P3tNP2Gbln/view) gives Silverhand's hull cannon a 1.5-second firing cooldown and a 5-second reload for both rounds. Starting fully loaded, the model fires at 0, 1.5, 8 and 9.5 seconds.
- Spatha's Tank Armour is 13,550 in the same extract. Noble Widow's 5.5 m/s forward speed is rounded from an approximately 40% increase and carried over to off-road movement using the previous road/off-road ratio. Exact Silverhand mobility and the new engineer modes still need measurements before they can be modelled.
- Single-round weapons with a separate loader use `60 / rounds per minute` for the whole interval between shots. Lordscar, Talos, Hasta, Predator, and the single-round 75mm battle-tank guns use 6 seconds. Sarissa and Stain use 3 seconds. Ares keeps its 0.2-second in-magazine cooldown and models its two engineers with a single parallel refill. It sustains 18.75 rounds per minute in the full-crew model.
- Lampades, Veilcleave, Oracle, Augur Relay Bike, and Stone Camel appear in the land vehicle reference and as laboratory targets. Oracle, Augur and Stone Camel use Unarmoured resistance. Lampades and Veilcleave use Heavy Armour resistance and have a [25% base penetration chance on intact armour](https://foxhole.wiki.gg/wiki/Vehicle_Penetration_Chance). Their Tank Armour points and ground fire timings are unknown, so the lab does not estimate wear or the expected shot count for deflectable ammunition, and neither tank is available for duels.
- Battle-tank engineers have the Forward, Reverse, Turn, Targeting and Overheat modes described in the 1.68 notes. The Lordscar and Talos seats are loaders, not engineers with those modes. Mode switching is not simulated in the absence of measured values and a movement/subsystem model.
- Ares and Predator are disabled below 50% health. The standard penetration range bonus is zero at 35 m and applies the published nonlinear curve below that distance; direct side/rear hits use a sine bonus. Laboratory bearings approximate the hitbox, and the shorter Bolt of Zeus curve remains an estimate.
- [Bolt of Zeus](https://foxhole.wiki.gg/wiki/Bolt_of_Zeus) is an individual direct-hit profile with up to 1,000 Armour Piercing damage, 2× base penetration, and a range bonus below 15 m. The laboratory uses the full-damage portion of the blast. It does not estimate its projectile range, splash falloff, or repeated-fire timing. [White Arrow](https://foxhole.wiki.gg/wiki/White_Arrow) models one full-damage rocket with 100 Anti-Tank Explosive damage and [armour wear without a deflection roll](https://foxhole.wiki.gg/wiki/Tank_Armour). Its three-rocket spread and the [White Ember Bomblet](https://foxhole.wiki.gg/wiki/White_Ember_Bomblet) cloud are outside this model.

## Duel timeline

`TankDuelSimulator` performs the following work:

1. grants at most one free opening shot from the first weapon to come into range before the two sides can trade fire;
2. advances each participant's weapon states over the next tick;
3. splits a tick when a closing vehicle crosses a weapon's minimum or maximum
   range boundary;
4. merges scheduled shots from both participants with pending impacts;
5. resolves shots occurring at the same event time as simultaneous fire;
6. applies penetration, damage, and armour wear;
7. allows already launched Tremola grenades to detonate after four seconds, even after the launcher is destroyed; otherwise stops at destruction or the configured timeout.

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
- tanks, early AFVs, unarmoured vehicles, and crew-pushed field guns as targets;
- standalone ammunition, fixed weapons from 56 armed vehicle profiles, or
  field weapons and aircraft;
- approximate front/side/rear geometry;
- weapon range validation;
- penetration and next-shot armour state;
- sustained firing rate and DPM;
- expected penetrations, shots, and time to disable/destroy;
- conditional subsystem critical chances.

This makes the lab useful for understanding why a batch result changes, while
the batch simulator measures how the complete timing model behaves over many
duels.

### Aircraft attacks and target categories

`AircraftCatalog` keeps aircraft and their payloads separate from tank guns.
The [Myrmidon](https://foxhole.wiki.gg/wiki/Myrmidon) carries two
[912 Shrike bombs](https://foxhole.wiki.gg/wiki/912_Shrike_Rounds). The
[Wyvern](https://foxhole.wiki.gg/wiki/Wyvern) carries 12
[Cloud Tooth rockets](https://foxhole.wiki.gg/wiki/Cloud_Tooth_Rocket).
Both payloads bypass deflection and wear Tank Armour where its points are
known. Myrmidon and Wyvern also offer their documented dual 12.7mm mounts.
The [White Raven](https://foxhole.wiki.gg/wiki/White_Raven) adds its forward
20mm mount (+25%, 0.2 s between shots, 5 s reload). The [Harpy](https://foxhole.wiki.gg/wiki/Harpy)
has individual impact profiles for its 14.5mm and 20mm mounts, without an
assumed magazine or firing interval. [Tzykalia](https://foxhole.wiki.gg/wiki/Tzykalia)
and [Welkinrive](https://foxhole.wiki.gg/wiki/Welkinrive) have a 35-bomb
Raidbreaker payload and separate defensive mounts. The [Siren](https://foxhole.wiki.gg/wiki/Siren)
can use two Tenta torpedoes against maritime targets; the estimate assumes a
valid water entry. Direct fire uses mean damage per connected shot and does
not model firing arcs or hit rates. Time estimates for known rates start at
the first impact and do not include travel, approach, or reload between passes.
The common calculator applies target resistance to each explosion, then applies
damage and wear up to the selected payload count. It records the impact on
which the target is disabled or destroyed. For example, the
[Koronides](https://foxhole.wiki.gg/wiki/Field_Artillery) is a Light Armour
target without Tank Armour, with 1,000 HP and a strict below-30% disable threshold.
The total hits required is reported independently of the selected load, so a
target can survive a full attack while still showing a finite hit requirement.

The target picker separates tanks, other land vehicles, field weapons and
small ships. The 19 ships are the vessels from the [Ships catalogue](https://foxhole.wiki.gg/wiki/Ships),
excluding Large Ships. Amphibious land vehicles remain in their land category.
Light submarines are surfaced targets only. [Ship and Armoured Ship](https://foxhole.wiki.gg/wiki/Damage_Resistance)
are distinct resistance profiles: they receive 100% and 50% of Armour
Piercing damage respectively. An unquantified Tank Armour flag records where
the hidden durability is missing; the lab can compute damage for
non-deflectable attacks, but omits the penetration odds, wear, and expected
shots for weapons that roll against that unknown armour. The ship model
does not simulate flooding, repair, facilities or crew.
The [Vehicle Health table](https://foxhole.wiki.gg/wiki/Vehicle_Health) is used for
the provisional 50% disable threshold of the two new light submarines. The
Palaemon article still shows a conflicting incomplete 30% template.

The selected blast offset is applied to every explosion. Falloff between the
documented inner and outer radii is a linear approximation. The laboratory
tests the Wyvern's maximum launch range but does not estimate Myrmidon drop
altitude or trajectory. One attack does not model reloads, approach, accuracy,
or repeat-pass DPM. Subsystem chances are conditional and shown only for
verified payload data. Aircraft are not participants in duels or mass comparison.

### Duel and mass rosters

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
- Artillery deployment and fire damage over time are not implemented. Tremola
  detonation assumes the target remains in the blast area.
- Detachable tripod mounts and compatibility lists are modelled, but a mounted
  weapon cannot yet be selected as a vehicle loadout. Their base profiles remain
  unarmed in duel and mass comparison.
- Live balance changes can invalidate catalogue values.

Any change that narrows these boundaries should include a deterministic test
and a source or clearly marked inference.
