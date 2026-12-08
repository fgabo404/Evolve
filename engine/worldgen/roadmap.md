# Evolve — World Generation: General Roadmap

**Repository:** `fgabo404/Evolve`
**Integration branch:** `world`
**Status:** WG-CORE accepted; WG-01, E5 and GATE-01 formally owner-closed. WG-02-A/B, their corrections, LAB-WRAP-01, Pangea C1 and FIX01 formally owner-accepted. Continents C2 formally owner-accepted. Earlier Archipelagos attempts were visually rejected and reverted. The owner-approved hierarchical compression-guided variant C/1.80 is integrated; v0.0.65 residual FIX01 restores 30/30 coverage while preserving 28 prior successful buffers. Architectural review, audit and formal acceptance remain pending. C3 audit/acceptance and C4/D remain pending.
**Source of truth:** [World Generation Architecture](../../WORLD_GENERATION_ARCHITECTURE.md)

## Goal

Build one reusable, reproducible hex-world generator with tectonics-driven geography, step-by-step Laboratory execution and a complete result suitable for the single active game state.

This roadmap is deliberately **high-level**. Detailed scope, algorithms, acceptance criteria and implementation increments will be agreed in each layer's applicable roadmap before that layer is developed.

## Planned delivery sequence

| Stage | Workstream | Planned branch | Main scope |
| --- | --- | --- | --- |
| WG-CORE (completed; roadmap retired) | Core | `world-core` | **WG-CORE complete and formally accepted; final audit APPROVED.** Orchestrator, GenerationContext, strict execution and invalidation |
| [WG-00](layers/grid/roadmap.md) | Hex Grid | `world-grid` | Define a continuous east/west hex map with polar north/south limits, three configurable sizes and a proposed 2:1 equirectangular geographic representation. |
| [WG-01](layers/tectonics/e-roadmap.md) | Tectonic Plates | `world-tectonics` | Generate geologically useful tectonic plates and convergent/divergent/transform boundary relationships. |
| [WG-02](layers/landmass/roadmap.md) | Landmass | `world-landmass` | A/B, prerequisite/diagnostic fixes, Pangea/FIX01 and LAB-WRAP-01 accepted. Continents C2 implemented experimentally pending review/calibration; C3/C4 not started. |
| [WG-03](layers/elevation/roadmap.md) | Elevation | `world-elevation` | Build plausible terrain and ocean-floor heights influenced by plate boundaries and landmasses. |
| [WG-04](layers/landforms/roadmap.md) | Terrestrial Landforms | `world-landforms` | Identify coherent geographical features from existing relief instead of arbitrarily scattering labels. |
| [WG-05](layers/hydrology/roadmap.md) | Base Hydrology | `world-hydrology` | Model terrain-dependent drainage without presupposing final climate-based river discharge. |
| [WG-06](layers/climate/roadmap.md) | Climate | `world-climate` | Derive plausible climate distributions from geography, altitude, maritime influence and atmospheric factors. |
| [WG-07](layers/biomes/roadmap.md) | Biomes | `world-biomes` | Classify biomes as consequences of environmental conditions and approved biome rules. |
| [WG-LAB](../../game/laboratory/readme.md) | Laboratory integration | `world-laboratory` | Expose step-by-step execution and visualization in the existing EvolveWindow, without a second generator |
| WG-FINAL | Integration and acceptance | `world` | Verify entire world pipeline, visual inspection, performance and owner acceptance |

**Sequencing:** approve and implement the common orchestration/context contract first; build layers 00 through 07 in dependency order. Laboratory functionality is an **incremental, cross-cutting workstream**, initially able to show grid results and expanded as each layer is delivered; it must never get its own generation algorithms. Final integration follows completion of the pipeline.

WG-02-A's prerequisites were formally closed by the owner and published at
`f6d5168db0a2179adb2c82d484cef3d1b1b80cba`. Its separately authorized
[Landmass implementation](layers/landmass/roadmap.md) is on world-landmass,
created directly from that closure without a merge. B is now owner-accepted;
the C preparation fixes were subsequently accepted, and the separate C1
authorization initially permitted experimental Pangea only. The later C2
authorization formally accepts Pangea/FIX01 and LAB-WRAP-01 and authorizes
experimental Continents. C2 was subsequently formally owner-accepted. The first C3 delivery was visually rejected and reverted to v0.0.63; a new C3 design is pending. No alternative generator, C4 or later layer is authorized.

```mermaid
flowchart TD
    CORE["WG-CORE: Orchestrator + GenerationContext"] --> GRID["00: Grid"]
    GRID --> PLATES["01: Tectonics"]
    PLATES --> LAND["02: Landmasses"]
    LAND --> ELEV["03: Elevation"]
    ELEV --> FORMS["04: Landforms"]
    FORMS --> HYDRO["05: Base Hydrology"]
    HYDRO --> CLIM["06: Climate"]
    CLIM --> BIO["07: Biomes"]
    BIO --> FINAL["WG-FINAL: Integration and acceptance"]
    CORE -. "Laboratory integrates incrementally" .-> LAB["WG-LAB: Step-by-step Laboratory"]
    GRID -. "Display completed layers" .-> LAB
```

## Layer roadmap and branch policy

- Every layer has an applicable, separately approved plan. Most use `layers/<layer>/roadmap.md`; Tectonics consolidates its plan in `layers/tectonics/e-roadmap.md`.
- Every layer is developed in a **dedicated Git branch** from the current `world` integration baseline, after preceding approved work has been integrated.
- Branch creation requires explicit owner authorization. WG-02-A creates world-landmass directly from the published world-tectonics closure; the remaining planned names do not authorize branch creation. Names use `world-grid`, etc., rather than `world/grid`: a ref named `world` already exists, so a Git branch name beginning with `world/` would conflict.
- The core increments have been implemented on `world-core`. The Laboratory workstream retains a proposed dedicated branch; its implementation order and increments need separate approval.
- Only owner-approved work may be committed; accepted work is then integrated into `world` and later `develop` through explicitly approved integration actions.
- The general roadmap documents progress; no layer advances before its immediate predecessor is valid and successfully completed in the **same** generation context.

## Acceptance gates (to be detailed per workstream)

1. Approve architecture, contracts, constraints and acceptance criteria for the proposed increment.
2. Implement on its authorized branch; keep `definitions/`, `engine/`, `state/` and `game/` responsibilities separated.
3. Test the stage and its orchestration prerequisites, including deterministic results and downstream invalidation where relevant.
4. Independently review and obtain project-owner acceptance before integrating.
5. Update the applicable roadmap and increment root `VERSION` on each authorized commit.

## Scope exclusions

No C# implementation, new projects, standalone window, additional generator, geographic algorithms or new stage-specific requirements are authorized merely by creating this roadmap. Unresolved technical decisions remain in the [architecture document](../../WORLD_GENERATION_ARCHITECTURE.md).

**Current status:** WG-CORE (CORE-01 through CORE-05) was formally accepted by the project owner on 2026-11-18 following the independent audit's **APPROVED** verdict. Previous documentation observations are resolved. The accepted WG-CORE implementation was integrated into `world` and `develop` at `v0.0.25`. The completed core roadmap and its headless check harness were retired afterward; both remain available in Git history. Later authorizations delivered Grid, Tectonics and Laboratory inspection; the historical sequence above is not a claim that all geography or native validation is complete. Consult the current module guides before any new increment.
