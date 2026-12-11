# WG-02: Landmass generation roadmap

**Repository:** `fgabo404/Evolve`

**Registration branch:** `world-tectonics`

**Registration baseline:** `v0.0.56` / `abfdf62a83d613e099046812c05c1f0df2135889`

**Status:** WG-02-A/B, MINOR-01/MINOR-02 corrections, LAB-WRAP-01, C1 Pangea and FIX01 are formally owner-accepted. C2 Continents is formally owner-accepted at v0.0.63. Earlier C3 implementations were visually rejected and reverted. In the C4 authorization, the owner formally accepts the final C3 implementation and residual FIX01 following the favorable independent verdict without blockers. Production retains v0.0.65's approved 1.80 design; structural alternatives A/B/C remain discarded. The D authorization formally accepts C4 and its favorable independent audit without new observations or blockers, closing all of C. WG-02-D is authorized for v0.0.67 technical validation, pending independent audit and formal owner acceptance. WG-02 and its cleanup are not formally closed or executed.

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
- [x] **WG-02-C — Individual generation: all four increments formally owner-accepted**
  - [x] **C1 — Pangea: formally owner-accepted, including FIX01.**
  - [x] **C2 — Continents: formally owner-accepted.** Between two and four main landmasses.
  - [x] **C3 — Archipelagos: formally owner-accepted, including residual FIX01.** Production 1.80 retained; structural alternatives A/B/C discarded.
  - [x] **C4 — Extensibility for future world types: formally owner-accepted in the D authorization.**
- [ ] **WG-02-D — Validation and final closure:** v0.0.67 technical validation delivered (900/900 new worlds and 94/94 reference hashes); independent audit, observation disposition and formal acceptance pending.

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
| WG-02-C3 (first attempt) | First delivery rejected and reverted; historical record | Rejected v0.0.64 / `cf9d13f360c0a9a0581e93d199e3548f5e73b0ba`; restored v0.0.63 | Owner visual rejection; concise diagnosis and rollback verification below | Rejected; no alternative implementation authorized |
| WG-02-C3 / FIX01 (final implementation) | Hierarchical compression-guided Archipelagos and bounded residual recovery; production 1.80 retained | v0.0.64 / `0abf9f4a5584c36eb50338ffe09444e0636111d5`; v0.0.65 / `191b834a188d4f4be62e02ecb13a283c8c278307` | Favorable independent verdict without blockers, reported by owner; MINOR-05 retained for D | Formally accepted in C4 authorization; later structural alternatives A/B/C discarded |
| WG-02-C4 | Existing extension boundary documented and validated; no source refactor necessary | v0.0.66 / `cb0584f7d6624f629dc08cf0dd23dfa581a421ad` | Favorable independent audit without new observations/blockers, reported by owner in D authorization; original C4 evidence below retained | Formally accepted in D authorization; all of C closed |
| WG-02-D | Final validation, observation recommendations and exact deferred-cleanup inventory; no production algorithm changes | v0.0.67 / `test(worldgen): complete landmass final validation`; publication SHA delivered with commit | 900/900 new worlds, 94/94 reference hashes and all existing regressions PASS; independent audit pending | Pending; observation recommendations are not formal disposition, no final cleanup or layer closure |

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

## Second C3 rejection and compression-guided experiment

The owner visually rejects continuous-field v0.0.64 /
32805b85af40878918f2ff0987f0e447a35e161b: 132-249 land components,
continental-size unions and weak compression sensitivity (two changed land/ocean
classifications in the reported ablation, versus 1,338 for deformation).
The normal revert restores the clean v0.0.63 production baseline. Its components,
tests, integration and temporary evidence are removed; history remains in Git.
Commit: revert(worldgen): remove rejected continuous archipelago fields.
The explicit owner instruction restores v0.0.63 without a version increment.

A new compression-guided connected-growth strategy is authorized only as an
isolated local experiment. It must use published compression and real convergent
sources, with noise secondary; no global density selection, filler islands,
post-growth cuts or artificial ocean barriers. The owner-specified case is
Small/-1560842622393740912. Results must be visually reviewed before any production
integration or v0.0.64 publication. Archipelagos remains unavailable in production.
C3 is not accepted; C4/D are not started. All pending observations and the final
WG-02 cleanup policy remain unchanged. Pangea/FIX01 and Continents are preserved.

## WG-02-C3 approved hierarchical integration (v0.0.64)

The owner explicitly approves the geographic design of fine-calibration variant
C, intensity 1.80, with favorable architectural assessment. This ends aesthetic
experimentation and authorizes integration from c1150750208df86f44814cff31471689a77edf08.
It does not accept C3 technically or close this increment. Earlier rejected
attempts and rollback records above remain historical, not current capability.

Commit: `feat(worldgen): integrate compression-guided hierarchical archipelagos generator`.
The complete delivery SHA is reported with publication and retained by Git.
The production files are ArchipelagosGenerator.cs, ArchipelagosProfile.cs,
ArchipelagosGrowthDeformation.cs and ArchipelagosOceanTopology.cs under
archipelagos/. Existing LandmassLayer dispatch and Laboratory capability guards
are extended; no renderer, codec, CORE, Grid, tectonic or accepted-generator
algorithm changes. Test adaptations follow real capability changes.

Parameters and numerical order are preserved: 20 parents, six children each,
unequal budgets, compression 16, Coastal settings, deformation 1.80, 35-40%
coverage, existing target-relative component cap, prospective ocean/union
validation, twelve alternatives and existing optimization. Diagnostic collections,
trial hashing, ablation switches and alternative profiles stay out of production.
No new calibration, artificial top-up, post-growth cut or special seed behavior.

| Verification | Actual result |
| --- | --- |
| Approved C equivalence | 15/15 hashes; complete published buffers equal to the independent experimental code. |
| Expanded matrix | 28/30 valid: Small 8/10, Medium 10/10, Large 10/10. All 28 published buffers equal the prototype. |
| Coverage blockers | Small/Int64.MinValue 34.98%, Small/8675309 34.905%; both exhaust twelve alternatives and fail equally in the prototype. No candidate is published. |
| Landmass checks | 23/24, exit 1. All 22 preceding groups plus new invalid-input group PASS; the expanded matrix group FAILS on those two coverage cases. |
| Geography/lifecycle | All 28 published worlds: independent canonical seam-aware BFS, coast queries, component cap, no enclosed non-polar oceans, immutable historical data and exact rebuild PASS. Failed retries preserve inputs and pending later stages. |
| Accepted outputs | All 34 Pangea FIX01 and 30 Continents hashes preserved. |
| Laboratory / menu / Grid | 35/35, 16/16 and V01-V06 PASS; both sets of 1,160,000 independent BFS comparisons preserved. |
| Tectonics | 38/38 groups PASS, frozen profiles/buffers and integrated atomicity unchanged. |
| Mantle binary audit | Fifteen original buffers, sixty bindings and 2,900,000 words PASS; no reference regeneration. |
| Native Laboratory | 15/15 real OpenGL FBO captures across Small/Medium/Large; three Landmass views, inspection/coverage, zoom/pan, canonical repeated selection, stable publications/buffer names, menu return and programmatic graphics disposal PASS. |
| Solution | Nine projects, Debug and Release, zero errors/warnings; actual Game informational metadata v0.0.64. |

Technical acceptance is BLOCKED by the expanded coverage failures. The profile
is unchanged; no automatic acceptance, new calibration or C4 authorization is
inferred. Architectural review and subsequent independent audit remain pending.
Native captures are programmatic, not owner/manual pointer/DPI approval or proof
of driver physical-memory release. INFO-01 and prior native limitations remain.

Generation costs (single warmed RunNext sample, all cases, cumulative thread
bytes): Small 969.83 ms / 46.25 MB; Medium 917.84 ms / 46.43 MB; Large
2640.90 ms / 131.99 MB. Includes CORE; excludes prerequisites, BFS, hashing,
replay and rendering. Not peak/retained memory or hardware-independent criteria.
The [single experiment/integration report](../../../../output/archipelagos-compression-c3/report.md)
retains exact CSVs, full comparison source, environment, commands and native
captures. No output evidence is retired before WG-02-D acceptance.

MINOR-03, MINOR-04, INFO-01, INFO-02 and C2 INFO-04 remain pending exactly as
recorded above. This integration does not resolve or reinterpret them.

### Owner-mandated final cleanup after WG-02-D

Only AFTER audit, validation and formal owner acceptance of WG-02-D: remove the
entire active output/ tree, experimental projects, temporary/phase-specific
checks, diagnostic/comparison/reproduction tools, captures, temporary metrics,
buffers/reports/test results, builds, caches and regenerable files. Remove stale
project/solution/document references and review related .gitignore/.gitattributes
rules. Keep only production essentials and indispensable dependencies of other
phases. Identify unrelated permanent tests before deleting anything (including
CORE, Grid, frozen tectonic/profile references, Laboratory and menu regressions).
Git retains history. This instruction is recorded now; no final cleanup occurs
in C3, and it does not authorize advancing C4/D.

## WG-02-C3-FIX01 residual recovery (v0.0.65)

Owner authorization is limited to correcting the two v0.0.64 coverage failures,
baseline 0abf9f4a5584c36eb50338ffe09444e0636111d5. The geographic 1.80 profile
remains approved and unchanged; no new aesthetic calibration is performed.
Commit: `fix(worldgen): recover residual archipelago land coverage`.
The complete publication SHA is reported with delivery and retained in Git.

ArchipelagosGenerator preserves all original early returns and keeps the best
private candidate if all twelve alternatives fail. Only then does the private
ArchipelagosResidualGrowth partial implementation evaluate actual coastal edges,
ranked by the original compression/noise costs and approved deformation. One-cell
connected proposals use the same component cap/union rule and existing prospective
ocean validator; a pre-existing enclosed ocean rejects recovery rather than being
filled. No new nuclei, random draws, cutting, exclusion barriers or parameter changes.
The pass considers each ocean cell at most once and stops at the missing minimum
budget. Failure discards private progress and preserves CORE atomicity.

| Criterion | Executed FIX01 result |
| --- | --- |
| Small/Int64.MinValue | 6,996 -> 7,000 cells, exactly four connected additions, 35%. |
| Small/8675309 | 6,981 -> 7,000 cells, exactly nineteen connected additions, 35%. |
| Fixed thirty-world matrix | 30/30 valid; Small/Medium/Large 10/10 each. |
| Original successful outputs | All 28 complete buffers/hash values unchanged, including fifteen approved C references. |
| Recovery safety | Independent canonical topology/coasts, cap, enclosed-ocean exclusion, immutable historical results and deterministic rebuild pass. Saturated/insufficient fixtures discard recovery; CORE retry remains atomic. |
| Landmass | 25/25 groups PASS, exit 0. The historical v0.0.64 23/24 result above is not rewritten. |
| Accepted generators | All 34 Pangea FIX01 and 30 Continents hashes preserved. |
| Grid / Laboratory / menu | V01-V06 with both sets of 1,160,000 BFS comparisons, 35/35 and 16/16 PASS. |
| Mantle binary audit | Fifteen buffers, sixty bindings, 2,900,000 complete words PASS; no reference regeneration. |
| Builds | Nine projects, Debug and Release; zero warnings/errors. |

Isolated recovery (one warm-up, three measured samples, existing prepared fields
and twelve attempts excluded): Int64.MinValue mean 9.766 ms, range 9.002-10.885,
6.582 MB current-thread allocations; 8675309 mean 8.459 ms, range 8.135-9.053,
6.584 MB. Includes timer/reflection/codec cost; not peak/retained memory or a
hardware-independent guarantee. Normal successful cases never enter recovery.
The unchanged thirty-case RunNext scopes and environment are recorded in the
[existing report](../../../../output/archipelagos-compression-c3/report.md).

Six real-data CPU snapshots (before/after/added-cell overlay per case) and exact
CellIds/hashes are retained in the existing gallery; they are not claimed as new
native Laboratory screenshots. No unfavorable experimental result is hidden:
the original failed counts and hashes remain in comparison.csv, and deliberate
recovery-exhaustion/perforation fixtures continue to return no candidate.

The numeric FIX01 criterion is satisfied, pending architectural review,
independent audit and formal owner acceptance. C3 is not automatically closed.
MINOR-03, MINOR-04, INFO-01, INFO-02 and C2 INFO-04 retain their previous status.
No C4, merge or final cleanup is started. The owner-mandated complete removal of
output/ and phase-specific temporary projects/tests/results remains scheduled
only after WG-02-D audit, validation and formal acceptance, as recorded above.

## WG-02-C3 experimental structural fragmentation calibration

Owner-authorized calibration only, baseline v0.0.65 / commit
191b834a188d4f4be62e02ecb13a283c8c278307. Production and VERSION remain unchanged.
Commit: `test(worldgen): evaluate structural archipelago fragmentation`.
The complete publication SHA is provided at delivery and retained in Git.

An isolated project inside the existing output/ experiment evaluates A (12% less
metric anisotropy excess, coherent directional variation and longitudinal decay),
B (A plus soft periodic arc segmentation) and C (B plus prospective physical
component-moment cost and moderate budget redistribution). Deformation 1.80,
compression 16, twenty primary roots and six planned children remain fixed.
Real prerequisite data, exact original parent CellIds, component caps, ocean
validation, deterministic streams and the bounded FIX01 recovery are preserved.
No production layer, CORE, Grid, Tectonics, LandmassData, Laboratory or accepted
Pangea/Continents source is modified; no new production WorldType is enabled.

All four profiles pass the initial nine worlds, including both Small FIX01 cases
and Large/-1 and /17, then all thirty reference worlds (120 valid publications).
Conditional shape/budget controls add eighteen nine-world runs. Full deterministic
replay, source/result defensive ownership, caps, absence of enclosed non-polar
oceans and unchanged prerequisites after rebuild pass for every candidate.
All 54 initial hashes remain identical in the final main/control reruns.

Mean area-weighted major-island physical elongation is reference 2.372565,
A 2.341927 (-1.29%), B 2.300289 (-3.05%) and C 2.351852 (-0.87%). The requested
10-15% experimental reduction is not reached. Individual worlds worsen; B improves
18/30 and worsens 12/30, and C is not consistently better despite extra complexity.
No alternative is selected or recommended for immediate production integration.
B is a preliminary visual-comparison candidate only. A Large/-1 requires 137
residual cells; coverage is not relaxed or hidden. Complete metrics, failed-effect
examples, exact constants, per-island data, contribution controls and timing scope
are retained in the [single report](../../../../output/archipelagos-compression-c3/report.md)
and [gallery](../../../../output/archipelagos-compression-c3/index.html).

Current 45 comparison images are CPU diagnostics of real candidates, not new
native Laboratory evidence. Physical covariance/diameter/quantile analytic checks
pass; branch/strait measures are explicitly limited proxies. Numeric coverage does
not establish aesthetic quality or real geological similarity to the Caribbean
or Indonesia. Owner visual selection remains pending, without an independent
audit request. Historical FIX01 and native evidence and calibration hashes remain
available; only 75 superseded visual comparisons and regenerable current build/
temporary products are retired under this calibration authorization. Historical
experiments remain in Git. The final WG-02-D cleanup instruction still applies.

Executed regressions pass: Landmass 25/25, Tectonics 38/38, Laboratory 35/35,
menu 16/16, Grid V01-V06 (both 1,160,000 BFS suites) and the complete Mantle
binary auditor. All 34 Pangea, 30 Continents and 30 production Archipelagos hashes
are unchanged. Debug/Release build all nine projects without warnings/errors.
A clean staged-file snapshot reproduces four candidate hashes and five images
for one world, with all 236 inventory entries verified. Further timing and
measurement limitations are recorded in the report. MINOR-03, MINOR-04,
INFO-01, INFO-02 and C2 INFO-04 keep their existing pending status. This experiment
does not resolve them, close C3, authorize C4 or merge any branch.

## WG-02-C4: extensibility consolidation (v0.0.66)

### Owner decisions and provenance

In the C4 authorization, the owner formally accepts WG-02-C3 and C3-FIX01,
following the favorable independent verdict without blockers. Retain production
v0.0.65 at 191b834a188d4f4be62e02ecb13a283c8c278307, including deformation 1.80
and the original bounded residual recovery. The structural-calibration A/B/C
alternatives in c54188ee50a9a71dea34c512351485a954817f6c are discarded; they
are not the earlier approved geographic variant C/1.80. Their measurements and
unfavorable cases remain historical evidence, not new production settings.

Only C4 is authorized here. Its implementation/verification is separate from
its pending architectural review, independent audit and formal owner acceptance.
WG-02-D remains unstarted, with no branch merge or final phase cleanup.

### Architecture review and decision

The approved architecture already provides a simple extension boundary:

- LandmassLayer validates matching Grid and complete tectonic dynamics, selects
  exactly one of three independent generator/profile pairs using WorldType and
  returns a candidate. RealEarth has an explicit unavailable result; unknown enum
  values are rejected by WorldGenerationSettings, with a defensive default left
  in the layer. No substitute generator or fictional geography is used.
- Generators consume the existing deterministic stage stream and immutable
  prerequisites, returning the common LandmassData-compatible LayerData<int>.
  None calls another generator. Shared labeling/noise/growth helpers are existing
  mechanics; separate noise entries preserve each profile's evaluation order.
- CORE alone validates execution order and controls publication, failures,
  progress, retries, rebuilding and invalidation. No context mutator or new
  orchestrator/registry is needed. Later consumers read LandmassData without
  knowing the originating generator or changing the binary contract.
- Laboratory's small capability predicate is an availability projection, not
  a second generator dispatcher. Its three WorldTypes match the engine switch;
  existing regressions cover all enum selections. The three shared Landmass
  views read published data without generator-specific branches or regeneration.

No demonstrated defect justifies changing these boundaries. A shared public
capability registry, factory or generator-interface hierarchy would introduce
infrastructure for a three-entry switch and couple presentation availability to
execution selection. Retain the two explicit sites and document their coordinated
update instead. Similar loops are not consolidated because geographic policies,
random consumption and numerical iteration order must remain unchanged.

Accordingly, this delivery modifies only VERSION (v0.0.66), this roadmap and
the Landmass README. Source, projects, profiles, recovery paths, permanent tests,
all enum identities and the binary codec are byte-for-byte unchanged in Git.
The README now documents the definitive boundaries and minimal extension process:
approve profile; implement independent generator; consume accepted inputs/stream;
return a validated common candidate; extend the existing selector and Laboratory
guard; verify contracts and reference preservation; obtain visual approval,
independent audit and formal acceptance. RealEarth remains unimplemented.

### Pending observations

MINOR-05 is retained for WG-02-D, without resolving or expanding it. Verbatim
Auditor wording supplied by the owner in the C4 authorization (Spanish preserved
exactly as requested for provenance):

> La comprobación topológica incremental no está complementada por una validación oceánica global antes de publicar cada candidato. No se ha demostrado ningún resultado inválido.

The pending action is distinct from the common codec's canonical component
validation and from independent sampled checks. This delivery adds no global
ocean validator and does not infer universal validity from 94 reference outputs.
MINOR-03, MINOR-04, INFO-01, INFO-02, C2 INFO-04 and all other earlier informative
observations retain their existing scope and WG-02-D status; none is closed here.

### Executable verification and delivery

The following commands were executed for this delivery, separately from earlier
acceptance evidence. All runners returned exit 0:

| Verification | Executed C4 result |
| --- | --- |
| Approved full-buffer SHA-256 values | Pangea 34/34, Continents 30/30, Archipelagos 30/30; all 94 match existing references exactly, with no regeneration. |
| Landmass | 25/25 groups PASS: real dispatch, unavailable RealEarth, unknown settings rejection, prerequisite/atomic failure, deterministic rebuild, immutable results and independent topology checks. |
| Tectonics | 38/38 groups PASS, including frozen profiles, historical buffers and integrated failure/atomicity checks. |
| Laboratory | 35/35 PASS; the three real generators enable all three common Landmass views, view changes preserve the publication, and RealEarth remains unavailable. |
| Menu | 16/16 PASS. |
| Grid | V01-V06 PASS, including 1,160,000 independent geometry BFS comparisons and 1,160,000 Grid API comparisons. No new V07 benchmark is claimed. |
| Mantle binary auditor | 15/15 original buffers, 60/60 bindings, 2,900,000 complete words and 29 source fingerprints PASS. |
| Evolve.sln | All nine projects build in Debug and Release with zero errors/warnings. Generated informational metadata is v0.0.66 in both configurations, derived from VERSION. |
| Source/dependency review | No cross-generator invocation, second lifecycle controller or production dependency on experimental/test code; no source/project changes. The existing named Tectonics test-access attribute remains unchanged and is not a test assembly reference. |
| Documentation and scope | All 21 relative links/anchors checked; git diff --check passes. Only the two authorized documents and VERSION change. All 236 published output files retain their inventory SHA-256 values; no evidence cleanup. |

These are developer-executed technical results, not the independent Auditor's
C4 verdict or formal owner acceptance. The matrix covers 94 known worlds, not
every possible seed. Native rendering, GPU lifecycle and DPI are not revalidated
by this documentation-only delivery. Earlier observations remain pending.

From the repository root, choose new report destinations if reproducing:

```powershell
dotnet build .\Evolve.sln --configuration Release --no-restore
dotnet build .\Evolve.sln --configuration Debug --no-restore
dotnet run --project .\tests\worldgen\landmass\Evolve.WorldGeneration.Landmass.Checks.csproj --configuration Release --no-build --no-restore -- --report .\output\wg02c4-validation\landmass
dotnet run --project .\tests\worldgen\tectonics\Evolve.WorldGeneration.Tectonics.Checks.csproj --configuration Release --no-build --no-restore
dotnet run --project .\tests\worldgen\grid\Evolve.WorldGeneration.Grid.Checks.csproj --configuration Release --no-build --no-restore
dotnet run --project .\tests\laboratory\Evolve.Laboratory.Checks.csproj --configuration Release --no-build --no-restore
dotnet run --project .\tests\menu\Evolve.Menu.Checks.csproj --configuration Release --no-build --no-restore
dotnet run --project .\tests\worldgen\tectonics\audit\Evolve.Mantle.BinaryAudit.csproj --configuration Release --no-build --no-restore -- .\tests\worldgen\tectonics .\output\wg02c4-validation\mantle
git diff --check
```

Builds require the .NET 10 SDK and an existing restore when using --no-restore;
on a new clone first run dotnet restore Evolve.sln. Reports are ignored local
validation output, not replacement references. No experimental generator is
executed to satisfy these checks. No new native/GPU/DPI validation is claimed.

Compare fresh complete-buffer hashes against the existing approved references;
do not overwrite any reference CSV. The last numeric item requires exact counts:

```powershell
$checks = @(
    @('tests/worldgen/landmass/pangea-fix01.csv', 'output/wg02c4-validation/landmass/pangea-measurements.csv', 34),
    @('output/continents-c2/headless-verified/continents-measurements.csv', 'output/wg02c4-validation/landmass/continents-measurements.csv', 30),
    @('output/archipelagos-compression-c3/integration/results/measurements.csv', 'output/wg02c4-validation/landmass/archipelagos-measurements.csv', 30)
)
foreach ($check in $checks) {
    $expected = @(Import-Csv $check[0] | ForEach-Object { '{0}/{1}/{2}' -f $_.Size, $_.Seed, $_.SHA256 } | Sort-Object)
    $actual = @(Import-Csv $check[1] | ForEach-Object { '{0}/{1}/{2}' -f $_.Size, $_.Seed, $_.SHA256 } | Sort-Object)
    if ($expected.Count -ne $check[2] -or $actual.Count -ne $check[2] -or @(Compare-Object $expected $actual).Count) {
        throw "Approved reference mismatch: $($check[0])"
    }
    Write-Output "$($check[0]): $($actual.Count)/$($check[2]) exact SHA-256 matches"
}
```

Commit: `docs(worldgen): consolidate landmass generator extensibility`.
The complete publication SHA is delivered with the commit and retained in Git.
Publication is solely to origin/world-landmass, pending independent review/audit
and formal owner acceptance of C4; it does not start D or WG-03.

The owner's mandatory final cleanup remains deferred until AFTER WG-02-D audit,
validation and formal acceptance: first identify indispensable dependencies of
other phases, then remove output/, experimental projects, phase-specific tests,
diagnostic tools, captures, metrics, buffers, temporary results and regenerable
files. Neither the discarded structural experiments nor other retained evidence
are deleted during C4. This record preserves the instruction without executing it.

## WG-02-D final technical verification (v0.0.67)

### Authorization and unchanged production boundary

The owner formally accepts C4 and its favorable independent audit without new
observations/blockers, closing C1-C4 and authorizing only D. Baseline:
cb0584f7d6624f629dc08cf0dd23dfa581a421ad. Production geography remains the
accepted v0.0.65 implementation; structural calibration A/B/C remains discarded.
No generator/profile/recovery, CORE, Grid, Tectonics, LandmassData, enum identity,
Laboratory behavior, project reference or numeric fixture is changed. No automatic
correction, recalibration, new geographic criterion, WG-03 or merge is performed.

### Actual population and invariant evidence

The existing headless project adds optional final-validation, observation and
retry-diagnostic modes. SHA-256 of a fixed domain and indices 000-099 defines
one signed Int64 seed list, saved before execution and shared across all nine
type/size combinations. No seed is selected, omitted or replaced by its outcome.
The separate nine-case smoke run checks the diagnostic harness, not the population.

The full serial run returns exit 0: **900/900 additional worlds valid**, exactly
100 per Pangea/Continents/Archipelagos and Small/Medium/Large, plus **94/94 approved
reference hashes unchanged** (34/30/30). The default regression suite independently
reruns those references and again preserves every hash. No fixture is regenerated.
There are zero generation failures and zero invalid published results in this
sample. All 994 traced production replays match actual CORE output completely.

Independent public-neighbor traversal checks canonical components, land/ocean
complements, aggregate counts, actual seam/polar adjacency and every coast query.
Quota checks use the actual default profiles, including Continents' 10% cutoff
and Archipelagos' cap relative to the actual sampled target (not final land
count). Rebuild preserves historical immutable results and Grid/Tectonics object
references/hashes. Actual CORE rebuild/re-execution is additionally checked for
the first new seed in every combination; controlled default regressions check
exhaustion, partial-publication rejection, retry and exception atomicity.

The [final verification report](../../../../tests/worldgen/landmass/validation/readme.md)
indexes the exact seeds, all 994 rows/full-buffer hashes, private diagnostic
attempts, full component distributions, runtime/OS/CPU, mean/median/P95/max
timings, allocations, recovery frequencies and every recorded outcome. This
report is evidence for this sole roadmap, not a new roadmap or audit verdict.

### Observation recommendations, not automatic closures

| Observation | Executed evidence | Recommendation submitted to Architect/owner |
| --- | --- | --- |
| MINOR-03 | 334 Pangea worlds, 335 nucleus-selection calls, 1,545 selected positions: zero fallback calls or separation/extent violations. A forced one-sample private fixture proves that the latent fallback can bypass spacing; it is not a published geography and its duplicates fail the existing distinctness guard. | Justified deferral for the current default; revalidate fallback before approving wider/low-sample profile use. A fallback-only guard does not execute in these observed worlds but may affect other seeds. No production correction is applied. |
| MINOR-04 | Production default is .10; all 30+300 normal Continents results comply. Existing constructors also accept test-only .08/.12 without publishing such worlds. Normal settings do not expose profile overrides. | Recommend documented retention as an experimental API possibility, subject to explicit owner acceptance. Fixing constructor policy is a separate behavior change, not silently performed here. |
| MINOR-05 | All 330 published Archipelagos results satisfy the independent global ocean convention, with zero complete-set checker disagreements. Six ring/fill fixtures agree; five winding-row fixtures produce conservative incremental rejections. All 120 supplemental global-valid bases agree; eight already-invalid bases are retained separately. No false acceptance is observed; no universal equivalence is claimed. | Recommend documented empirical acceptance of current outputs and a separate defense-in-depth guard decision. Reuse the existing residual precheck policy for a future final-candidate global guard if authorized; do not replace the incremental predicate or change geography automatically. |
| INFO-01 | Historical native minimum-zoom evidence and current many-instance rendering policy remain; no new GPU/DPI/native-input proof is supplied. | Justified deferral to authorized native profiling with a target/frame budget; do not close for being informational. |
| INFO-02 | The requested 900-world expansion is complete with the exact retained list and no hidden failures. Shared seeds correlate the nine combinations. | Recommend documented acceptance of the sampling work with explicit finite-population/runtime/physical-realism limits. |
| INFO-03 (Pangea natural contacts/joins) | Accepted historical FIX01 records 34 operations in fourteen worlds; all 34 hashes are preserved. In the selected Continents retry population, 59 final results share components across original groups; this is not a complete-population merger rate or a chronological operation count. Current approved quotas/caps hold. | Recommend documented acceptance of allowed natural joins; no exclusion rings/barriers or changed profile. |
| C2 INFO-04 | Continents retries in 36/100 Small, 30/100 Medium and 28/100 Large worlds. A separate detailed replay of 101 retry worlds preserves their hashes and records 147 rejected assemblies, all outside the main-component-count quota. | Recommend documented acceptance of bounded measured recovery, retaining a future performance decision. Conditional different-seed timing comparisons are not paired causal overhead. |
| Performance/memory limits | Large Archipelagos reaches 12.291s and 492.765MB cumulative managed allocations; no peak/retained/physical-GPU-memory guarantee. Residual recovery is frequent, but bounded. | Record the practical synchronous-latency/allocation concern; changes require a separately approved requirement/budget, not speculative optimization. |

The supplied exact MINOR-05 quote and earlier audit-specific scopes/statuses remain
intact above. None of these recommendations is a formal owner disposition. The
prepared-mask independent global flood fill averages 8.3383ms, P95 15.7423ms,
maximum 26.6963ms and 4.2845MB mean allocations across 330 results. This excludes
mask/codec/production-hook cost and is not a benchmark of an installed guard.
Extending the existing residual policy could use already-validated component
IDs, but no such implementation or full integration-cost claim is made here.

### Performance, regressions and reproducibility

Timing is one warmed serial actual RunNext per world, excluding prerequisite
generation, probe/oracle/replay work and file output. Allocations are current-
thread cumulative bytes; medians/P95 use Type-7 interpolation. .NET 10.0.13,
Microsoft Windows 10.0.26300 X64, Intel family 6/model154, sixteen logical CPUs.
No other regression suite overlaps that timed matrix. No hardware-independent
performance threshold, arbitrary new geographic quota or aesthetic acceptance
is invented. Full per-size tables and absolute worst seeds remain in the report.

All later requested regression commands return exit 0: Landmass 25/25,
Tectonics 38/38, Laboratory 35/35, menu 16/16, Grid V01-V06 with both sets of
1,160,000 independent BFS comparisons, and the Mantle binary auditor (fifteen
buffers, sixty bindings, 2,900,000 complete words, 29 numeric-source fingerprints).
All nine projects build Debug/Release with zero errors/warnings; both generated
Game informational versions are v0.0.67 from VERSION. No new native rendering,
input, DPI or GPU-lifecycle validation is claimed. Executed commands, exact
reproduction commands and the explicit limitations are indexed in the report.

### Deferred cleanup inventory and delivery status

The inventory script lists exact existing candidate files/folders and affected
solution/project/document/ignore references without deleting or moving anything.
It covers output/ completely, WG-02-specific check projects/fixtures/diagnostics
and regenerable builds/caches. Keep all production source, other phases' tests,
the 75 frozen tectonic buffers/manifests and current shared Laboratory regression
coverage. The four generated inventory products are explicitly listed separately
to avoid self-reference; refresh the snapshot before any later deletion.

The inventory identifies the Landmass check-project GUID and all solution
configuration/nesting references for later removal, plus active links/commands.
.gitignore remains unchanged. A scoped validation-text LF rule is added to
.gitattributes solely for clean-checkout evidence stability; review it alongside
the existing output rules when the phase evidence is later removed.

Commit: `test(worldgen): complete landmass final validation`, v0.0.67. Complete
publication SHA is delivered with the commit and retained in Git; publish only
to origin/world-landmass. Submit the evidence for independent audit. The empirical
gates pass and no blocking invalid output was found; closure remains conditional
on Architect/owner disposition of observations and formal acceptance after audit.
WG-02-D/WG-02 is not formally closed by this delivery. The owner-mandated cleanup
requires favorable audit and explicit formal D acceptance first; it is not
executed, no other layer is implemented and no branch is merged.
