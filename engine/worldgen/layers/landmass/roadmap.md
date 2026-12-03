# WG-02: Landmass generation roadmap

**Repository:** `fgabo404/Evolve`

**Registration branch:** `world-tectonics`

**Registration baseline:** `v0.0.56` / `abfdf62a83d613e099046812c05c1f0df2135889`

**Status:** WG-02-A implemented, pending independent audit and formal owner acceptance.

**General roadmap:** [World generation](../../roadmap.md)

## Authorization and prerequisites

The initial registration was documentary only and explicitly kept v0.0.56.
The later owner authorization formally accepts WG-01, E5 and GATE-01 after the
definitive favorable independent audit, and authorizes WG-02-A on world-landmass.

The prerequisite closure is published on world-tectonics at
`f6d5168db0a2179adb2c82d484cef3d1b1b80cba`, commit
`docs(worldgen): close tectonics roadmap`; see the [Tectonics roadmap](../tectonics/e-roadmap.md).
world-landmass was created directly from that closure without merging branches.
WG-02-A delivery uses v0.0.57 and
`feat(worldgen): establish landmass layer architecture`. Its exact publication
SHA is reported with delivery and retained in Git rather than embedded recursively
in its own commit. Owner acceptance of WG-02-A remains pending.

## Approved increments

- [x] **WG-02-A — Architecture: implemented; audit and acceptance pending**
  - Folder and file structure.
  - Common data contract.
  - WorldType selector.
  - Shared tools.
  - Integration with the existing orchestrator.
- [ ] **WG-02-B — Laboratory integration**
  - Landmass and ocean visualization.
  - Hexagon inspection.
  - Preparation for testing each generator independently.
- [ ] **WG-02-C — Individual generation**
  - [ ] **C1 — Pangea.**
  - [ ] **C2 — Continents:** between two and four main landmasses.
  - [ ] **C3 — Archipelagos:** island chains and clusters.
  - [ ] **C4 — Extensibility for future world types.**
- [ ] **WG-02-D — Validation and final closure.**

## Permanent rules

- The existing orchestrator retains authority over all generation.
- Each world type has its own generator; all generators share one output contract.
- Use the accepted Grid and Tectonics results as inputs.
- Validate and obtain owner approval for each generator individually.
- Update this same roadmap as each delivery progresses; do not create unnecessary
  secondary roadmaps.
- Record delivery versions, commits, validation results, independent audit
  outcomes and formal owner acceptance without conflating them.
- Do not mark increments or the layer closed without owner approval.
- Do not generate fictitious data for world types that are not implemented.

The existing WorldType and GenerationStage identities are not changed by this
document. In particular, the existing RealEarth selection does not imply an
implemented generator or authorize an additional increment; unimplemented types
must remain unavailable. [WG-02-A's implemented contract](readme.md) defines the
data/selection boundary; actual generator algorithms remain separately authorized.

## Delivery and acceptance record

Implementation and formal acceptance are distinct. A checked implementation
item above does not mark the increment or layer formally closed.

| Increment | Implementation | Version / commit | Validation / independent audit | Formal owner acceptance |
| --- | --- | --- | --- | --- |
| WG-02-A | LandmassData / LandmassLayer, consolidated docs, one headless project and solution entry | v0.0.57 / `feat(worldgen): establish landmass layer architecture` | Validation recorded below; independent audit pending | Pending |
| WG-02-B | Not started | None | Not executed | Pending |
| WG-02-C1 | Not started | None | Not executed | Pending |
| WG-02-C2 | Not started | None | Not executed | Pending |
| WG-02-C3 | Not started | None | Not executed | Pending |
| WG-02-C4 | Not started | None | Not executed | Pending |
| WG-02-D | Not started | None | Not executed | Pending |

The documentary registration uses commit message
`docs(worldgen): define landmass generation roadmap`. Its publication is not an
implementation milestone, audit verdict or formal acceptance of WG-02-A.

## WG-02-A files and decisions

- landmass/readme.md and this sole roadmap consolidate the old landmasses/
  documentation; obsolete forwarding scaffold removed and active links corrected.
- LandmassData.cs defines schema 1, four header words and one signed Int32 label
  per CellId in the existing LayerData<int>. Positive land/negative ocean labels
  represent canonical maximal connected components. Queries derive coasts/counts
  without persistent redundant arrays; the checked view has no public mutation.
- LandmassLayer.cs validates real Grid/Tectonics inputs and switches on the
  existing WorldType. All four branches explicitly fail unavailable until actual
  generators are individually implemented. It consumes no random draws; future
  generators receive CORE's existing stage stream. No fake geography or new runner.
- tests/worldgen/landmass/ adds only the requested project, entry point, contract
  checks and README. Evolve.sln now includes nine projects under existing folders.
- No shared helpers, generator/profile scaffolds, new package, Laboratory
  integration or WG-CORE/Grid/Tectonics source changes are introduced.

## WG-02-A validation

The thirteen headless groups exercise the production contract, all 145,000
approved cells, canonical land/ocean identities, seam/poles, immutability,
malformed inputs, actual prerequisite readers, four unavailable selectors,
unconsumed deterministic stream, synthetic-only test publication and CORE
retry/rebuild/history/atomicity. Executed Release results:

| Validation | Actual result |
| --- | --- |
| Landmass | 13/13 PASS; all 145,000 approved cells and both ID namespaces. |
| Tectonics | 38/38 PASS; complete historical/integrated compatibility checks preserved. |
| Grid | Full V01-V06 PASS; 1,160,000 geometry BFS + 1,160,000 Grid API BFS comparisons and 10/10 integration groups. |
| Laboratory / menu | 24/24 and 16/16 PASS. |
| Isolated Mantle audit | 15/15 files, 60 bindings, 2,900,000 float words and 29 source fingerprints PASS. |
| Solution Debug / Release | All nine projects built; zero warnings/errors in each configuration. Game display metadata v0.0.57 in both. |
| Scope / documentation | CORE/Grid/Tectonics/Game source and prior test/reference files unchanged; links/anchors and git diff --check passed. |

Commands executed from the repository root:

```powershell
dotnet build .\Evolve.sln --configuration Debug
dotnet build .\Evolve.sln --configuration Release
dotnet run --project .\tests\worldgen\landmass\Evolve.WorldGeneration.Landmass.Checks.csproj --configuration Release --no-build --no-restore
dotnet run --project .\tests\worldgen\tectonics\Evolve.WorldGeneration.Tectonics.Checks.csproj --configuration Release --no-build --no-restore
dotnet run --project .\tests\worldgen\grid\Evolve.WorldGeneration.Grid.Checks.csproj --configuration Release --no-build --no-restore
dotnet run --project .\tests\laboratory\Evolve.Laboratory.Checks.csproj --configuration Release --no-build --no-restore
dotnet run --project .\tests\menu\Evolve.Menu.Checks.csproj --configuration Release --no-build --no-restore
$report = Join-Path $env:TEMP ('Evolve-WG02A-Mantle-' + [guid]::NewGuid())
dotnet run --project .\tests\worldgen\tectonics\audit\Evolve.Mantle.BinaryAudit.csproj --configuration Release --no-build --no-restore -- .\tests\worldgen\tectonics $report
git diff --check
```

The isolated audit report was written outside the repository under
`C:/Users/fgabo/AppData/Local/Temp/Evolve-WG02A-Mantle-dc70572e-d2e6-4f21-86b2-b3419fcbebb2/`.
No GUI validation was needed or executed for this headless architecture increment.
No geographic generator, native/visual acceptance, independent WG-02-A audit or
formal owner acceptance is inferred. WG-02-B remains not started.
