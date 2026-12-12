# Automated checks

Checks exercise actual production code separately from the graphical game.
All current projects are custom .NET 10 console runners: use dotnet run in
Release, not dotnet test. A failed assertion returns a nonzero exit code.

| Suite | Instructions / responsibility |
| --- | --- |
| [Menu](menu/README.md) | Sixteen linked production interaction/layout checks, no OpenTK. |
| [Laboratory](laboratory/readme.md) | Configuration, routing, manual stage execution, view/selection/camera logic; no GPU. |
| [Grid](../engine/worldgen/layers/grid/readme.md) | Geometry, immutable API, CORE integration, independent BFS and performance. |
| [Tectonics](worldgen/tectonics/readme.md) | R/M/Influence/Mantle, complete references, malformed data and atomic integration. |
| [Independent Mantle auditor](worldgen/tectonics/audit/readme.md) | Framework-only complete binary verification and transport. |

The retired standalone CORE runner is available in Git history; do not claim
it exists or reran. Grid and Tectonics retain production CORE integration checks.
Benchmarks are separate serial commands with recorded environments/variation,
not universal acceptance thresholds. Native input/DPI/GPU cleanup remains
manual; see the [pending native checklist](worldgen/tectonics/validation/wg01d/native-validation.md).

The phase-specific Landmass runner and WG-02 experiments were retired after
formal owner acceptance. Historical 900/900 new worlds and 94/94 reference hashes
(994 cases) belong to [WG-02-D](https://github.com/fgabo404/Evolve/tree/7a7d8d3fabab56a6ffd86896646eb3d30e3fbf42/tests/worldgen/landmass).
They are not a currently executable suite. LaboratoryLandmassChecks remains in
the Laboratory project, protecting shared views, statistics and publication logic.
Frozen tectonic buffers/manifests and the independent Mantle auditor remain intact.
Run generated audit reports in a new temporary directory; do not overwrite fixtures.
