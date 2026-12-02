# Evolve

Evolve is a C#/.NET 10 world-generation and simulation project. The current
application provides a main menu and a step-by-step Laboratory in one OpenTK
window. Complete playable-world creation, simulation and persistence remain
unimplemented; INICIAR and OPCIONES display unavailable notices.

## Architecture and module boundaries

| Directory | Responsibility / current implementation |
| --- | --- |
| [definitions/](definitions/readme.md) | Shared definitions; immutable world settings, four world types and three map sizes. |
| [engine/](engine/readme.md) | Headless generation and simulation rules. WG-CORE coordinates the eight ordered stages; real Grid and Tectonics executors are available. |
| [state/](state/readme.md) | Planned representation of the single active game; Laboratory drafts are not active worlds. |
| [saves/](saves/readme.md) | Planned persistence with one replaceable snapshot per saved game. |
| [game/](game/readme.md) | OpenTK presentation/input in one EvolveWindow; menu, rendering and Laboratory remain separate responsibilities. |
| [tests/](tests/readme.md) | Console checks over actual production code, separate from graphical execution. |

The approved logical design is in [architecture.MD](architecture.MD).
[World-generation architecture](WORLD_GENERATION_ARCHITECTURE.md) records the
original design; its preliminary dimensions/authorization statements are
historical. Current layer contracts and explicit owner authorizations provide
the implementation details. No branch integration is implied.

## Current generation scope

WG-CORE is formally accepted. Grid exposes immutable, calculated spatial queries
and its accepted compact descriptor. Tectonics executes frozen R, M, Influence
and Mantle in one atomic schema-2/features-31 result, retaining schema-1 reading.
Landmasses, Elevation, Landforms, Hydrology, Climate and Biomes are unavailable.

[Laboratory](game/laboratory/readme.md) manually runs Grid then Tectonics through
the same orchestrator. It offers Grid plus eight real tectonic views with zoom,
pan and cell inspection. Switching views never generates data. LAB-GRID-02/FIX01
is owner-accepted. The owner declares E4-03 manual validation **7/7 PASS** and
formal WG-01-E4 closure with observations. This declaration is distinct from
independent technical checks; E5, GATE-01 and final Layer 01 closure remain pending.

## Build, run and verify

Requires the .NET 10 SDK. Graphical execution additionally needs a desktop and
an OpenGL 3.3-capable driver. From the repository root in PowerShell:

```powershell
dotnet build .\engine\worldgen\Evolve.Engine.WorldGeneration.csproj --configuration Release
dotnet build .\game\Evolve.Game.csproj --configuration Release
dotnet run --project .\game\Evolve.Game.csproj --configuration Release --no-build

dotnet run --project .\tests\worldgen\tectonics\Evolve.WorldGeneration.Tectonics.Checks.csproj --configuration Release
dotnet run --project .\tests\worldgen\grid\Evolve.WorldGeneration.Grid.Checks.csproj --configuration Release
dotnet run --project .\tests\laboratory\Evolve.Laboratory.Checks.csproj --configuration Release
dotnet run --project .\tests\menu\Evolve.Menu.Checks.csproj --configuration Release
git diff --check
```

These are custom executable checks: use `dotnet run` rather than `dotnet test`.
[Testing instructions](tests/worldgen/tectonics/readme.md) distinguish correctness,
benchmarks and independent binary auditing. Headless success does not establish
native input, DPI behavior, GPU lifetime or owner visual acceptance.

Root [VERSION](VERSION) is the single source of game version metadata.
Game reads AssemblyInformationalVersion, preserving the prefix and leading zeros.

## Technical documentation

- [Development standards](AGENTS.md) and [general generation roadmap](engine/worldgen/roadmap.md).
- WG-CORE: [architecture](engine/worldgen/core-architecture.md) and [contracts](engine/worldgen/core-contracts.md).
- Grid: [module guide](engine/worldgen/layers/grid/readme.md) and [D01-D11/validation roadmap](engine/worldgen/layers/grid/roadmap.md).
- Tectonics: [module guide](engine/worldgen/layers/tectonics/readme.md),
  [schema 1](engine/worldgen/layers/tectonics/contracts.md),
  [schema 2](engine/worldgen/layers/tectonics/e-contracts.md),
  [integrated architecture](engine/worldgen/layers/tectonics/e-architecture.md)
  and [consolidated roadmap](engine/worldgen/layers/tectonics/e-roadmap.md).
- Frozen profiles: [R](engine/worldgen/layers/tectonics/calibration.md),
  [M](engine/worldgen/layers/tectonics/motion-calibration.md),
  [Influence](engine/worldgen/layers/tectonics/influence-profile.md) and
  [Mantle](engine/worldgen/layers/tectonics/e3-final.md).
- [Open audit/native gate](engine/worldgen/layers/tectonics/audit-fix01.md),
  [experimental methods and measurements](tests/worldgen/tectonics/experiments/readme.md),
  [historical C/D evidence](tests/worldgen/tectonics/validation/wg01d/readme.md)
  and [independent Mantle audit](tests/worldgen/tectonics/audit/readme.md).

Completed/duplicate reports retired by WG-CLEAN-01 remain available in Git.
Their unique methods, measurements and unresolved observations are consolidated
in the documents above. Tests, vectors, binary evidence and output/ are retained.
No CLEAN-02, E5 or GATE-01 closure is included.
