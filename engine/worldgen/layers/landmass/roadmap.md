# WG-02: Landmass generation roadmap

**Repository:** `fgabo404/Evolve`

**Registration branch:** `world-tectonics`

**Registration baseline:** `v0.0.56` / `abfdf62a83d613e099046812c05c1f0df2135889`

**Status:** WG-02-A and WG-02-B formally owner-accepted. MINOR-01/MINOR-02 corrections implemented, pending independent audit; no geographic generator started.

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
in its own commit. The owner formally accepts WG-02-A following the favorable
independent audit in the WG-02-B authorization. Its implementation SHA is
`3a2ee5be5ad9d4adf6e74c3022fe53360be5ffdc`.
MINOR-01 was recorded before WG-02-C1. The owner supplied the Auditor's exact
finding: explicitly require the necessary tectonic fields before implementing
generators and test rejection of insufficient historical results. WG-02-B does
not resolve this observation or change existing tectonic contracts/readers.
The subsequent WG-02-C preparation authorization formally accepts B and
authorizes only MINOR-01/MINOR-02 corrections, not C1 generation. Their technical
resolution and pending audit are recorded at the end of this roadmap.

## Approved increments

- [x] **WG-02-A — Architecture: formally accepted by the owner**
  - Folder and file structure.
  - Common data contract.
  - WorldType selector.
  - Shared tools.
  - Integration with the existing orchestrator.
- [x] **WG-02-B — Laboratory integration: formally accepted by the owner**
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
| WG-02-A | LandmassData / LandmassLayer, consolidated docs, one headless project and solution entry | v0.0.57 / `3a2ee5be5ad9d4adf6e74c3022fe53360be5ffdc` | Favorable independent audit reported by owner; MINOR-01 follow-up below | Formally accepted in WG-02-B authorization |
| WG-02-B | Three gated Laboratory views, statistics/bar, explicit cell labels and shared renderer integration | v0.0.58 / `10b43fe519007045acd88e8e2362cab056cb4084` | Original 28/28 Laboratory, regressions and synthetic GPU record retained; MINOR-02 follow-up below | Formally accepted in WG-02-C preparation authorization |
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

## WG-02-B delivery

Owner acceptance of A and the favorable independent audit are registered above.
The prior A validation section remains its historical execution record. The
following B record describes its delivery before the later formal owner acceptance
recorded above; original pending observations retain that historical scope. Its commit is
`feat(laboratory): integrate landmass visualization`, version v0.0.58; the full
SHA is delivered separately and retained in Git. C1 has not started.

The existing selector retains Grid and its eight tectonic identities, followed
by TIERRA Y OCEANOS, MASAS TERRESTRES and COSTAS. The session caches a checked
LandmassData only from a completed immutable publication. Invalid/missing,
failed, rebuilt or replaced results cannot remain visible. No view switch runs
generation or changes camera/selection. The production capability inventory
still includes only actual Grid/Tectonics generators, so normal execution cannot
create Landmass or inject any synthetic data for any WorldType.

LandmassVisualGeometry centralizes colors, canonical component-ID palettes,
statistics and the coverage fraction. HexGridRenderer reuses the existing
tectonic triangle order, fill buffer, packed-color buffer and Grid lines. It
does not allocate a second GPU mesh or retain another per-cell data model.
Color uploads occur only on view/publication changes. Tectonic borders/vectors
remain in their existing views; Grid/selection stay above every fill.

The same sidebar gains statistics only for valid LandmassData: percentages,
total/land/ocean hex counts, landmass/ocean-component counts and proportional
green/blue bar. Selected Landmass cells retain prior Grid/Tectonics values and
add explicit land/ocean type, MASA TERRESTRE #N or OCEANO #N and coastal SI/NO.
The bitmap adds only missing #/% glyphs; existing glyph shapes are unchanged.
No elevation/depth is displayed; future Elevation's sea=0, land=1..99 scale is
independent and not implemented here. No custom geographic names are introduced.

### Files and scope

- game/laboratory/: LaboratorySession, LaboratoryPresentation,
  LaboratorySelectionText, LaboratoryUiState, LaboratoryLayout and
  HexGridRenderer updated; LandmassVisualGeometry.cs added.
- EvolveWindow changes only the existing layout call's information/statistics
  flags; event routing, camera policy and lifecycle are unchanged.
- LegacyBitmapFont adds #/% needed for readable IDs and percentages.
- The existing Laboratory project links the new visual model/font and adds
  LaboratoryLandmassChecks.cs. Original numerical fixtures are untouched.
- Relevant README/general-roadmap references and VERSION updated. No engine
  source, binary contract, frozen profile, CORE, Grid or Tectonics is changed.

### Executed validation

| Check | Result |
| --- | --- |
| Laboratory | 28/28 PASS: original 24 plus all synthetic view/color/statistics/label, lifecycle and normal-production gating checks. |
| Landmass | 13/13 PASS; unchanged data/schema validation. |
| Grid | Full V01-V06 PASS, including 1,160,000 geometry BFS and 1,160,000 API BFS comparisons. |
| Tectonics / menu | 38/38 and 16/16 PASS. |
| Solution Debug / Release | Nine projects, zero warnings/errors in both; display metadata v0.0.58. |
| Actual OpenGL diagnostic | Three Landmass modes for all three sizes, actual filled-center RGB checks, stable six GPU buffer names and publication references, return to Tectonics, statistics/selection and compact popup. |

Build commands: `dotnet build Evolve.sln --configuration Debug` and the same
command with Release. Each of the five existing checks was run with
`dotnet run --project <project> --configuration Release --no-build --no-restore`.
All production checks use their normal entry points; no reference export was run.

Graphical evidence is explicitly SYNTHETIC, not a geographic generator result:
`output/wg02b-capture/evidence/` contains 14 PNGs, buffers.csv and environment.txt.
The isolated diagnostic source/project is in output/wg02b-capture/. It loads the
test assembly's actual FixtureLayer through CreateLayer; no test generator is
copied into Game. Grid/Tectonics are real published production results; Landmass
is a valid four-band fixture created solely in tests/laboratory.

Reproduction after building Game and Laboratory Release:

```powershell
dotnet run --project .\output\wg02b-capture\Capture.csproj --configuration Release -- .\output\wg02b-visual-rerun
```

Use a new destination; the diagnostic is local ignored tooling, not guaranteed
in a fresh clone. The permanent fixture/headless tests remain in the existing
Laboratory project. The rendering environment was NVIDIA RTX 3050 Laptop,
OpenGL 3.3 driver 592.00, .NET 10.0.13. Screenshots were inspected, including the
statistics/selection panel, component colors and compact selector. No native
input, monitor-DPI transition, performance budget or independent visual approval
is inferred. Production Landmass views remain unavailable until real generators
are individually authorized. MINOR-01 stays OPEN before C1, without tectonic
contract modifications. Stop for independent audit and owner acceptance of B.

## WG-02-C preparation: MINOR-01 and MINOR-02

The owner formally accepts WG-02-B in the preparation authorization, at baseline
v0.0.58 / `10b43fe519007045acd88e8e2362cab056cb4084`. This does not accept
the follow-up corrections automatically and authorizes no Pangea/other generator.
Version: v0.0.59. Commit:
`fix(worldgen): enforce landmass prerequisites and preserve diagnostics`.
The complete publication SHA is delivered separately and retained in Git.

| Observation | Implemented technical correction | Audit / acceptance |
| --- | --- | --- |
| MINOR-01 | LandmassLayer first uses the unchanged checked TectonicData reader for valid regions, then explicitly requires matching cell count, nonempty regions, motion, boundaries, Influence and Mantle before the WorldType switch. Valid historical R/M data without the full fields fails with a prerequisite diagnostic and no Landmass candidate. | Pending independent audit; not silently closed by implementation. |
| MINOR-02 | RunNextStage returns false when SelectView fails; its invalid-publication diagnostic is not overwritten by a generic completion notice. UI rejection does not rewrite progress, failure state or the buffer published by CORE. | Pending independent audit; separate from owner acceptance of B. |

Historical Tectonics codecs are unchanged and remain readable for their original
consumers. The restriction is solely at Landmass's input boundary. Tests link
the original frozen Small/0 R and M .words files without editing or regenerating
them. For all four WorldTypes, the tests verify historical reader success,
explicit field availability, rejection before generator dispatch, no partial
Landmass publication, unchanged Grid/Tectonics references/bytes and pending
downstream stages through RunNext, RunAll and RunUntil. Supported complete
schema-2 data still reaches the existing unavailable-generator branches.

The dedicated UI test publishes malformed data only through a test fixture.
The real orchestrator records that test candidate as Completed; checked view
decoding then fails. RunNextStage returns false, retains exactly
`RESULTADO LANDMASS INVALIDO.`, keeps prior inspection, and does not change the
CORE state to Failed, delete its result or execute the next stage. Repeated
inspection also preserves the diagnostic and authoritative buffer references.
This distinguishes generation failure from presentation validation failure.

Files: LandmassLayer.cs; LaboratorySession.cs; the existing Landmass test
project/checks and Laboratory entry/checks; directly affected READMEs, general
roadmap, this sole roadmap and VERSION. No new project, dependency, mutator,
geographic generator, binary schema change or Laboratory redesign is introduced.
CORE/Grid/Tectonics source, numerical profiles and LandmassData.cs remain intact.

Executed results at v0.0.59:

| Check | Result |
| --- | --- |
| Landmass | 14/14 PASS, including original R/M fixture rejection and atomicity for all WorldTypes and forward modes. |
| Laboratory | 29/29 PASS, including the specific false return/diagnostic/CORE-ownership regression. |
| Tectonics | 38/38 PASS; all existing historical and integrated field checks retained. |
| Grid / menu | Full Grid V01-V06 PASS (1,160,000 geometry BFS + 1,160,000 API BFS comparisons); menu 16/16 PASS. |
| Isolated Mantle auditor | 15/15 files, 60 bindings, 2,900,000 words and 29 source fingerprints PASS. |
| Evolve.sln | Nine projects built Debug and Release; zero warnings/errors; Game metadata v0.0.59 in both. |
| Scope / documentation | CORE/Grid/Tectonics source, frozen profiles and reference buffers unchanged; 59 Markdown files, 373 local links and 41 anchors checked without errors; git diff --check passed. |

Build commands were `dotnet build Evolve.sln --configuration Debug` and
`dotnet build Evolve.sln --configuration Release`. Each of the existing five
console suites ran with `dotnet run --project <project> --configuration Release
--no-build --no-restore`. The isolated audit used its same Release command with
the checks directory and a new external report directory:
`C:/Users/fgabo/AppData/Local/Temp/Evolve-WG02C-prep-Mantle-e41fc78d-448c-4cb8-808c-7e0cc878dbf5/`.
No numerical reference was regenerated. No visual/native rerun or independent
approval is inferred.
WG-02-C1 remains not started and requires separate owner authorization after
review of these corrections.
