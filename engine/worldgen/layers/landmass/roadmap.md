# WG-02: Landmass generation roadmap

**Repository:** `fgabo404/Evolve`

**Registration branch:** `world-tectonics`

**Registration baseline:** `v0.0.56` / `abfdf62a83d613e099046812c05c1f0df2135889`

**Status:** WG-02-A/B, MINOR-01/MINOR-02 corrections, LAB-WRAP-01, C1 Pangea and FIX01 are formally owner-accepted. C2 Continents is formally owner-accepted at v0.0.63. The first C3 Archipelagos implementation was visually rejected and reverted. A new continuous-arc replacement is implemented experimentally at v0.0.64; geographic shortcomings remain, pending architectural and owner visual review before independent audit. C3 is not accepted. C4/D are not started.

**Technical interlude:** LAB-WRAP-01, v0.0.61, and Pangea FIX01, v0.0.62,
are formally accepted in the C2 authorization. Historical delivery evidence and
limitations below retain their original scope; the new acceptance/C2 record follows.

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
  - [x] **C1 — Pangea: formally owner-accepted, including FIX01.**
  - [x] **C2 — Continents: formally owner-accepted.** Between two and four main landmasses.
  - [ ] **C3 — Archipelagos:** new continuous-arc implementation delivered for evaluation, with geographic shortcomings; no visual acceptance or independent audit yet. The first implementation remains rejected and reverted.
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
| WG-02-C1 | Tectonic Pangea and FIX01 natural secondary growth | v0.0.60 and v0.0.62 / `607dd9917b4cbf68664c4c86d88d240bd5dadbca` (FIX01) | Original verdict APPROVED WITH OBSERVATIONS; historical developer evidence and limits below | Formally accepted, including FIX01, in C2 authorization |
| WG-02-C2 | Multiple tectonic assembly and real Laboratory capability | v0.0.63 / `8e3836c46bcf9868bf85e1170e74e8ae34952ee4` | Historical delivery evidence retained; MINOR-04 and INFO-04 carried forward below | Formally accepted by owner in the original C3 authorization; acceptance retained after C3 rollback |
| WG-02-C3 | First delivery rejected and reverted; new design pending | Rejected v0.0.64 / `cf9d13f360c0a9a0581e93d199e3548f5e73b0ba`; restored v0.0.63 | Owner visual rejection; concise diagnosis and rollback verification below | Rejected; no alternative implementation authorized |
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

## WG-02-C2 experimental Continents delivery

### Acceptance and authorization

The owner explicitly and formally accepts LAB-WRAP-01 (v0.0.61),
WG-02-C1 Pangea (v0.0.60) and WG-02-C1-FIX01 (v0.0.62) in the C2 request.
This supersedes their publication-time pending statuses retained in historical
sections above; it does not rewrite their original checks or audit provenance.
MINOR-03 remains the non-blocking Pangea fallback observation, unchanged.
LAB-WRAP-01 minimum-zoom graphics cost and broader WG-02-D seed coverage remain
visible limitations, not silently resolved by acceptance.

C2 baseline: world-landmass, v0.0.62 /
`607dd9917b4cbf68664c4c86d88d240bd5dadbca`.
Delivery: v0.0.63. Commit:
`feat(worldgen): implement tectonic continents landmass generator`.
The exact publication SHA is reported with delivery and retained in Git rather
than recursively embedded in its own commit. This is a first experimental
implementation awaiting architectural review and owner visual calibration;
independent audit is not requested before that review. C2 is not formally closed.
No C3, RealEarth, Elevation or other layer is implemented or authorized here.

### Implementation and boundaries

- continents/ContinentsGenerator.cs and ContinentsProfile.cs: private multiple
  connected-nucleus assembly, unequal group quotas, competitive directional growth,
  soft space-aware secondary births, actual component validation and bounded recovery.
- shared/LandmassGrowth.cs: weighted path joining, pre-growth broadening,
  unrestricted island growth and graph distances used by this generator.
- shared/LandmassNoise.cs: a separate SampleContinents entry for independent C2
  controls, directly composing the existing periodic primitive. Pangea's original
  Sample body/evaluation order and diagnostic reflection name remain unchanged.
- LandmassLayer: existing WorldType switch invokes the real Continents generator.
  LaboratorySession changes only its capability predicate to enable this branch;
  no rendering, layout, inspection, camera or navigation implementation changes.
- Existing Landmass/Laboratory checks and directly affected documentation are
  updated. Two focused test files add real C2 regressions and diagnostic shape
  measurements. No project, package, binary schema or public CORE contract changes.

The [module guide](readme.md#experimental-continents-assembly-wg-02-c2) records the
algorithm, exact initial parameters, random/tie policy and criterion. Main
continents are maximal connected components containing at least ceil(10% of all
land). Final main count is 2-4, secondary components 0-6 with aggregate share at
most 5%, and total land 40-45% of actual Grid cells. Small islands cannot count
as continents. Existing Laboratory landmass IDs/counts include all components;
no new classification is inserted into LandmassData or its binary buffer.

Each initial group has 2-4 nuclei and an asymmetric, tectonic/noise-guided
assembly. Actual motion, compression, extension, shear, boundary distance and all
Mantle channels affect costs; connected plate regions are preferences, not whole
continents. Broad warp, multiple nuclei, unequal budgets and directional edge
costs create structural variation before fine coastal noise. Growth has no
territorial partition or continental-adjacency exclusion. Adjacent ocean is
eligible and frontiers can traverse existing land. Natural connections are never
cut; an all-united candidate is rejected intact. Secondary reserve is recalculated
against actual components and the remaining land budget; no independent-island
minimum, compensating archipelago, widened ocean band or global fill is used.
A maximum of 16 deterministic complete attempts supplies a candidate or fails.
CORE exclusively owns publication, progress, retry, rebuild and invalidation.

Pangea/FIX01, PangeaProfile, LandmassData, CORE, Grid, Tectonics, all frozen
profiles and all existing reference buffers/manifests remain untouched.
Normal INICIAR remains unavailable. Archipelagos and RealEarth remain unavailable
in both the real switch and Laboratory capability guard. No second renderer,
orchestrator, active world, save system or placeholder geography is introduced.

### Actual matrix, attempts and numerical evidence

The declared matrix is all Small/Medium/Large sizes with seeds 0, -1,
Int64.MinValue, Int64.MaxValue, 1, 2, 17, 42, 8675309, -2026: 30 distinct worlds.
All 30 pass the unchanged authorized geographic envelope. Their full buffers
match between traced real private attempts, the public generator, actual CORE
execution/rebuild and real Laboratory publication. No experimental C2 output is
frozen as a permanent binary reference.

| Observation | Actual result |
| --- | --- |
| Attempts | 42 actual production attempts: 30 accepted, 12 rejected because only one main continent remained; 23 worlds succeed first try, seven recover; maximum five attempts. Every rejected mask/report is retained. |
| Main components | Fifteen worlds have two, twelve have three, three have four; 78 main components total. |
| Land fraction | 40.320000-43.440000% of Grid cells. |
| Main / independent land | 96.529596-100% / 0-3.470404% of land; all inside 95-100% / 0-5%. |
| Independent islands | 0-3 observed, including ten worlds without independent islands; configured maximum remains six. |
| Initial versus final groups | Seventeen accepted worlds have natural group unions, nineteen net initial-group mergers. Each initial group's nuclei belong to one real final component. Thirteen worlds preserve all groups independently. |
| Unequal sizes | Main components range from 1,669 to 21,832 cells across sizes; per-world min/max counts are recorded, not confused with cross-size comparisons. |
| Shape descriptors | Main-component compactness 0.207394-0.508807; center-covariance elongation 1.067629-6.138372; outline/hull ratio 1.294496-1.687016; outline perimeter 370-1,654 unit edges; hull fill 0.707368-0.963666. These are measurements, not invented acceptance thresholds. |

Shape metrics use true Grid neighbors/centers and actual cell polygons. Outline
includes missing polar edges, while coastline counts only real land/ocean edges.
Longitude is cut at the largest unoccupied interval before covariance/hull work.
Medium/42 component 5 occupies all columns and is explicitly flagged; its planar
covariance/hull descriptions have cylindrical-cut limitations. Analytic interior
and polar single-hex fixtures verify perimeter, coastline, compactness and hull
semantics without changing production data. No shape threshold or physical
geological realism is claimed.

Controlled Small/0 ablations retain inputs, seed and all other parameters. Actual
land/ocean cells changed when removing just the named term:

| Removed contribution | Changed cells |
| --- | ---: |
| Regions | 7,048 |
| M motion | 5,222 |
| Compression | 334 |
| Extension | 6,047 |
| Shear | 270 |
| Boundary distance | 3,608 |
| Mantle potential | 3,830 |
| Mantle horizontal flow | 3,752 |
| Mantle signed vertical | 4,884 |
| Directional growth/drift | 1,028 |
| Broad noise | 4,268 |
| Fine coastal noise | 424 |

These controls demonstrate effective input/structural influence and avoid relying
only on fine noise. They do not independently prove Earth-like morphology;
removing a term can also change which bounded attempt passes. Exact masks,
component sizes and attempt traces remain available locally.

### Executed regressions and native evidence

| Check | Actual result |
| --- | --- |
| Landmass | 22/22 groups PASS; original 18 retained. All 30 C2 worlds, independent component BFS, full-word replay, immutable history/defensive copies, unchanged prerequisites, quotas, 12 ablations, bounded placement/unification failures and normal-profile retry; shape analytic fixtures pass. |
| Pangea/FIX01 | All 34 accepted full-buffer hashes and channel counts remain exact; total 1,439 -> 25 and original cases 287 -> 4 are preserved. No Pangea source/profile or reference change. |
| Tectonics | 38/38 groups PASS, including all 75 historical/integrated buffers and frozen profiles. |
| Grid | Full V01-V06 PASS: 145,000 cells; 1,160,000 independent geometry BFS plus 1,160,000 Grid API BFS comparisons; 10/10 CORE integration groups. |
| Laboratory / menu | 35/35 and 16/16 PASS; Pangea and Continents use real manual execution/views; unsupported types cannot publish; INICIAR unchanged. |
| Isolated Mantle auditor | 15/15 original files, 60/60 bindings, 2,900,000 words and 29 source fingerprints PASS, without regeneration. |
| Solution | Nine projects built Debug and Release; zero warnings/errors; Game display version v0.0.63 in both configurations. |
| Real graphics | 150/150 native OpenGL captures: every declared world in land/ocean, components, coasts, tectonic plates and statistics/selection. Full Laboratory buffer hashes match headless results. Buffer names/publications remain stable across views; canonical picking, menu return and production graphics disposal pass programmatically. |

The native host runs the actual EvolveWindow.Run event loop with real default
LaboratorySession, manual three-stage progression and existing renderer. It uses
one hidden native window and an offscreen framebuffer, OpenGL 3.3 / NVIDIA GeForce
RTX 3050 Laptop / driver 592.00. No synthetic geography is injected. Representative
two-, three- and four-continent captures and detailed/statistical views were
inspected. This is developer graphics evidence, not manual native input/DPI,
physical driver-memory reclamation, independent audit or owner visual acceptance.

All 12 rejected attempts also have clearly labeled diagnostic images/metrics
from actual private masks; they never become published Laboratory results.
Their different diagnostic palette is not confused with the native screenshots.
Large/8675309 retains its four rejected attempts before the fifth passes; these
unfavorable outcomes and their generation cost are not hidden by the accepted map.

### Measured costs and limitations

Final headless run: .NET 10.0.13, Windows 10.0.26300, x64, Intel family 6/model
154/stepping 3, 16 logical processors. One Small/42 execution warms the C2 path.
One Landmasses RunNext is timed per case after real prerequisites, including all
internal failed attempts, checked codec and CORE publication. BFS, shape metrics,
hashing, report serialization and replay are excluded. Thread allocations are
cumulative, not peak memory; forced-GC retained deltas include runtime noise.
Each size has ten distinct-seed observations, not a repeated statistical benchmark.

| Size | Mean time ms (observed range) | Mean allocated bytes (observed range) |
| --- | ---: | ---: |
| Small | 118.974 (70.453-215.416) | 13,921,357 (8,258,968-25,242,864) |
| Medium | 273.430 (183.233-522.769) | 31,426,308 (18,170,656-55,691,752) |
| Large | 598.521 (320.639-1,496.735) | 61,900,822 (32,167,272-154,585,736) |

Large/8675309's five internal attempts explain the largest measured sample.
No universal speed, memory threshold or all-Int64 success claim follows. The
current shapes can remain compact, touch polar limits, wrap horizontally or
contain inland water. Existing narrow straits are not automatically defects.
The owner must decide whether the requested very high structural irregularity
is aesthetically sufficient or needs calibration. No accepted Pangea result is
recalibrated to obtain these Continents examples. MINOR-03 and C3 remain untouched.

### Evidence locations and reproduction

Ignored local output/continents-c2/ contains:

- matrix-initial/: all 42 private attempts, full masks, nuclei/final group IDs,
  success/failure and per-case public-generator costs; none omitted.
- headless-verified/: final complete C2/Pangea measurement CSVs, ablations,
  component shape JSON and environment; headless-verified.log records 22/22.
- native-evidence-final/: all 150 actual Laboratory PNGs, checks.json, environment,
  SHA-256 image index and visual-index.md covering every case.
- rejected-review/: twelve clearly labeled diagnostic maps and rejected metrics.
- profile.json, performance-summary.json and ignored diagnostic/native/review
  sources; earlier smoke/intermediate reports/logs remain available for provenance.
- Individual Grid/Tectonics/Laboratory/menu/Mantle and Debug/Release logs.

The native harness's first run hit a local CSV-column indexing error before any
case generation; its failed log is retained and the corrected local tool succeeds.
No production workaround or changed numerical result was used. No screenshots,
large raw results or experimental tool projects enter the repository.

Permanent headless reproduction from the root, PowerShell:

```powershell
dotnet build .\Evolve.sln --configuration Debug
dotnet build .\Evolve.sln --configuration Release
dotnet run --project .\tests\worldgen\landmass\Evolve.WorldGeneration.Landmass.Checks.csproj --configuration Release --no-build -- --report .\output\continents-audit
dotnet run --project .\tests\worldgen\tectonics\Evolve.WorldGeneration.Tectonics.Checks.csproj --configuration Release --no-build
dotnet run --project .\tests\worldgen\grid\Evolve.WorldGeneration.Grid.Checks.csproj --configuration Release --no-build
dotnet run --project .\tests\laboratory\Evolve.Laboratory.Checks.csproj --configuration Release --no-build
dotnet run --project .\tests\menu\Evolve.Menu.Checks.csproj --configuration Release --no-build
dotnet run --project .\tests\worldgen\tectonics\audit\Evolve.Mantle.BinaryAudit.csproj --configuration Release --no-build -- .\tests\worldgen\tectonics .\output\continents-mantle-audit
dotnet run --project .\game\Evolve.Game.csproj --configuration Release --no-build
git diff --check
```

Use new report destinations. Actual builds used --no-restore. Unchanged regression
runners used --no-build --no-restore; Landmass rebuilt with --no-restore and the
same --report option for the retained final report. Native/diagnostic tools are
local optional evidence hosts, not permanent test dependencies. No reference-export
or regeneration option was invoked. Final source/scope and relative-link/anchor
checks are recorded with delivery.

Manual visual review: select CONTINENTS in LAB; run Grid, Tectonics and Landmasses
one stage at a time. Compare Small/2 (two), Small/0 (three) and Medium/0 (four)
main components, plus all declared cases and rejected diagnostics. Inspect all
three Landmass views and Tectonics, polar/seam behavior, camera/selection and
statistics. Main-component classification belongs to the generator/report, while
the UI shows actual canonical landmass components. Do not infer C2 acceptance
from passing numerical checks or automatically request audit before calibration.

### Mandatory cleanup after WG-02-D acceptance

When WG-02-D has finished and been formally accepted, its closure must remove
obsolete test results, captures, temporary reports, experimental files, temporary
binary buffers and validation tools specific to these increments that are no
longer needed. Review dependencies first and preserve permanent regressions,
required reference vectors/manifests, frozen profiles and any still-needed audit
evidence. Keep the necessary evidence until the current audits finish. No such
cleanup occurs in C2, and no unrelated retained references are deleted now.

## WG-02-C3 visual rejection and rollback

The owner rejects the complete visual result of v0.0.64 /
`cf9d13f360c0a9a0581e93d199e3548f5e73b0ba` and authorizes its ordinary Git revert.
There were no later local or remote commits or working-tree changes to preserve.
The rejected commit contains only C3 and its direct documentation/test integration.
The accepted baseline is v0.0.63 /
`8e3836c46bcf9868bf85e1170e74e8ae34952ee4`. C2 remains formally owner-accepted;
older pending-review statements above are historical delivery records.
C3 is pending a new architectural design, not implemented or accepted.
No alternative generator or subsequent increment is authorized by this rollback.

### Concise diagnosis from existing evidence

Inspection used the rejected source, existing 30-world traces/measurements,
66 native captures and source overlays; no new C3 generation or experimental variation was run for diagnosis.

| Hypothesis | Evidence and conclusion |
| --- | --- |
| Individual islands instead of a common archipelago structure | Confirmed mechanism: independent seed patches and shape-noise streams, followed by component expansion. Real source fields/costs were shared, but there was no common island-arc backbone or ordered growth along a curve. |
| Excess nuclei | 60-80 births were planned; successful worlds retained 47-73 nuclei, mean 62.13, for 7-8 final families. Count/mechanism confirmed; the amount of visual damage attributable to count alone was not isolated. |
| Excess displacement from convergence | MaximumNucleusOffset=0.20*Rows allowed 20/30/40 normal steps; all 30 worlds reached that limit. MaximumLandSourceDistance=0.30*Rows allowed 30/45/60-cell source belts. Confirmed broad placement; offsets could cross other plate regions. Proximity bounds did not ensure a narrow coherent arc. |
| Excess separation preference | BirthClearanceWeight=6 favored free ocean and distance from prior nuclei, versus room=1 and jitter=0.2. This was explicit repulsion rather than ordered spacing along a common island structure. Confirmed preference; its standalone causal share is unmeasured. |
| High proximity penalty | CrowdingCostWeight=8 gave a growth multiplier of 5 at distance one from another island, tending to 1 far away. Confirmed anti-contact pressure, with further whole-candidate merger rejection. It was not a permanent ocean exclusion mask. |
| Budget priority over geographic structure | The total land target was allocated before an arc structure existed; patches were sorted by descending budget and expanded until the exact target. Of 31,539 rejected local records, 30,792 (97.6%) cite the temporary 2.5% birth-component budget cap. Confirmed numerical pressure, without an arc-specific objective. |
| Insufficient coherence metrics | Family identity used dominant nucleus lineage plus a water-gap connectivity graph (limits 15/22/29 cells). Source identity, component counts and coastal shape metrics did not measure arc curvature, along-curve ordering, tangent alignment or transverse dispersion. Confirmed validation gap. |
| High recovery cost | 161 complete attempts included 131 rejections. Recorded mean generation times were 0.816/1.752/1.629 seconds for Small/Medium/Large; cumulative managed allocation reached 1.458 GB in one sample. These are previous measured costs, not peak memory or new benchmark results. |

Convergent sources and physical curve continuity were genuine. Segment selection
weighted cylindrical spread 2, convergence 0.5 and length 0.6, using representative
cells rather than an ordered arc parameterization. Nuclei then sampled source
edges independently and moved normal to them. DirectionalGrowthWeight=0.3 used
the closest source tangent only in local step costs (factor 1-1.3, unsigned
parallel alignment). It did not enforce global arc progression. The existing
source-direction removal changed 7,842 classifications in Small/17, proving
sensitivity, not successful arc formation; recovery also changes later random
consumption, so it does not isolate a percentage of the visual effect.

The confirmed structural mismatch explains why numeric tests could pass while
the requested visual result failed. Relative causal contributions and the minimum
necessary replacement structure remain architectural questions. No claim of
physical geological realism or infeasibility of the approved profile follows.

### Retained observations

- MINOR-03: Pangea's alternative SelectNuclei does not revalidate minimum separation
  and maximum extent. Non-blocking, unchanged; not resolved by rollback.
- MINOR-04: ContinentsProfile permits MinimumContinentShare outside the approved
  10%; the production profile complies. Decide during WG-02-D whether to fix it
  or retain an explicitly authorized experimental parameter. Still pending.
- INFO-01: retain the LAB-WRAP-01 minimum-zoom graphics-cost observation.
- INFO-02: retain broader statistical seed evaluation for WG-02-D.
- INFO-04 (C2): record Continents recovery cost and broaden statistical evaluation
  during WG-02-D. The owner supplied this wording for v0.0.63 /
  `8e3836c46bcf9868bf85e1170e74e8ae34952ee4`. Non-blocking and pending; this is
  distinct from historical Tectonics INFO-04 about hardware-dependent GPU cost.
- Other earlier observations and their audit-specific dispositions remain intact;
  none is closed or reinterpreted by this rollback. The existing mandatory cleanup
  after formal WG-02-D acceptance remains in force.

### Reversion and local cleanup

Commit message: `revert(worldgen): remove rejected archipelagos generator`.
The explicit owner authorization restores VERSION to v0.0.63, an exception to
the normal increment rule. History is preserved; no reset, force-push or merge.
All production/test/project files return to the accepted C2 baseline. C3's three
production files, dedicated checks, C3-added hash fixture, dispatch/capability,
shared noise entry and implementation documentation are removed. Current-status
documentation retains C2 acceptance and this brief rejection/diagnosis record.

After diagnosis, only output/archipelagos-c3/ was recursively removed: 3,148 files,
1,289,630,344 bytes. Its resolved absolute path and absence of reparse points were
verified first. All 5,869 other output evidence files retained their size and
modification time, including Pangea/Continents material needed by WG-02-D.
Restoration validation logs are separate new rollback evidence; no rejected
captures, generators or experiment artifacts were relocated or retained there.

### Rollback verification

All following results were actually executed on the restored implementation:

| Check | Result |
| --- | --- |
| Production, checks, projects and VERSION | Identical to accepted `8e3836c46bcf9868bf85e1170e74e8ae34952ee4`; only five current-status documents differ. |
| Landmass | 22/22 PASS; all 34 Pangea FIX01 hashes match the unchanged fixture; all 30 Continents hashes match the preserved accepted C2 measurement CSV. |
| Laboratory | 35/35 PASS; only Pangea and Continents enable Landmasses; Archipelagos/RealEarth remain unavailable. |
| Tectonics / menu | 38/38 and 16/16 PASS. |
| Grid | V01-V06 PASS; 145,000 cells; 1,160,000 geometry BFS and 1,160,000 Grid API BFS comparisons, with existing integration checks. V07 benchmark not rerun: Grid is unchanged. |
| Mantle binary audit | 15/15 original files, 60/60 bindings, 2,900,000 complete float words and 29 source fingerprints PASS; no regeneration. |
| Solution Debug / Release | Nine projects; zero warnings/errors; Game informational version v0.0.63 in both. |
| Documentation / whitespace | 59 Markdown documents, 385 relative links and 52 heading links verified; git diff --check and staged whitespace check PASS. |

New rollback logs are local in output/archipelagos-revert-validation/.
Exact build/runner commands from the repository root:

```powershell
dotnet build .\Evolve.sln --configuration Release --no-restore
dotnet build .\Evolve.sln --configuration Debug --no-restore
dotnet run --project .\tests\worldgen\landmass\Evolve.WorldGeneration.Landmass.Checks.csproj --configuration Release --no-build --no-restore -- --report .\output\archipelagos-revert-validation\landmass
dotnet run --project .\tests\laboratory\Evolve.Laboratory.Checks.csproj --configuration Release --no-build --no-restore
dotnet run --project .\tests\worldgen\tectonics\Evolve.WorldGeneration.Tectonics.Checks.csproj --configuration Release --no-build --no-restore
dotnet run --project .\tests\menu\Evolve.Menu.Checks.csproj --configuration Release --no-build --no-restore
dotnet run --project .\tests\worldgen\grid\Evolve.WorldGeneration.Grid.Checks.csproj --configuration Release --no-build --no-restore
dotnet run --project .\tests\worldgen\tectonics\audit\Evolve.Mantle.BinaryAudit.csproj --configuration Release --no-build --no-restore -- .\tests\worldgen\tectonics .\output\archipelagos-revert-validation\mantle-audit
git diff --check
```

Use fresh report destinations when repeating; first restore Evolve.sln on a fresh
checkout. Hash comparison used tests/worldgen/landmass/pangea-fix01.csv and the
preserved output/continents-c2/headless-verified/continents-measurements.csv.
No new C3 generator, experimental variation or graphical capture was executed.

## New WG-02-C3: continuous tectonic arc-field delivery

Authorized base: v0.0.63 / 0fbf441aef125e0dc47b1b41e88b44cd9279c7f3,
revert(worldgen): remove rejected archipelagos generator. This is a fresh method,
not recovery/adaptation of the visually rejected generator. The owner explicitly
authorizes one integrated implementation and visual evaluation at v0.0.64.
Commit: feat(worldgen): generate archipelagos from continuous tectonic arc fields.
The complete publication SHA is delivered externally and available in Git history.
No merge, C4, D, RealEarth, elevation or pending-observation fix is included.

### Implementation and scope

The three new production files are archipelagos/ArchipelagosGenerator.cs,
archipelagos/ArchipelagosProfile.cs and archipelagos/TectonicArcField.cs. The last
isolates necessary ordered-trajectory reconstruction/integration, not an island
generator framework. Shared LandmassNoise gains only a separate periodic
ArcDeformation entry; accepted Pangea/Continents bodies are unchanged.
LandmassLayer dispatch and LaboratorySession capability guard enable real
Archipelagos through existing CORE contracts and existing Laboratory views.
LandmassData, Grid, Tectonics, CORE, frozen profiles and retained vectors are unchanged.

Actual plate-pair boundary sides are followed through exact shared corner
vertices derived from Grid geometry, with cylindrical unwrapping. Formation is
sourced only by real convergent/Mixed edges. Nonconvergent real edges may connect
a trail but have zero source intensity. Smoothed real convergence, ordered
longitudinal position, transverse falloff, local tangent/bending, variable width,
periodic multiscale deformation and real dynamics channels produce whole-arc
fields. Quadrature nodes integrate trajectories; they are not independent island
nuclei. Signed concentrations/depressions combine before positive formation;
a smooth common coastal factor precedes the single global coverage threshold.
No filler islands, patch growth, forced ocean barriers, post-generation cutting,
or numerical island-count/maximum-share acceptance gates exist.

The [module guide](readme.md) records every tested profile default and the exact
construction responsibilities. The profile is experimental, not numerically
frozen. Thirty cases use ten signed seeds across Small/Medium/Large. Every
technical matrix case also independently checks maximal topology and repeats
execution after CORE rebuild, preserving preceding and historical publications.
Read-only reflection inspects the real private construction scratch and verifies
its entire candidate equals the actual published result; no public mutator or
second generation implementation is introduced.

### Measured geographic outcome: objective not achieved

| Size | Land coverage | Independent land components | Largest component / all land | Real source trails |
| --- | --- | --- | --- | --- |
| Small | 35.375-39.205% | 132-196 | 19.63-69.49% | 15-23 |
| Medium | 35.964444-39.22% | 144-221 | 19.56-55.16% | 16-26 |
| Large | 35.04375-39.99125% | 182-249 | 11.78-64.41% | 18-26 |

The 20-60 islands and 8% size references are exceeded in all thirty cases.
Source-trail counts are not a demonstrated count of coherent geographic families;
no claim of 4-8 archipelago groups is made. These references remain soft; no
artificial mechanism is added to force them. More importantly, the fundamental
absence of continental identity is NOT achieved. No sampled world is declared
globally satisfactory or owner-approved. Medium/0 has a smaller largest share
than Small/-2026, but still exceeds the intended structure.

The structural report measures 622 ordered source trails. Mean occupied
longitudinal-bin fraction is 0.9200 and mean longest occupied run / bins is 0.8642;
these are diagnostic bins, not proof of geological continuity. For 2,199 islands
of at least eight cells, unweighted mean squared principal-axis/tangent alignment
is 0.7516. Planar cuts are flagged as ambiguous when every column is occupied.
Across worlds, 49.36-68.86% of land lies within two local kernel widths; average
normalized transverse distance ranges 1.5070-2.0061. Thus source support and some
orientation exist, but do not establish the requested geographic archipelagos.
Largest ocean components contain 81.09-97.34% of water and maximum ocean-interior
neighbor distances are 14-50 cells. Shape JSON includes per-island sizes,
compactness, outline/hull ratios, elongation and coastal counts without invented
acceptance thresholds or claims of physical realism.

Broad overlapping fields needed for 35-40% coverage reconnect concentrations;
near-zero thresholds and the shared coastal factor leave numerous tiny fragments.
Deepening formation depressions in an earlier five-case study rejected all five
complete candidates for insufficient positive coverage. Those failed outcomes,
profiles and preliminary studies remain local; no quota-completing islands hide
them. The early scratch-coordinate study had mismatched pre-recovery diagnostics
and is not final evidence; verified reports explicitly bind scratch to publication.

Ten controlled ablations retain complete outcomes. In Small/0, removing motion
changes 7,513 density values but zero final classifications. Compression/extension/
shear/potential/flow/vertical change 2/4/2/4/2/2 classifications respectively.
Curvature removal produces a bounded coverage failure. Deformation removal
changes 1,338 classifications; removing longitudinal depressions changes 7,471.
These demonstrate field dependence and its limitations, not successful formation.

### Time and managed allocations

The verified suite runs its matrix serially after one Small/0 warm-up. Timing
covers production CORE RunNext plus its validation/publication; diagnostics, BFS,
replay and report serialization are outside the measurement. Current-thread
allocation includes CORE and Stopwatch instrumentation, not retained or peak
memory. Results are one observation per world, not universal thresholds:

| Size (10 cases) | Mean / min-max milliseconds | Mean allocated bytes | Allocation min-max bytes | Total attempts |
| --- | --- | --- | --- | --- |
| Small | 215.893 / 177.216-345.877 | 20,899,630.4 | 17,526,784-31,453,584 | 12 |
| Medium | 470.799 / 365.983-629.777 | 33,126,538.4 | 26,286,008-41,885,688 | 14 |
| Large | 875.654 / 749.317-1,381.140 | 44,686,834.4 | 41,505,272-63,066,216 | 11 |

Thirty successful outputs required 37 complete attempts, with seven coverage
rejections and at most two attempts in the sampled worlds; the configured cap is
three. Replay and the ten ablations are separate from this count. Environment:
Windows 10.0.26300, X64, .NET SDK 10.0.402/runtime 10.0.13, processor identifier
Intel64 Family 6 Model 154 Stepping 3 GenuineIntel, 16 logical processors exposed.
WMI processor-name access was unavailable. No peak memory or hardware-independent
performance claim is made. Exploratory/capture-host timings are not benchmark evidence.

### Native evidence and visual limitations

Ignored output/archipelagos-c3/native-gallery contains thirty actual OpenGL
Laboratory captures: seeds 0/17 at each size, five existing views per world.
The local host reuses accepted C2 capture infrastructure, runs the actual
EvolveWindow event loop, generates Grid/Tectonics/Landmasses manually via the
production session, and compares the full publication hash to the headless matrix.
It checks canonical selection, zoom, unchanged publication/buffer identities on
view changes, menu return and production renderer disposal at close. It does not
inject geography. GPU: NVIDIA GeForce RTX 3050 Laptop GPU, OpenGL 3.3.0 NVIDIA 592.00.

The five source/field/final comparisons in final-comparisons contain fifteen
separate diagnostic plots using actual Grid geometry and the exact replayed
candidate. They are NOT native UI captures; the formation-density display uses a
logarithmic color scale for legibility and is not elevation. Four worlds overlap
the native sample. Thirty native plus fifteen diagnostic images are final evidence;
eleven unfavorable preliminary maps remain, with redundant exploratory PNGs removed.
CSV/profile/failure evidence is retained. No evidence images or tools enter Git.

The six native final land views and representative field/source/selection views
were inspected. Continental unions and tiny fragments remain visible. Minimum-zoom
Grid lines reduce readability in Large; existing INFO-01 is not resolved. Native
mouse/keyboard, DPI, minimizing/restoring, physical GPU memory release and owner
esthetic acceptance are not asserted by this programmatic offscreen check.

### Acceptance and retained observations

C3 remains open: implemented for evaluation with a documented geographic failure,
not formally accepted. Architecture and owner visual review precede any independent
audit request. MINOR-03, MINOR-04, INFO-01, INFO-02 and C2 INFO-04 remain pending
with the exact dispositions recorded above. Pangea, FIX01 and Continents acceptance
and fingerprints are unchanged. The mandatory final cleanup policy remains in
force after WG-02-D acceptance. No following increment is started.
### Executed verification

| Verification | Actual result |
| --- | --- |
| Landmass | 26/26 technical groups PASS; 30 new field worlds and immutable rebuild/replay; all original C1/C2 checks retained. Geographic shortcomings above remain open. |
| Accepted output preservation | 34/34 Pangea FIX01 and 30/30 Continents SHA-256 values match original retained references exactly. |
| Tectonics / Laboratory / menu | 38/38, 35/35 and 16/16 PASS. |
| Grid | V01-V06 PASS; 145,000 cells; 1,160,000 independent geometry BFS and 1,160,000 Grid API BFS comparisons; ten real integration groups retained. V07 performance is unchanged and was not rerun. |
| Mantle binary audit | 15/15 original buffers, 60/60 bindings, 2,900,000 complete float words and 29 source fingerprints PASS; no regeneration. |
| Solution Debug / Release | Nine projects, zero warnings/errors; Game informational version v0.0.64 in both. |
| Native Laboratory | 30/30 captures/checks, six actual worlds; full hashes equal headless publications. Programmatic offscreen evidence, not manual owner acceptance. |
| Protected source | CORE, Grid, Tectonics, LandmassData, Pangea, Continents, definitions, State/Saves and EvolveWindow identical to the clean baseline. |

Reports, environment, exact commands, hashes and local capture/inspection source
are in ignored output/archipelagos-c3/. Failed preliminary ablation assertions
were investigated, not silently presented as passing runs: motion affects the
field but not Small/0 membership, now explicitly measured. Earlier intermediate
reports are not the verified final matrix. Final evidence uses verified/ and
landmass-verified.log. Final serial generation timings precede the other heavy
regression/capture processes.

Commands actually executed from the repository root (use new report destinations
for repetition and restore the solution first on a clean checkout):

```powershell
dotnet build .\Evolve.sln --configuration Release --no-restore
dotnet build .\Evolve.sln --configuration Debug --no-restore
dotnet run --project .\tests\worldgen\landmass\Evolve.WorldGeneration.Landmass.Checks.csproj --configuration Release --no-build --no-restore -- --report .\output\archipelagos-c3\verified
dotnet run --project .\tests\worldgen\tectonics\Evolve.WorldGeneration.Tectonics.Checks.csproj --configuration Release --no-build --no-restore
dotnet run --project .\tests\worldgen\grid\Evolve.WorldGeneration.Grid.Checks.csproj --configuration Release --no-build --no-restore
dotnet run --project .\tests\laboratory\Evolve.Laboratory.Checks.csproj --configuration Release --no-build --no-restore
dotnet run --project .\tests\menu\Evolve.Menu.Checks.csproj --configuration Release --no-build --no-restore
dotnet run --project .\tests\worldgen\tectonics\audit\Evolve.Mantle.BinaryAudit.csproj --configuration Release --no-build --no-restore -- .\tests\worldgen\tectonics .\output\archipelagos-c3\mantle-audit
git diff --check
```

Current changed-file inventory: root README.md/VERSION; LandmassLayer.cs,
shared/LandmassNoise.cs, the three archipelagos/ source files and Landmass
readme.md/roadmap.md; engine/worldgen/roadmap.md; LaboratorySession.cs and the
Laboratory guide; LaboratoryCheckEntryPoint.cs, LaboratoryLandmassChecks.cs and
their test guide; tests/readme.md; LandmassCheckEntryPoint.cs,
LandmassContractChecks.cs, the new ArchipelagosGenerationChecks.cs and the
Landmass test guide. No project, binary/vector/manifest, menu, renderer or window
source changes are included. Publication remains only origin/world-landmass.
Additional read-only field inspection confirms near-zero thresholds in five
representative worlds: Small/0 threshold 3.796438590365157e-9 versus maximum
density 0.1329763151695805; Large/0 threshold 1.4765975870320754e-9 versus
0.302194597751317. Respectively 7,075 of 7,513 and 31,993 of 33,470 positive
cells are admitted. Weak field tails can therefore join strong concentrations.
A final joint exploratory profile (CoastBias=0.6, FormationBias=0.15,
WidthFraction=0.065; all other controls unchanged) reduces five sampled worlds
to 45-71 components but leaves largest shares of 38.83-77.85%. It is not adopted:
changing three parameters together does not isolate causal contributions, and
meeting island-count references more closely does not solve continental identity.
Its CSV/profile/structure evidence remains in output/archipelagos-c3/positive-area/;
no extra images were generated. No further calibration or alternative method is
presented as approved.

Final documentation validation: all 59 Markdown documents, 387 relative links
and 52 heading links checked, with no missing paths/anchors. Whitespace checks
pass. No claim of independent audit or owner acceptance is made.