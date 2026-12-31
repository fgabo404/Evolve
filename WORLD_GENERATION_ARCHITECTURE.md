# Evolve — World Generation Architecture

**Repository:** `fgabo404/Evolve`
**Working branch:** `world`
**Status:** WG-CORE, Grid, Tectonics and Landmass accepted; WG-02 administratively closed. WG-03-00/A/B/C/D/E/F/G accepted (8/8 increments; WG-03 open for owner manual validation), including E3/FIX01 and ARCH-E3-01. F3 and four conditional performance deviations are owner-accepted; G is owner-accepted and MINOR-F3-01 is closed; Current Elevation revision 3 is consolidated; HOTFIX-03, HOTFIX-04 and HOTFIX-04-FIX01 are owner-accepted with three conditional timing deviations. WG-03 remains open until separate formal closure.
**Design approved:** 2026-11-18
**Relationship:** Extends the logical module boundaries in `architecture.MD` without replacing them.

## 1. Purpose and scope

Evolve will generate explorable, hex-cell worlds through a staged, geographically coherent pipeline. Each layer derives information from the results of earlier layers. The same generation engine supports normal world creation and a step-by-step **Laboratory** inside the existing single `EvolveWindow`.

The generator is designed around plausible real-world tectonic, geographic, hydrologic and climatic relationships. World generation belongs to `engine/`; visualization and player interaction belong to `game/`. World creation is distinct from simulation and saved-game persistence.

This document records the approved preliminary architecture and identifies unresolved design decisions. It is **not** an implementation roadmap, a request to create all proposed files, or authorization to develop a layer.

## 2. Approved architectural decisions

1. A single **`WorldGenerationOrchestrator`** is the entry point and coordinator for the generation pipeline. It manages ordering, prerequisites, progression and results; it does not implement the geological algorithms itself.
2. A **`GenerationContext`** represents the world *under construction*. It holds settings, seed, intermediate layer data and completion state. It is not the active `WorldState` or a saved game.
3. A **Laboratory** provides step-by-step execution and visualization of the *same pipeline*. It does not have a separate generator.
4. **Strict prerequisites:** stage N cannot execute until its required preceding stages have completed successfully. In the Laboratory the user can execute **only the next pending stage**, not jump ahead.
5. All game screens, including Laboratory, appear in the **existing single window**, not additional OpenTK windows.
6. Files follow the existing repository boundaries: `definitions/`, `engine/`, `state/`, `game/` and `tests/`. Simulation rules never move into the UI.

**Key distinction:** viewing a previously generated layer is allowed at any time; *executing* a later layer without its prerequisites is forbidden.

## 3. Main generation pipeline

```mermaid
flowchart TD
    UI["Game: Normal generation / Laboratory"] --> ORCH["WorldGenerationOrchestrator"]
    DEF["Definitions: World settings and catalogs"] --> ORCH
    SEED["Deterministic seed"] --> ORCH
    ORCH --> CTX["GenerationContext: World draft"]
    CTX --> G["00 — Hex Grid"]
    G --> P["01 — Tectonic Plates"]
    P --> L["02 — Landmasses"]
    L --> E["03 — Elevation"]
    E --> F["04 — Terrestrial Landforms"]
    F --> H["05 — Base Hydrology"]
    H --> C["06 — Climate"]
    C --> B["07 — Biomes"]
    B --> RESULT["Complete generated world"]
    RESULT --> STATE["State: Active WorldState"]
    CTX --> VIEW["Laboratory: Inspect completed layer"]
```

Each arrow in the layer chain represents a prerequisite. A stage receives the accumulated world draft, validates the data it requires, computes its own data and records successful completion.

The pipeline order is the approved preliminary plan. Any later refinement of hydrology following climate must be explicitly designed as part of a stage or a new authorized stage; do not introduce a hidden circular execution dependency.

## 4. Stages, inputs and outputs

| Stage | Main inputs | Expected output |
| --- | --- | --- |
| **00 — Grid** | Map size, topology, coordinate rules | Hex cells, identifiers, six-neighbor topology, geographic positions, horizontal wrap |
| **01 — Tectonics** | Grid, tectonic settings, seed | Plate assignment, boundaries, relative movement, Influence and Mantle; crust classification remains downstream |
| **02 — Landmasses** | Grid, plates, selected world type | Land/ocean classification; major landmass groups, islands and coastlines |
| **03 — Elevation** | Grid, Tectonics, Landmass | Canonical normalized height: ocean 0, land 1–99 (not implemented) |
| **04 — Landforms** | Elevation, plate interactions | Mountain ranges, sierra systems, faults, valleys and other landform classifications |
| **05 — Base hydrology** | Topography, drainage directions, landforms | Watersheds, preliminary drainage network, candidate rivers and lakes |
| **06 — Climate** | Latitude, elevation, land/ocean, terrain and hydrologic context | Temperature, humidity, precipitation, winds and climatic distributions |
| **07 — Biomes** | Climate plus geographic and hydrologic results | Per-cell biome classification and biome distributions |

A stage cannot overwrite unrelated data without an agreed contract. Intermediate outputs must remain inspectable by the Laboratory.

### 4.1 Grid and traversal

- Hexagonal cells with six adjacency directions.
- World navigation and movement inspired by *Civilization V*: continuous horizontal navigation, including crossing the east/west seam.
- The left and right edges connect; north and south retain polar boundaries rather than wrapping into each other.
- Neighbor lookup, distance calculations, plate regions and continent connectivity must respect the horizontal seam.
- The proposed map projection is a **2:1 equirectangular world representation** (360 degrees longitude by 180 degrees latitude). Accepted Grid fixes flat-top cylindrical coordinates, regular shapes and bounded polar rows. Its permanent guide records D01-D11; this is not a spherical metric or equal-area projection.
- Three approved map sizes: **Small 200x100, Medium 300x150, Large 400x200**. Regular flat-top geometry is preserved; 2:1 is a presentation target, not a hex stretching rule. Performance budgets remain unapproved.

The grid is not merely a drawn overlay; it is the shared spatial substrate for every generation layer.

### 4.2 Tectonic plates

- Target **10–14 tectonic plates**, with visibly different sizes and irregular boundaries.
- Per-plate information may include identifier, cell region, movement direction, movement speed and crustal composition/regions.
- Boundaries distinguish convergent, divergent and transform interactions.
- Tectonics precede the definitive land/ocean distribution and must influence subsequent continental and relief generation.
- Avoid treating each plate as entirely continental or entirely oceanic unless a later geological model justifies that simplification.
- The accepted R/M/Influence/Mantle profiles and binary contracts are maintained in the Tectonics guide. Crust classification remains outside this layer; a plate is not an entire continent.

### 4.3 World types and landmasses

The same orchestrated pipeline supports four world-generation configurations:

1. **Pangea / Supercontinent:** one connected principal landmass.
2. **Continents:** 2–4 principal continental landmasses.
3. **Archipelagos:** groups and chains of islands, islets, cays and related marine geography.
4. **Real Earth:** an Earth-based global geographic distribution, preferably sourced from real geographic reference data rather than expecting procedural randomness to reproduce Earth exactly.

World type constrains landmass topology and geographic distribution; it does not disable tectonic plausibility. Landmass connectivity checks must account for the east/west seam. Accepted Landmass profiles define current components, coast queries and type-specific quotas. Any wider feature classification requires a later approved contract.

Reefs should not be finalized solely by this landmass stage: their ecological/marine conditions may require later environmental data.

### 4.4 Elevation and terrestrial landforms

- Store one canonical normalized elevation per cell: 0 for ocean and 1–99 for land. No bathymetry, negative elevations or independent physical-height field is included in WG-03.
- Landmass remains authoritative for land/ocean identity; Elevation must not alter coastlines or components.
- Use existing tectonic and mantle fields, landmass configuration and regional terrain processes in a common generator for Pangea, Continents and Archipelagos. RealEarth remains unavailable.
- Major cordilleras must be primarily associated with convergent plate joins; WG-03-C must use actual Boundary, Compression, Influence and Distance for their position, orientation, intensity and extent. B2's regional base does not replace that authority.
- Any derived physical interpretation needed by later layers requires separate approval. See the [Elevation guide](engine/worldgen/layers/elevation/readme.md) and its active roadmap.
- The landforms stage identifies coherent named/classified features such as cordilleras, sierras, faults and valleys from the established geology and terrain; it must not arbitrarily place features without reference to those inputs.

### 4.5 Hydrology, climate and biome dependencies

- **Base hydrology** establishes possible runoff routes and drainage basins using topography.
- **Climate** determines temperature and moisture-related conditions, including precipitation and relevant geographic influences such as latitude, altitude, marine proximity, winds and rain shadows.
- A realistic **final river discharge / lake water balance** also depends on precipitation and evaporation. The treatment of this feedback must be designed explicitly while retaining strict forward stage execution; no implicit loop from climate back to stage 05 is approved.
- **Biomes** are classified last based on climate, elevation, moisture, terrain and water availability. Their placement must be a consequence of previous layers, not an arbitrary first-pass distribution.
- Exact climate seasonality, final hydrology sequencing and biome rules remain subject to separate design.

## 5. Orchestrator responsibilities and progression rules

**WG-CORE's formal behavioral design is approved.** See [WG-CORE: Orchestrator and Generation Context](engine/worldgen/readme.md). The owner also approved the [technical design](engine/worldgen/core-contracts.md). The completed CORE roadmap was retired after WG-CORE acceptance and remains available in Git history. WG-CORE was integrated into `world` and `develop`; Grid, Tectonics, Landmass and Laboratory were separately authorized and are now accepted. Later layers remain unavailable.


The `WorldGenerationOrchestrator`:

- Accepts approved generation settings, world type and seed.
- Creates or resumes a `GenerationContext`.
- Knows the ordered stage list and validates prerequisites before execution.
- Executes stages in order, records completion/failure and returns partial or completed results.
- Exposes the latest successfully completed stage and eligible next action to its caller.
- Keeps normal generation and Laboratory execution consistent; neither caller may bypass prerequisites.
- Supports deterministic replay from the same seed, settings, algorithm versions and execution order, subject to later determinism requirements.
- Never owns OpenGL, window input, rendering, player save files or UI message composition.

### Execution modes

| Mode | Intended use | Contract |
| --- | --- | --- |
| **Full generation** | Normal new-world creation | Run every stage in sequence; stop/report on failure |
| **Next stage** | Laboratory | Execute precisely the next eligible stage |
| **Run until stage** | Engine automation/testing | Sequentially execute all prerequisites, never skip them |
| **Rebuild from stage** | Laboratory iteration/testing | Invalidate the edited stage and all downstream stages, then rerun **in order** as requested |

**Strict rule:** “Run single stage” never means “run any stage in isolation.” It means execute the **next eligible** stage, or re-execute an explicitly invalidated stage with valid earlier results.

A rebuild of tectonics cannot retain the old continents, elevations, hydrology, climate or biomes as if they were still valid. Any storage/checkpoint strategy must enforce this invalidation.

## 6. GenerationContext, intermediate state and results

The `GenerationContext` is a temporary world draft with conceptual responsibility for:

- Immutable generation request metadata: seed, world type, map size and relevant settings.
- Shared grid and per-stage data (plates, landmasses, elevations, landforms, hydrology, climate and biomes).
- Stage completion status, dependency validity and errors.
- Inspectable outputs/checkpoints that allow the Laboratory to display an already executed stage.
- A finalization boundary for producing a complete world for `state/`.

Intermediate **generation checkpoints** are not the same thing as the saved-game snapshots defined in `architecture.MD`. CORE now defines immutable unmanaged publication, defensive copying, stable snapshots and rebuild invalidation. Persistent generation checkpoints and related memory budgets remain unapproved. No player save system is implemented by this design.

Partial worlds stay in the generation context and should not silently become a playable active world. Only a successfully completed world is eligible for integration with the active `WorldState`.

## 7. Laboratory behavior

The Laboratory is a **step-by-step world-generation interface**, not simply a viewer of a fully finished world:

1. The user configures world type, size and seed.
2. The next available action is **Generate Grid (00)**.
3. When the grid succeeds, **Generate Tectonic Plates (01)** becomes available.
4. Each success unlocks only the next stage, through **Biomes (07)**.
5. Already generated layers remain selectable for inspection and comparison, including overlays as a future UI design.
6. If an earlier stage or its settings change, dependent later results are invalidated; any regeneration proceeds sequentially.
7. The Laboratory displays progress and errors reported by the orchestrator; it does not compute generation rules itself.

```mermaid
flowchart TD
    LAB["Laboratory — existing EvolveWindow"] --> SET["Select type, size and seed"]
    SET --> NEXT["Execute next eligible layer"]
    NEXT --> ORCH["WorldGenerationOrchestrator"]
    ORCH --> CHECK{"Previous stage complete?"}
    CHECK -->|No| BLOCK["Reject execution; keep current progress"]
    CHECK -->|Yes| RUN["Execute stage and record result"]
    RUN --> INSPECT["Visualize this or any earlier completed layer"]
    INSPECT --> MORE{"Stages remaining?"}
    MORE -->|Yes| NEXT
    MORE -->|No| DONE["Complete world available"]
```

The Laboratory may use the same window's existing rendering infrastructure, but navigation, layer selection and rendering adapters must remain outside `engine/`.

## 8. Current physical organization

The accepted structure follows module responsibilities. The eight existing
projects are listed in README.md; these directories do not authorize new projects
or placeholder classes. Landmass uses its definitive singular directory.

```text
Evolve/
├── definitions/worldgen/
├── engine/worldgen/
│   ├── CORE contracts and lifecycle sources
│   └── layers/
│       ├── grid/
│       ├── tectonics/
│       ├── landmass/
│       └── elevation, landforms, hydrology, climate, biomes (documentation only)
├── game/
│   ├── menu/
│   ├── rendering/
│   └── laboratory/
├── state/ (planned active game)
├── saves/ (planned persistence)
└── tests/
    ├── menu/
    ├── laboratory/
    └── worldgen/
        ├── grid/
        └── tectonics/ (permanent regression data and independent auditor)
```

### Module responsibilities

| Module | Responsibility |
| --- | --- |
| `definitions/worldgen/` | World types, map-size options and generation parameters |
| `engine/worldgen/` | Orchestration, context, stage execution and pure generation algorithms |
| `engine/worldgen/layers/` | One focused directory for each geographical layer |
| `state/world/` | The completed world's representation in the single active game |
| `game/laboratory/` | Stage controls and visualization, within the one existing window |
| Future world-generation test harness (not currently present) | Stage, topology, determinism and dependency tests without a GPU |

The precise assembly/project boundaries and cross-module contracts are **not yet defined**. Keep the current `game/` project stable unless a later authorized stage requires changes.

## 9. Communication between modules

```mermaid
flowchart TD
    GAME["Game / Laboratory / Normal new world"] --> ORCH["Engine: WorldGenerationOrchestrator"]
    DEF["Definitions: Settings and catalogs"] --> ORCH
    ORCH --> CTX["GenerationContext"]
    ORCH --> LAYERS["Engine: Ordered generation layers"]
    LAYERS <--> CTX
    CTX --> VIEW["Laboratory: Render completed layer"]
    CTX -->|"Only after all required stages succeed"| WORLD["State: Active WorldState"]
    WORLD --> GAME
```

This diagram represents responsibilities and information flow, **not mandatory direct .NET project references**. In particular, `engine/` must not reference UI or OpenGL types. `state/` remains separate from saved-game storage in `saves/`.

## 10. Validation principles

Every stage requires explicit invariants and tests before proceeding:

- **Grid:** unique cells, valid six-neighbor topology, correct horizontal seam and polar boundaries.
- **Plates:** every cell has a plate assignment; contiguous regions and boundary relationships meet the eventual plate contract.
- **Landmasses:** requested world type is satisfied; Pangea has one connected principal landmass and Continents has 2–4 principal masses, using seam-aware connectivity.
- **Elevation:** canonical heights preserve land/sea classification, ocean 0 and land 1–99; deterministic, geologically coherent and seam-aware results.
- **Landforms:** geographic features are consistent with terrain and tectonic evidence.
- **Hydrology:** drainage topology and basin connectivity are internally coherent; no unjustified uphill flows.
- **Climate:** values are reproducible and respond plausibly to latitude, elevation, geography and moisture sources.
- **Biomes:** per-cell assignments satisfy the final biome/environment definitions.
- **Orchestration:** no later stage can run early; completion, failure, resumption and downstream invalidation are testable.
- **UI:** Laboratory stage controls reflect actual orchestrator eligibility; rendering never creates simulation state.

Testing should work without creating an OpenTK window or GPU context where feasible.

## 11. Resolved boundaries and open decisions

Approved dimensions/coordinates/topology are defined by the permanent Grid guide.
R/M/Influence/Mantle are frozen; the three implemented Landmass profiles and
connectivity/coverage rules are accepted. Exact CORE C# signatures, ownership,
atomicity, random streams, rebuilding and finalization are implemented and recorded
in engine/worldgen/core-contracts.md. Laboratory controls are implemented in the
existing window. These decisions must not be reopened silently during cleanup.

Separate discussion and owner authorization remain necessary for:

1. Future spherical/physical-scale interpretations beyond the accepted cylindrical Grid.
2. Crust classification and later physical/geological interpretation of diagnostics.
3. RealEarth data sources, licensing, resolution and adaptation.
4. Exact Elevation numerical contract, composition, rounding, saturation policy and any later derived physical interpretation.
5. Landform classifications and connected-feature rules.
6. Climate-dependent discharge/lakes without hidden backward stage execution.
7. Climate temporal/wind/moisture models and biome classification.
8. Persistent generation checkpoints, future scheduling and approved performance budgets.
9. Detailed WG-03 implementation increments and acceptance criteria require separate approval under its active roadmap; subsequent layers remain unauthorized.

## 12. Development governance and next design steps

This architecture remains **an approved preliminary design only**. The general roadmap and documentation folder scaffold are authorized and available at `engine/worldgen/roadmap.md`. No generation algorithm, new feature, screen or C# implementation is authorized by their creation.

Recommended design order:

1. **WG-CORE completed:** the contract foundation, orchestration, determinism, rebuilding and finalization were accepted and integrated. Preserve the [approved contracts](engine/worldgen/core-contracts.md) when designing geographic layers.
2. Specify **Stage 00 — Hex Grid**: projection, three map sizes, coordinates, neighbors and wrap.
3. Define later layers **one at a time**, approving their contracts and validations before implementation.

All future source code must follow root `AGENTS.md`, including English `//` file-purpose headers. Development prompts and project-owner communication remain in Spanish. Future authorized commits must increment root `VERSION`; `world` is the integration branch, and each layer will use a dedicated, separately authorized working branch. See `engine/worldgen/roadmap.md`.

**Current outcome:** WG-CORE is implemented, audited, formally accepted and integrated into `world` and `develop`. Grid, Tectonics, the three Landmass generators and Laboratory are accepted. WG-02 is administratively closed. All eight WG-03 increments and HOTFIX-03/04/FIX01 are owner-accepted on `world-elevation`. Current Elevation composes B+T+M+D+P+C as one atomic revision-3 publication, with definitive 369-world references and conditioned performance acceptance. WG-03 remains open for separate owner closure; Landforms, later layers and branch merges remain unauthorized.
