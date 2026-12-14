# Layer 03 — Elevation

**Status:** WG-03-00 preparation; implementation not started.
**Working branch:** `world-elevation`
**Prerequisite:** 02 — Landmasses

## Responsibility and approved boundaries

Generate deterministic, geologically plausible terrestrial relief using the
immutable Grid, Tectonics (including Influence and Mantle) and Landmass results.
The canonical elevation is 0 for ocean and 1–99 for land. No bathymetry,
negative values or independent meter field is included. Landmass remains the
authority for geography; no coastline or component may be changed.

A common engine is planned for Pangea, Continents and Archipelagos, with
type-specific profiles only where justified. RealEarth remains unavailable.
Use existing tectonic fields without recalculation or profile changes.
The four planned contributions are Continental Base, Tectonic Relief,
Mantle Adjustment and Terrain Detail. The exact algorithms and numerical
composition remain subject to approval.

CORE alone publishes validated immutable data and manages progress, failures,
retries and invalidation. Laboratory uses the same production engine; no
separate UI generator. Landform classification, hydrology, climate and biomes
remain downstream.

## Validation

Verify canonical ranges, land/ocean identity, deterministic replay, seam-aware
spatial behavior, geological plausibility, performance and preservation of
earlier results. Exact storage, schema and acceptance thresholds remain open.

- [Active layer roadmap](roadmap.md)
- [General roadmap](../../roadmap.md)
- [Architecture](../../../../WORLD_GENERATION_ARCHITECTURE.md)
