# WG-02: Landmass generation roadmap

**Repository:** `fgabo404/Evolve`

**Registration branch:** `world-tectonics`

**Registration baseline:** `v0.0.56` / `abfdf62a83d613e099046812c05c1f0df2135889`

**Status:** WG-02-A/B and MINOR-01/MINOR-02 corrections formally owner-accepted. C1's v0.0.60 independent verdict is APPROVED WITH OBSERVATIONS, without blockers. The owner visually approves FIX01's isolated experiment and authorizes its production integration at v0.0.62. FIX01 integration awaits architectural review, independent audit and formal acceptance. No C2 or later increment started.

**Technical interlude:** LAB-WRAP-01, v0.0.61, retains the historical delivery
and limitations below. C1's subsequently supplied independent verdict and FIX01
authorization are recorded at the end. Neither interlude authorizes C2.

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
resolution and originally pending audit are recorded below. The subsequent C1
authorization formally accepts both corrections at baseline v0.0.59 /
`723c6aeef35c7386447bd6bfd94b1e2b70bb4b21` and authorizes experimental Pangea.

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
| WG-02-C1 | Experimental tectonic assembly, checked canonical output and WorldType-gated Laboratory capability | v0.0.60 / `feat(worldgen): implement tectonic pangea landmass generator` | Developer checks/evidence below; calibration and independent audit pending | Pending |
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
| MINOR-01 | LandmassLayer first uses the unchanged checked TectonicData reader for valid regions, then explicitly requires matching cell count, nonempty regions, motion, boundaries, Influence and Mantle before the WorldType switch. Valid historical R/M data without the full fields fails with a prerequisite diagnostic and no Landmass candidate. | Originally pending at v0.0.59; now closed by explicit formal owner acceptance in the C1 authorization. |
| MINOR-02 | RunNextStage returns false when SelectView fails; its invalid-publication diagnostic is not overwritten by a generic completion notice. UI rejection does not rewrite progress, failure state or the buffer published by CORE. | Originally pending at v0.0.59; now closed by explicit formal owner acceptance in the C1 authorization. |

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
At that preparation delivery WG-02-C1 had not started and required separate
owner authorization. That authorization and its subsequent experimental delivery
are recorded next; the preceding measurements retain their historical scope.

## WG-02-C1 experimental delivery

The owner formally accepts MINOR-01 and MINOR-02, closing both corrections, and
authorizes this first experimental Pangea implementation. This does not formally
accept C1 or freeze a geographic profile. Branch world-landmass; baseline
v0.0.59 / `723c6aeef35c7386447bd6bfd94b1e2b70bb4b21`; delivery v0.0.60.
Commit: `feat(worldgen): implement tectonic pangea landmass generator`.
Its full publication SHA is reported separately and retained in Git.

### Implementation and historical reuse

LandmassLayer selects the real PangeaGenerator only for WorldType.Pangea.
The [module guide](readme.md#experimental-pangea-assembly-wg-02-c1) documents
the exact adjustable PangeaProfile, seed/tie policy, weighted partial-nucleus
assembly, broad joins, warped multiscale coast growth, separated island budget,
bounded recovery and canonical checked output. Regions, M velocity, compression,
extension, shear, boundary distance and all Mantle channels affect the field.
No elevation, whole-plate land assignment or global circular mask is used.

Historical review used `ef35e9f8865b02081c8f532a298a314e01091a8d`:
PangaeaFromPlatesGenerator, PangaeaBaseFields, Shared/PeriodicNoise and
Shared/HexRegionUtilities. The guide records reused connected-region/separated
seed ideas, direct reuse of their already-adapted PeriodicTectonicNoise successor,
and replacement of legacy topology, sixteen-plate assumptions, fabricated
velocities, unconditional pocket filling and elevation. No old framework imported.

New source: pangea/PangeaGenerator.cs, pangea/PangeaProfile.cs,
shared/LandmassConnectivity.cs, shared/LandmassNoise.cs. Existing codec,
WG-CORE, Grid, Tectonics, profiles, buffers and manifests are untouched.
LaboratorySession registers the actual executor and gates its capability on
WorldType. The three existing views/statistics/selection renderer are reused.
INICIAR stays unavailable, and the other world types still stop after Tectonics.
Tests add PangeaGenerationChecks to the existing project; no new project/package.

### Actual geography and ablation evidence

All fifteen declared cases (all sizes, seeds 0, -1, Int64.MinValue,
Int64.MaxValue, 1) passed independent BFS of land/ocean components and full-word
replay after rebuild. Total land is 41.2275-42.2400%; the largest component holds
90.519696-96.815119% of land. Secondary land is the complementary share.
There are 3-8 land components and 1-4 ocean components. Distinct seeds change
actual land/ocean membership. Original prerequisites remain immutable and
reference-identical; failed bounded assembly publishes nothing and retries.

Controlled Small/0 ablations hold the seed, actual Grid/Tectonics and every
other tuning parameter fixed; zero only the named scoring weight:

| Removed score | Land/ocean cells changed |
| --- | ---: |
| Selected region | 2,456 |
| M motion | 330 |
| Compression | 1,564 |
| Extension | 450 |
| Shear | 368 |
| Boundary distance | 470 |
| Mantle potential | 330 |
| Mantle horizontal flow | 194 |
| Mantle vertical motion | 342 |

These prove computational influence for this controlled case, not geological
realism or optimal weights. Region ablation removes its scoring term while
retaining region-based nucleus eligibility. No published tectonic input is edited.

### Measured generation cost

Final isolated run: .NET 10.0.13, Windows 10.0.26300, x64, Intel Core i7-12650H,
16 logical processors. One unmeasured Small/42 real execution warmed JIT.
One measured Landmasses RunNext per declared case, after Grid/Tectonics, includes
the checked prerequisite reader, generator, codec validation and CORE publication;
excludes independent BFS, hashing, report work and replay. Stopwatch allocation
is included. Full per-case CSV, complete-buffer SHA-256 and environment are in
ignored local output/wg02c1-final/; export is reproducible from the permanent suite.

| Size | Observed time range (ms) | Thread-allocated bytes range | Forced-GC retained delta (bytes) |
| --- | ---: | ---: | ---: |
| Small | 47.207-59.112 | 11,607,384-14,160,496 | 80,072-80,112 |
| Medium | 107.545-113.480 | 25,529,904-32,561,904 | 180,072 |
| Large | 205.061-215.023 | 46,195,848-55,615,104 | 320,072-328,296 |

These are five different-seed observations per size, not repeated benchmark
distributions or acceptance thresholds. Allocations accumulate temporary arrays,
heaps and validation; they are not simultaneous/peak memory. Retained deltas
include GC/runtime noise; payload remains 16+4N bytes. No hardware-independent
performance, physical GPU release or all-seed success guarantee is asserted.

### Graphical evidence and limits

All fifteen worlds were captured through the actual default production Laboratory
session and renderer, without synthetic injection or selecting favorable results.
Local output/wg02c1-capture/final-evidence/ contains 75 PNGs: land/ocean, components,
coasts, tectonic plates of the same world, and statistics/selection for every case;
plus cases.csv, SHA-256 index and environment. The adjacent contact sheet shows
all fifteen land/ocean maps. Same six GL buffer names and immutable publication
references remain stable across view switches; no renderer code changes.

Developer offscreen capture used OpenGL 3.3 / NVIDIA RTX 3050 Laptop, driver
592.00. Representative full-resolution views and the complete contact sheet
were inspected. This is real generated geography, unlike the explicitly
synthetic B fixtures, but not native-input/DPI/driver-lifecycle verification or
owner aesthetic acceptance. Some worlds reach polar edges, cross the visual
seam or enclose water; no elevation, ice margin or hydrological distinction is
implemented. Calibration, independent audit and formal C1 acceptance remain open.
C2/C3/C4 and D remain not started.

### Executed regression and reproduction record

| Check | Actual result |
| --- | --- |
| Landmass | 18/18 groups PASS, including all 15 production Pangea cases, independent BFS, full-word replay, nine ablations, bounded atomic failure/retry and profile controls. |
| Tectonics | 38/38 groups PASS; 60/60 integrated cases and all 75 existing integrated/historical buffers preserved. |
| Grid | Complete V01-V06 PASS; 145,000 cells, 1,160,000 independent geometry BFS + 1,160,000 Grid API BFS comparisons and 10/10 CORE integration groups. |
| Laboratory / menu | 29/29 and 16/16 PASS, including real Pangea gating/manual progression and unchanged INICIAR behavior. |
| Isolated Mantle auditor | 15/15 complete Brotli files, 60 bindings, 2,900,000 float words and 29 source fingerprints PASS, without regeneration. |
| Evolve.sln Debug / Release | Nine projects, zero warnings/errors in each. Compiled Game ProductVersion / AssemblyInformationalVersion equals v0.0.60 in both. |
| OpenGL developer diagnostic | All 15 declared worlds, four views plus statistics/selection each; 75 final PNGs, stable GL names/publications, no GL error. All final images match the inspected output after parameter centralization. |
| Scope / docs | LandmassData binary contract, CORE/Grid/Tectonics source and reference files unchanged; all 59 Markdown files, 377 relative links and 44 anchors checked with zero errors; git diff --check PASS. |

Executed from the root (PowerShell):

```powershell
dotnet build .\Evolve.sln --configuration Debug --no-restore
dotnet build .\Evolve.sln --configuration Release --no-restore
dotnet run --project .\tests\worldgen\landmass\Evolve.WorldGeneration.Landmass.Checks.csproj --configuration Release --no-build --no-restore -- --report .\output\wg02c1-final
dotnet run --project .\tests\worldgen\tectonics\Evolve.WorldGeneration.Tectonics.Checks.csproj --configuration Release --no-restore
dotnet run --project .\tests\worldgen\grid\Evolve.WorldGeneration.Grid.Checks.csproj --configuration Release --no-restore
dotnet run --project .\tests\laboratory\Evolve.Laboratory.Checks.csproj --configuration Release --no-build --no-restore
dotnet run --project .\tests\menu\Evolve.Menu.Checks.csproj --configuration Release --no-build --no-restore
dotnet run --project .\tests\worldgen\tectonics\audit\Evolve.Mantle.BinaryAudit.csproj --configuration Release --no-build --no-restore -- .\tests\worldgen\tectonics .\output\wg02c1-mantle-audit
dotnet run --project .\output\wg02c1-capture\Capture.csproj --configuration Release -- .\output\wg02c1-capture\final-evidence
git diff --check
```

Reports require new destination directories on rerun; omit --no-restore on a
fresh clone. The graphics source/project is ignored local diagnostic tooling,
not a dependency of the headless suite. Logs are output/wg02c1-*.log and the
corresponding report directories. No reference-export option was executed.
No independent audit, manual user-input acceptance or numerical freeze of Pangea
is inferred. Stop for review/calibration/audit and formal owner acceptance.

## LAB-WRAP-01 technical interlude

The owner separately authorizes continuous cylindrical Laboratory navigation on
world-landmass from v0.0.60 / `8afdbdd3fbea86749f3e962bb22ca5750ff3608a`.
This parenthesis neither accepts Pangea nor advances C2 or another principal
increment. C1's independent audit is paused until this improvement is closed.
Delivery version: v0.0.61. Commit:
`feat(laboratory): enable seamless horizontal world wrapping`.
Full publication SHA is reported separately and retained in Git. Independent
audit, visual review and formal owner acceptance of this interlude remain pending.

### Implementation and affected responsibilities

- GridCamera: exact supplied horizontal period, bounded origin, precision-preserving
  pan, periodic cursor-anchored zoom and dynamic visible-instance interval.
- GridVisualGeometry: direct engine period query, canonical periodic picking and
  local X normalization. No new Grid/topology or persistent repeated coordinates.
- HexGridRenderer: instanced reuse of its six buffers with globally ordered
  fill/line/border/vector/selection passes; active glyph footprint affects culling.
- PixelMenuRenderer: one shared shader period uniform and gl_InstanceID translation;
  ordinary UI/menu Begin resets the period to zero.
- TectonicVisualGeometry: one segment per logical boundary, including the seam;
  periodic rendering replaces the old duplicate physical-cut segments.
- EvolveWindow: pass real Grid bounds/period only when the Grid reference changes.
- LaboratoryWrappingChecks and the existing check entry point: six new headless
  groups; original coverage retained with the new single-boundary representation.
- This roadmap, the Laboratory/test guides and VERSION record the interlude.

Only visual coordinates repeat. CORE, Grid, Tectonics and their profiles,
PangeaGenerator/PangeaProfile, LandmassData, reference buffers/manifests and all
geographic values remain unchanged. No native window, renderer, navigation
framework, generator, per-turn cache or repeated data publication is introduced.
The Y transform/polar limits remain nonperiodic; no new vertical clamp is added.

### Actual evidence

See the [Laboratory guide](../../../../game/laboratory/readme.md#continuous-horizontal-navigation-lab-wrap-01)
for rendering contracts, memory/performance observations, local capture command
and reproducible manual checklist. Permanent headless checks cover the three
sizes, both crossing directions, full/million turns, 1e300-pixel displacement,
periodic zoom anchors, min/max scale, wide viewports, resize/DPI/empty viewport,
translated canonical picking and unchanged cell inspection/publications in all
twelve views. 100,000 Pan/VisibleCopies turns per size allocate zero managed bytes.

The real OpenGL diagnostic covers twelve views for every size with real Pangea
seed 0: whole-turn framebuffers match byte-for-byte, an interior transect has no
unfilled seam pixels, all six buffer names/sizes and immutable publications remain
stable, and static Grid/fill buffer hashes survive 600 rendered navigation frames
per size. Sixty PNGs plus raw checks, timings, memory, environment and SHA-256
index are local under output/lab-wrap-01-capture/final-evidence/ (ignored).

Observed minimum zoom cost is significant: 326/218/164 instances at 1280x720
for Small/Medium/Large; single warmed Draw+glFinish samples 55.700/71.262/112.882
ms on RTX 3050 Laptop, .NET 10.0.13 / OpenGL 3.3 NVIDIA 592.00. These are not
hardware-independent thresholds or timing distributions. Buffers and camera
history do not grow per turn; diagnostic-host memory includes harness/cache
noise, and physical GPU-memory reclamation is not asserted. Native input/monitor
DPI and formal aesthetic acceptance remain manual. No LOD was authorized.

### Executed regression record and commands

| Check | Actual result |
| --- | --- |
| Laboratory | 35/35 PASS, including six new periodic presentation groups; original contract/interaction/view checks retained. |
| Landmass | 18/18 PASS; every complete buffer SHA-256 in the fifteen-case matrix equals the v0.0.60 Pangea delivery. No output reference regenerated. |
| Tectonics | 38/38 PASS; all 75 integrated/historical buffers and frozen profiles preserved. |
| Grid | Full V01-V06 PASS: 145,000 cells, 1,160,000 geometry BFS and 1,160,000 Grid API BFS comparisons; 10/10 CORE integration groups. |
| Menu | 16/16 PASS, including existing unavailable behavior and navigation. |
| Isolated Mantle auditor | 15/15 files, 60 bindings, 2,900,000 float words and 29 source fingerprints PASS. |
| Solution | Nine projects built Debug and Release, zero warnings/errors; compiled Game display metadata v0.0.61 in both. |
| OpenGL diagnostic | 36 size/view combinations PASS, four signed full/million-turn framebuffer comparisons each, stable buffers/publications, 1,800 navigation frames and 60 real screenshots. |
| Scope / docs | No Engine C# source changes; links/anchors and git diff --check passed. No principal increment, profile, algorithm or binary contract changed. |

Executed from the repository root:

```powershell
dotnet build .\Evolve.sln --configuration Debug --no-restore
dotnet build .\Evolve.sln --configuration Release --no-restore
dotnet run --project .\tests\laboratory\Evolve.Laboratory.Checks.csproj --configuration Release --no-build --no-restore
dotnet run --project .\tests\worldgen\landmass\Evolve.WorldGeneration.Landmass.Checks.csproj --configuration Release --no-build --no-restore -- --report .\output\lab-wrap-01-landmass
dotnet run --project .\tests\worldgen\tectonics\Evolve.WorldGeneration.Tectonics.Checks.csproj --configuration Release --no-build --no-restore
dotnet run --project .\tests\worldgen\grid\Evolve.WorldGeneration.Grid.Checks.csproj --configuration Release --no-build --no-restore
dotnet run --project .\tests\menu\Evolve.Menu.Checks.csproj --configuration Release --no-build --no-restore
dotnet run --project .\tests\worldgen\tectonics\audit\Evolve.Mantle.BinaryAudit.csproj --configuration Release --no-build --no-restore -- .\tests\worldgen\tectonics .\output\lab-wrap-01-mantle-audit
dotnet run --project .\output\lab-wrap-01-capture\Capture.csproj --configuration Release -- .\output\lab-wrap-01-capture\final-evidence
git diff --check
```

Use new report destinations on rerun and omit --no-restore for a fresh clone.
The GPU harness remains ignored local tooling; permanent headless coverage is
part of the existing Laboratory project. Actual logs are output/lab-wrap-01-*.log.
The new native manual checklist is not reported as executed. No independent
Auditor approval or owner acceptance is inferred; stop for review of this interlude.

## WG-02-C1-FIX01: approved natural island strategy integration

Baseline: v0.0.61 / `eeac9026939c9ba37a60ece11febc98431e27e22`.
Delivery: v0.0.62, world-landmass. Commit:
`fix(worldgen): eliminate artificial pangea coastal channels`.
Its complete SHA is reported with delivery and retained in Git, without a
self-referential hash in this file.

### Diagnosis, audit and owner authorization

The owner supplied the definitive independent C1 verdict: APPROVED WITH
OBSERVATIONS, WITHOUT BLOCKERS, for v0.0.60 /
`8afdbdd3fbea86749f3e962bb22ca5750ff3608a`. This verdict recommends formal
acceptance; it is not substituted for owner acceptance. MINOR-03 (fallback
nucleus separation/extent) is unchanged. Statistical seed coverage remains for
WG-02-D; optional island unions and minimum-zoom graphics cost retain their
previously documented limits.

The subsequent isolated diagnostic confirmed that the former mainland-adjacency
exclusion reserves a mandatory one-cell ocean band. Four original worlds contain
11 affected islands and 287 channel-water cells. Removing only that restriction
converted 254 cells to land but could violate the 97% dominant-component limit.
The owner then authorized isolated soft space-aware birth, unrestricted growth,
natural unions and dynamic independent-land reserve, keeping continental work
identical. Its 34-case matrix passed the unchanged profile with channel counts
1,439 -> 25 overall and 287 -> 4 in the original problem worlds; 34 contact/union
operations occurred in fourteen worlds. These operations include new mainland
extensions and absorption of earlier islands, not necessarily 34 distinct islands.

The owner reviewed the side-by-side comparisons, expressed visual conformity and
explicitly authorized production integration with exactly those parameters and
results. That visual approval applies to the experiment; the v0.0.62 integration
still awaits architectural review, independent audit and formal acceptance.
Neither the prior verdict nor this authorization closes WG-02-C or starts C2.
Historical delivery sections above retain their original evidence and scope.

### Production implementation and exact compatibility

Only the island portion of PangeaGenerator.Assemble changes. Its continental
statement sequence, fields, nuclei, joins, cost, growth and MINOR-03 fallback
remain intact. PangeaIslandGrowth.cs is a private partial implementation of the
same generator, not another executor or public contract. The [module guide](readme.md#initial-adjustable-profile)
records the exact soft scoring, budget, 32-candidate shortlist, 96-operation
bound, three island retries and existing CORE-stream policy. No new calibration
or output-altering optimization is introduced.

Ocean adjacent to land is eligible. Local space and distance affect birth scores
only; no mandatory ocean width, growth cut, water filling or morphological repair
is imposed. Real seam-aware connected components determine independent land after
each addition. Natural connections remain; an infeasible reserve rejects private
scratch data. Each island retry retains exactly the same initial continent and
fields. The original outer bounded attempts and checked immutable codec remain.
Two replayed PRNG lookahead words reproduce the experiment's first budget stream
and recovery seeds without reading CORE internals or modifying its PRNG.

No CORE, Grid, Tectonics, frozen R/M/Influence/Mantle profile, LandmassData,
Laboratory source, menu or normal game creation changes. No experimental runner,
large binary result or image collection enters Git. The permanent Landmass suite
uses only a small 34-row full-buffer hash/channel fixture. No reference buffer or
tectonic manifest is regenerated.

### Actual correctness and graphics evidence

| Verification | Executed result |
| --- | --- |
| Production/prototype | 34/34 complete Int32 buffers equal, not only land/ocean membership or summary hashes. All per-island channel metrics agree with the approved experimental evidence. |
| Continental prefix | 34/34 original initial bit masks, favor/noise/cost bytes, nuclei and pre-island PRNG states agree. A temporary instrumented copy of the exact production prefix captures fields outside production; its copied primitives invoke the same unchanged internal noise. Source comparison separately confirms the original continental block is unchanged. |
| Recovery | Eight direct production/prototype island-only comparisons: retries two and three for each original problem world, including matching success/failure and complete masks. No production hooks added. |
| Geographic profile | All 34 satisfy 40-45% land, 90-97% dominant land and 3-10% independent land. Land coverage 40.32-44.91%; dominant share 90.544820-96.999237%. Independent BFS checks canonical maximal land/ocean components and actual Grid topology. |
| Landmass | 18/18 groups PASS, extending the original 15-world matrix to all 34; all full-buffer references, narrow-channel counts, deterministic rebuilds, immutable history, defensive copies, prerequisite ownership, nine ablations and atomic bounded failure/retry pass. |
| Tectonics | 38/38 groups PASS; all 75 historical/integrated references and frozen profiles preserved. |
| Grid | V01-V06 PASS: 145,000 cells, 1,160,000 independent geometry BFS comparisons, 1,160,000 Grid API BFS comparisons and 10/10 integration groups. |
| Laboratory / menu | 35/35 and 16/16 PASS. |
| Mantle binary auditor | 15/15 files, 60/60 bindings, 2,900,000 float words and 29 source fingerprints PASS; no regeneration. |
| Solution | Nine projects built in Debug and Release with zero warnings/errors. Display metadata is derived from VERSION v0.0.62. |
| Real graphics | 20/20 images of four problem worlds: land/ocean, components, coasts, coastal detail and selection/statistics. Actual EvolveWindow.Run, real native OpenGL, normal Laboratory session and three manual RunNextStage calls; every publication equals the approved prototype. Stable buffer names and publications across views, canonical selection, return to menu, production resource disposal and exit code zero. |

Graphics used OpenGL 3.3 / NVIDIA GeForce RTX 3050 Laptop GPU / driver 592.00.
A hidden native EvolveWindow rendered to an offscreen framebuffer for reproducible
captures. These are actual production window/session/renderer images, not the
experiment's diagnostic drawing or synthetic injection. They do not prove manual
mouse/keyboard interaction, monitor DPI behavior or physical driver memory release.
Representative whole-world and coastal-detail captures were visually inspected.
No aesthetic acceptance of this final integration is inferred.

Local ignored evidence is output/pangea-fix01-integration/: headless/ CSVs,
comparison/ and comparison-isolated/ complete comparisons, prefix instrumentation,
recovery checks and paired performance CSVs; native-evidence/ 20 PNGs, checks and
SHA-256 index; source harnesses and individual regression/build logs. The accepted
prototype evidence remains unchanged in output/pangea-fix01-experiment/ and the
original diagnosis in output/pangea-channel-diagnostic/. These local tools are
not production dependencies; permanent headless reproduction needs only Git files.

### Costs, side effects and remaining limits

The accepted isolated experiment measured 38-43% higher average generation time.
That historical observation is preserved, not a hardware-independent threshold.
A new paired baseline/production sample after concurrent regressions ended used
.NET 10.0.13, Windows 10.0.26300 x64, Intel family 6/model 154/stepping 3,
16 logical processors. One warm-up of both generator paths preceded measurement.
Each case has one timed Generate call per path, excluding prerequisite generation,
comparisons, metrics, images and replay; includes immutable candidate validation.
Cumulative thread allocations are not peak or retained memory. The old algorithm
is an ignored source snapshot with delegate bridges to unchanged internal noise
and labeling; the production path uses direct calls. JIT, GC, ordering and host
noise affect comparisons; this is not a repeated benchmark distribution.

| Size / cases | Baseline mean ms | Integrated mean ms (range) | Baseline mean allocated bytes | Integrated mean allocated bytes |
| --- | ---: | ---: | ---: | ---: |
| Small / 11 | 41.208 | 56.711 (32.855-101.139) | 11,183,944 | 12,202,189 |
| Medium / 10 | 82.806 | 98.816 (78.539-115.160) | 24,970,482 | 26,105,361 |
| Large / 13 | 164.464 | 200.385 (143.435-330.630) | 44,780,841 | 47,298,113 |

This run's mean overhead is 37.62%, 19.33% and 21.84%, respectively; it does not
replace or negate the earlier 38-43% experiment. An earlier integration sample
ran alongside other checks and is retained separately, not mixed into this table.
Permanent-suite measurements additionally include CORE publication/validation and
report a different scope in headless/pangea-measurements.csv.

Residual one-water-cell channel counts are 0, 0, 0 and 4 in the four original
problem worlds; six of all 34 worlds retain 25 cells in total. Such straits are
not automatically defects. Island areas, counts and locations may change;
Small/8675309 rises from 40.875% to 44.125% land after twelve contact operations,
retaining 96.997167% dominant land and three residual channel cells. Large/1 and
Large/2 also increase total land within approved bounds. New connections can
create peninsulas or enclosed ocean components; there is no water-pocket cleanup.
Thirty-four seeds do not establish statistical or physical geological realism.
MINOR-03, broader WG-02-D seed coverage and LAB-WRAP-01 minimum-zoom graphics cost
remain outside this correction. C2 remains unstarted.

### Reproducible validation

From the root in PowerShell:

```powershell
dotnet build .\Evolve.sln --configuration Debug
dotnet build .\Evolve.sln --configuration Release
dotnet run --project .\tests\worldgen\landmass\Evolve.WorldGeneration.Landmass.Checks.csproj --configuration Release --no-build -- --report .\output\fix01-audit
dotnet run --project .\tests\worldgen\tectonics\Evolve.WorldGeneration.Tectonics.Checks.csproj --configuration Release --no-build
dotnet run --project .\tests\worldgen\grid\Evolve.WorldGeneration.Grid.Checks.csproj --configuration Release --no-build
dotnet run --project .\tests\laboratory\Evolve.Laboratory.Checks.csproj --configuration Release --no-build
dotnet run --project .\tests\menu\Evolve.Menu.Checks.csproj --configuration Release --no-build
dotnet run --project .\tests\worldgen\tectonics\audit\Evolve.Mantle.BinaryAudit.csproj --configuration Release --no-build -- .\tests\worldgen\tectonics .\output\fix01-mantle-audit
dotnet run --project .\game\Evolve.Game.csproj --configuration Release --no-build
git diff --check
```

Use new report directories. Actual solution builds used --no-restore; regression
commands used --no-build --no-restore except the first Landmass invocation, which
rebuilt its changed project with --no-restore and exported headless/. The isolated
verification tool ran twice, with full comparisons and separate timings; capture
ran with a real native graphics context. Their ignored source projects and exact
commands are retained beside the local evidence. An initial diagnostic restore
was denied access to user NuGet.Config; rerunning with permitted access succeeded.
No production or numerical workaround was used.

Manual follow-up: LAB -> Pangea -> each of the four seeds/sizes -> create session ->
Grid, Tectonics and Landmasses one at a time. Inspect all three Landmass views,
original problem coasts, zoom/pan/periodic selection and statistics; switch views
without regeneration, return to menu and close. Native input/DPI and owner final
visual review are not represented as independently passed by the programmatic
capture. Stop after publication for architectural review and independent audit;
this record does not formally accept FIX01 or authorize WG-02-C2.
