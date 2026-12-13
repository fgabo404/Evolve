# Evolve module architecture

The owner-approved logical architecture separates definitions, simulation,
active state, persistence and presentation. This document preserves the original
2026-11-16 decisions; it does not authorize new features, projects or interfaces.
Current implemented generation/presentation details are documented in the
[world-generation architecture](WORLD_GENERATION_ARCHITECTURE.md) and module guides.

| Module | Responsibility | Boundary |
| --- | --- | --- |
| definitions/ | Base catalogs/configuration: biomes, resources, species, technologies and world settings. | No particular game's progress. |
| engine/ | Generate worlds, calculate rules and simulate using definitions and active state. | No UI, physical save-file management or OpenGL dependency. |
| state/ | Exactly one active game in memory: current world/entities and simulation progress. | No saved-game history or disk management. |
| saves/ | Multiple saved games; persist and restore independent snapshots. | No simulation rules. |
| game/ | Render data, handle player input and present menus/screens. | No world-generation or simulation algorithms. |

Conceptual flows are not mandatory .NET project references. Definitions feed the
engine; engine updates active state; UI sends actions and presents state. Engine
must operate without starting the graphical interface. Current Laboratory uses
a temporary GenerationContext, not an active playable WorldState.

## Active state and saves

State maintains one current game. Saving captures a consistent snapshot independent
of subsequent active-state changes. Each saved game has exactly one snapshot:
the next successful save replaces it safely without risking the last valid save.
There is no snapshot history or save-version restoration in the approved scope.
A snapshot is data, not a rendered map image.

Capture and physical storage are separate responsibilities. File location,
serialization, synchronous/asynchronous capture and persistence APIs remain
subject to separate design; the engine does not decide physical storage paths.

## Approved flows

1. Create: UI requests a world; engine consumes definitions and generates it;
   a future authorized integration installs it into the single active state.
2. Simulate: UI sends actions; engine applies rules; UI reflects updated state.
3. Save: capture a consistent independent snapshot; safely replace that game's
   stored snapshot; saving does not alter simulation rules or active identity.
4. Load: select stored game; restore its snapshot as the single active state;
   UI presents it without implementing simulation rules.

Normal playable-world creation, simulation, state promotion and saves remain
unimplemented. Existing .NET projects, CORE contracts, Grid/Tectonics/Landmass
and the single OpenTK window were separately approved; they do not authorize
future entity/time models, save formats or new geographic layers.

## Governance

The Architect designs, Dev implements, the independent Auditor verifies and the
project owner approves decisions and formally accepts delivery. Work proceeds
one authorized increment at a time. Changes to architecture, roadmap, interfaces
or existing algorithms require authorization. See [AGENTS.md](AGENTS.md).
