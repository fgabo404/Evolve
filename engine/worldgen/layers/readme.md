# World Generation Layers

**Status:** Grid and Tectonics have real production executors. Landmass has its WG-02-A contract and an explicitly unavailable executor; its generators are not implemented. The remaining five layers retain preliminary documentation only.

Stages run in strict order. The Laboratory may inspect completed layers but can only execute the next eligible unfinished layer. The orchestrator, not individual layers or the UI, enforces prerequisites. Changing or rebuilding a stage invalidates dependent downstream results.

| Stage | Directory | Purpose |
| --- | --- | --- |
| 00 | [`grid/`](grid/readme.md) | Hex Grid |
| 01 | [`tectonics/`](tectonics/readme.md) | Tectonic Plates |
| 02 | [`landmass/`](landmass/readme.md) | Landmasses (existing stage identity) |
| 03 | [`elevation/`](elevation/readme.md) | Elevation |
| 04 | [`landforms/`](landforms/readme.md) | Terrestrial Landforms |
| 05 | [`hydrology/`](hydrology/readme.md) | Base Hydrology |
| 06 | [`climate/`](climate/readme.md) | Climate |
| 07 | [`biomes/`](biomes/readme.md) | Biomes |

Each directory has a responsibility guide. Grid retains its [roadmap](grid/roadmap.md); Tectonics uses the [consolidated A-D/E roadmap](tectonics/e-roadmap.md). The approved [Landmass roadmap](landmass/roadmap.md) records WG-02-A separately from future generators. The remaining five roadmaps are preliminary and do not authorize implementation.

**Overall roadmap:** [World Generation Roadmap](../roadmap.md)
