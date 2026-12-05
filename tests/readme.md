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
| [Landmass](worldgen/landmass/readme.md) | Immutable contract, real Pangea/Continents and experimental arc-field Archipelagos, component/shape checks, frozen Pangea hashes, unavailable selectors and CORE lifecycle. |
| [Independent Mantle auditor](worldgen/tectonics/audit/readme.md) | Framework-only complete binary verification and transport. |

The retired standalone CORE runner is available in Git history; do not claim
it exists or reran. Grid and Tectonics retain production CORE integration checks.
Benchmarks are separate serial commands with recorded environments/variation,
not universal acceptance thresholds. Native input/DPI/GPU cleanup remains
manual; see the [pending native checklist](worldgen/tectonics/validation/wg01d/native-validation.md).

Fixtures, raw measurements, historical logs, images and binaries remain
unchanged. Reruns must use new report directories rather than overwrite evidence.
