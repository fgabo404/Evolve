# Evolve

Evolve is a C#/.NET 10 world-generation and simulation project. The accepted
application runs a main menu and manual Laboratory inside one OpenTK EvolveWindow.
Grid, integrated Tectonics and Pangea/Continents/Archipelagos Landmass generation
are accepted. WG-02 is technically and administratively closed. RealEarth and
later layers remain unavailable. INICIAR/OPCIONES show unavailable notices;
normal playable-world creation, simulation, active-state promotion and saves
remain unimplemented. All eight WG-03 increments and HOTFIX-03/04/FIX01 are
owner-accepted. Elevation revision 3 has definitive 369-world references and
conditioned performance acceptance. WG-03 remains open for separate formal
closure; Landforms, later layers and branch merges remain unauthorized.

## Architecture and source ownership

| Directory | Responsibility |
| --- | --- |
| [definitions/](definitions/readme.md) | Immutable base settings and catalogs; no algorithms or game progress. |
| [engine/worldgen/](engine/worldgen/readme.md) | Headless eight-stage CORE lifecycle and real geographic executors. |
| [state/](state/readme.md) | Future single active game; Laboratory drafts are not active worlds. |
| [saves/](saves/readme.md) | Future multiple saved games, one replaceable independent snapshot per game. |
| [game/](game/readme.md) | Single-window presentation/input; separate menu, Laboratory and rendering responsibilities. |
| [tests/](tests/readme.md) | Permanent production-code regressions, immutable fixtures and binary auditing. |

[architecture.MD](architecture.MD) defines approved module boundaries.
[WORLD_GENERATION_ARCHITECTURE.md](WORLD_GENERATION_ARCHITECTURE.md) defines the
pipeline and future design boundaries. Their established names remain: Mantle
checks locate the repository through architecture.MD. Player interaction/rendering
never owns generation rules or publication; WG-CORE remains the sole authority.

## Build, run and verify

Use the .NET 10 SDK from the repository root in PowerShell. GUI execution also
requires a desktop and an OpenGL 3.3-capable driver.

```powershell
dotnet sln .\Evolve.sln list
dotnet restore .\Evolve.sln
dotnet build .\Evolve.sln --configuration Debug --no-restore
dotnet build .\Evolve.sln --configuration Release --no-restore
dotnet run --project .\game\Evolve.Game.csproj --configuration Release --no-build
```

[Testing instructions](tests/readme.md) provide every surviving suite and auditor
command. These are custom console checks executed by dotnet run, not dotnet test.
Headless success does not prove native input, monitor DPI or physical GPU-memory
release. Laboratory native evidence and limitations remain in its guide.

The [VERSION](VERSION) file is the only game-version source. Builds derive exact
AssemblyInformationalVersion (including v and patch zeros); numeric assembly
versions may normalize and are not the displayed version.

## Nine-project solution

| Solution folder | Project |
| --- | --- |
| Definitions | definitions/worldgen/Evolve.Definitions.WorldGeneration.csproj |
| Engine | engine/worldgen/Evolve.Engine.WorldGeneration.csproj |
| Game | game/Evolve.Game.csproj |
| Tests | tests/menu/Evolve.Menu.Checks.csproj |
| Tests | tests/laboratory/Evolve.Laboratory.Checks.csproj |
| Tests | tests/worldgen/grid/Evolve.WorldGeneration.Grid.Checks.csproj |
| Tests | tests/worldgen/tectonics/Evolve.WorldGeneration.Tectonics.Checks.csproj |
| Tests | tests/worldgen/tectonics/audit/Evolve.Mantle.BinaryAudit.csproj |
| Tests | tests/worldgen/elevation/Evolve.WorldGeneration.Elevation.Checks.csproj |

Solution folders do not move files or change dependencies. Debug/Release keep
project Any CPU configurations, including the solution x64/x86 aliases. Open the
solution in a .NET 10-compatible Visual Studio installation, or the repository
folder with the corresponding VS Code C# tooling. Set Evolve.Game as startup
for graphical execution. CLI validation does not establish interactive IDE loading.

## Permanent documentation

- [Development standards](AGENTS.md) and the [single generation roadmap](engine/worldgen/roadmap.md).
- CORE: [behavioral architecture](engine/worldgen/readme.md) and [exact contracts](engine/worldgen/core-contracts.md).
- [Grid](engine/worldgen/layers/grid/readme.md): D01-D11, geometry, topology and validation mapping.
- Tectonics: [implementation/limits](engine/worldgen/layers/tectonics/readme.md),
  [binary contracts](engine/worldgen/layers/tectonics/contracts.md),
  [four frozen profiles](engine/worldgen/layers/tectonics/profiles.md).
- [Landmass](engine/worldgen/layers/landmass/readme.md): immutable contract,
  three accepted generators, final observations and extension boundary.
- [Laboratory](game/laboratory/readme.md): controls, published views and resource evidence.
- [Tectonic checks/fixtures](tests/worldgen/tectonics/readme.md) and [Mantle auditor](tests/worldgen/tectonics/audit/readme.md).

Completed layer roadmaps, reports, captures and discarded experiments are retired
with owner authorization and remain in Git history. Indispensable regression
fixtures, all 75 frozen buffers/five manifests and source locks remain active.
WG-02-D's accepted 900/900 new worlds plus 94/94 reference hashes (994 cases) are
historical results at 7a7d8d3fabab56a6ffd86896646eb3d30e3fbf42, not a recreated
Landmass suite. Local output and build/cache products stay ignored and temporary.
