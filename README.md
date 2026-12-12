# Evolve

Evolve is a C#/.NET 10 world-generation and simulation project. The current
application provides a main menu and a step-by-step Laboratory in one OpenTK
window. Complete playable-world creation, simulation and persistence remain
unimplemented; INICIAR and OPCIONES display unavailable notices.

## Architecture and module boundaries

| Directory | Responsibility / current implementation |
| --- | --- |
| [definitions/](definitions/readme.md) | Shared definitions; immutable world settings, four world types and three map sizes. |
| [engine/](engine/readme.md) | Headless generation and simulation rules. WG-CORE coordinates eight ordered stages; real Grid, Tectonics and three accepted Landmass generators are available. |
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
Landmass has an immutable shared contract and formally owner-accepted Pangea,
Continents and Archipelagos generators. WG-02-D and WG-02's technical closure
are accepted following the favorable independent audit without blockers.
RealEarth, Elevation, Landforms, Hydrology, Climate and Biomes remain unavailable.
No complete playable world is generated.

[Laboratory](game/laboratory/readme.md) manually runs Grid, Tectonics and
Landmasses through the same orchestrator. It offers Grid, eight tectonic views
and three Landmass views with continuous horizontal navigation, zoom and cell
inspection. View changes never generate data. INICIAR remains unavailable.
The owner formally closed WG-01/E5/GATE-01 after the favorable independent audit;
owner-declared manual results remain distinct from independent technical checks.
Documented native/DPI/GPU and synchronous-generation limits still apply.

## Build, run and verify

Requires the .NET 10 SDK. Graphical execution additionally needs a desktop and
an OpenGL 3.3-capable driver. From the repository root in PowerShell:

```powershell
dotnet sln .\Evolve.sln list
dotnet restore .\Evolve.sln
dotnet build .\Evolve.sln --configuration Release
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

## Centralized solution and editors

[Evolve.sln](Evolve.sln) includes exactly eight projects. Its logical
folders do not move files or change project references, dependencies or target
frameworks. Debug and Release configurations retain each project's Any CPU
configuration, including when selected through the solution's x64/x86 aliases.

| Solution folder | Existing project |
| --- | --- |
| Definitions | `definitions/worldgen/Evolve.Definitions.WorldGeneration.csproj` |
| Engine | `engine/worldgen/Evolve.Engine.WorldGeneration.csproj` |
| Game | `game/Evolve.Game.csproj` |
| Tests | `tests/menu/Evolve.Menu.Checks.csproj` |
| Tests | `tests/laboratory/Evolve.Laboratory.Checks.csproj` |
| Tests | `tests/worldgen/grid/Evolve.WorldGeneration.Grid.Checks.csproj` |
| Tests | `tests/worldgen/tectonics/Evolve.WorldGeneration.Tectonics.Checks.csproj` |
| Tests | `tests/worldgen/tectonics/audit/Evolve.Mantle.BinaryAudit.csproj` |

The solution builds all eight projects; running checks or the independent Mantle
auditor remains an explicit operation. Existing per-project commands still work.

For Visual Studio, open Evolve.sln, select Release / Any CPU and build the
solution; choose Evolve.Game as the startup project for graphical execution.
Targeting .NET 10 requires Visual Studio 2026 (18.0+) with a compatible .NET 10 SDK;
see Microsoft's [SDK/Visual Studio compatibility policy](https://learn.microsoft.com/en-us/dotnet/core/porting/versioning-sdk-msbuild-vs).
The validation machine has Visual Studio 2022 (17.14), so native solution loading
and building in a supported Visual Studio installation remain a manual check.

For VS Code, open the repository folder with C# Dev Kit and the .NET 10 SDK
installed. Its [Solution Explorer](https://code.visualstudio.com/docs/csharp/project-management)
loads the single Evolve.sln; the integrated terminal can run the commands above.
C# Dev Kit is installed on the validation machine, but interactive IDE loading
is not established by the CLI build and remains a manual check. No editor
extensions or project dependencies are added by this solution.

## Technical documentation

- [Development standards](AGENTS.md) and [general generation roadmap](engine/worldgen/roadmap.md).
- WG-CORE: [architecture](engine/worldgen/core-architecture.md) and [contracts](engine/worldgen/core-contracts.md).
- Grid: [module guide](engine/worldgen/layers/grid/readme.md) and [D01-D11/validation roadmap](engine/worldgen/layers/grid/roadmap.md).
- Landmass: [data and executor contract](engine/worldgen/layers/landmass/readme.md) and [single roadmap](engine/worldgen/layers/landmass/roadmap.md).
- Tectonics: [module guide](engine/worldgen/layers/tectonics/readme.md),
  [schema 1](engine/worldgen/layers/tectonics/contracts.md),
  [schema 2](engine/worldgen/layers/tectonics/e-contracts.md),
  [integrated architecture](engine/worldgen/layers/tectonics/e-architecture.md)
  and [consolidated roadmap](engine/worldgen/layers/tectonics/e-roadmap.md).
- Frozen profiles: [R](engine/worldgen/layers/tectonics/calibration.md),
  [M](engine/worldgen/layers/tectonics/motion-calibration.md),
  [Influence](engine/worldgen/layers/tectonics/influence-profile.md) and
  [Mantle](engine/worldgen/layers/tectonics/e3-final.md).
- [Historical audit/native gate](engine/worldgen/layers/tectonics/audit-fix01.md),
  [experimental methods and measurements](tests/worldgen/tectonics/experiments/readme.md),
  [historical C/D evidence](tests/worldgen/tectonics/validation/wg01d/readme.md)
  and [independent Mantle audit](tests/worldgen/tectonics/audit/readme.md).

Completed phase reports, experiments and phase-specific Landmass checks were
retired with owner authorization. Historical WG-02-D evidence remains in
[commit 7a7d8d3](https://github.com/fgabo404/Evolve/tree/7a7d8d3fabab56a6ffd86896646eb3d30e3fbf42).
The [Landmass roadmap](engine/worldgen/layers/landmass/roadmap.md) preserves the
accepted results and observation dispositions; administrative closure is pending.
The 75 frozen tectonic buffers, manifests, Mantle auditor and surviving regression
suites remain. Local diagnostic output and build products are ignored.
