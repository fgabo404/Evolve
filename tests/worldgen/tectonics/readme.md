# Tectonics headless verification

The .NET 10 executable references actual Engine code and loads no OpenTK/GPU.
Use dotnet run, not dotnet test; exit zero means all named groups passed.
The current E4-02 suite has 38 groups. Historical delivery counts in archived
logs remain historical, not the current test inventory.

## Independent audit commands

From the repository root in PowerShell:

```powershell
dotnet run --project .\tests\worldgen\tectonics\Evolve.WorldGeneration.Tectonics.Checks.csproj --configuration Release
dotnet run --project .\tests\worldgen\grid\Evolve.WorldGeneration.Grid.Checks.csproj --configuration Release
dotnet run --project .\tests\laboratory\Evolve.Laboratory.Checks.csproj --configuration Release
dotnet run --project .\tests\menu\Evolve.Menu.Checks.csproj --configuration Release
dotnet build .\engine\worldgen\Evolve.Engine.WorldGeneration.csproj --configuration Release
dotnet build .\game\Evolve.Game.csproj --configuration Release
git diff --check
```

The retired standalone CORE project is not present. Current Grid/Tectonics
integration groups exercise CORE ordering, atomicity, retries, rebuilding,
historical finalization and contention without a second orchestrator.

## Executable coverage and references

| Area | Actual checks / permanent evidence |
| --- | --- |
| T01-T03 Grid/owners/connectivity | All 145,000 cells, fourteen regions, independent Offset BFS, seam/poles. |
| T04-T05 R determinism/profile | Five signed/extreme seeds, three sizes, four world types; 75 archived R cases and full replays; original fifteen [R buffers](vectors/readme.md). |
| T06 malformed/immutable data | Original 204 corruptions plus later schema/offset/revision/range/canonical-zero cases, defensive copies and disconnected ownership. |
| T07-T08 boundaries/M | Independent exact edge set/normals/projections, 75 archived M fingerprints, 324 signed/extreme category fixtures, 42,991 interfaces and binary midpoint ties; fifteen [M buffers](motion-vectors/readme.md). |
| T10 lifecycle | Real prerequisites, complete atomic publication, failure/exception/retry, suffix/Grid rebuilds, stable history, competing/reentrant rejection. |
| Influence | Complete independent stored-source decoding, Offset target BFS and Gaussian envelopes: 725,000 real cells/2,175,000 floats plus fully dense Small and sparse controlled cases; [reference format](influence-vectors/readme.md). |
| Mantle | Complete independent A0 signal/potential/R0 edge words, conservation budgets, canonical zeros, invalid values and sixty CAL01/CAL02 historical controls; [references](mantle-candidate-vectors/readme.md). |
| Integrated schema 2 | Every original R/M/Influence/Mantle section and full output over sixty cases; nineteen private failure boundaries, retry/rebuild/history/concurrency, malicious layouts and [complete integrated references](integrated-vectors/readme.md). |
| E4-02 diagnostics | Phase-specific errors for ArgumentException and other failures at nineteen boundaries; no partial publication, intact Grid and retry. |
| Independent binary integrity | Framework-only [auditor](audit/readme.md), fifteen full Brotli files, sixty bindings, 2,900,000 words and checked source dependencies. |
| Laboratory/menu | Separate production-model suites: [Laboratory](../../laboratory/readme.md), [menu](../../menu/README.md); native event/GPU validation remains separate. |

Historical schema-1 checks use explicit OwnershipOnly/MotionOnly projections
of real schema-2 production output, not a second legacy generator. All fifteen
R, M, Influence, Mantle and integrated physical reference sets remain separate.
Routine verification compares complete words/bytes and never regenerates goldens.

The specifically named friend assembly restricts internal diagnostic access.
Test-only downstream executors supply neutral lifecycle fixtures, never
production geography or Laboratory capabilities. No public context mutator or
OpenTK dependency is introduced.

## Benchmark and calibration reproduction

Run measurements serially after correctness/builds finish. Use a new empty
directory; never overwrite archived evidence. No benchmark acceptance threshold
or new calibration is authorized by this documentation.

```powershell
$savedTiering = $env:DOTNET_TieredCompilation
try {
    $env:DOTNET_TieredCompilation = '0'
    dotnet run --project .\tests\worldgen\tectonics\Evolve.WorldGeneration.Tectonics.Checks.csproj --configuration Release --no-build -- --integrated-performance .\output\e4-01-rerun
} finally {
    $env:DOTNET_TieredCompilation = $savedTiering
}
```

Use the same Release executable and isolated tiering procedure for these
existing modes; replace output paths with fresh directories:

| Switch | Purpose / preserved method |
| --- | --- |
| `--calibration` | Frozen production R phase/allocation/retention measurements; historical CLI name, not profile selection. |
| `--motion-performance` | Serial R+M build, codec and checked-view timings. |
| `--final-performance` | D region/motion/boundary/codec/view/known-array-copy and deterministic query costs. |
| `--compare-motion <empty-directory>` | Historical test-only four-policy comparison; never selects a production profile. |
| `--influence-final-performance <empty-directory>` | Sources, distances, Gaussian, structural, recomputed and independent validation separately. |
| `--mantle-final-performance <empty-directory>` | Frozen historical BALANCED phase measurements and independent oracles. |
| `--integrated-performance <empty-directory>` | Normal integrated stage/reader timings and separate twelve fresh memory child processes. |
| `--integration-checks` | Only the three E4-01 integration groups; default execution retains all earlier groups. |

[Experiment index](experiments/readme.md) preserves exact candidate matrices,
declared operators/units, seeds, operation order, measured tables and limitations.
[Historical C/D evidence](validation/wg01d/readme.md) retains CPU/query/graphics
methods, upper-middle versus conventional-median distinctions, inert capture
sources and pending native checklist. Timings, allocations, retained GC deltas,
live checkpoints and process high-water marks are different metrics.
Between-checkpoint managed peaks and universal performance budgets are unproven.

WG-CLEAN-02 retires only the three exploratory CLI modes
`--influence-calibration`, `--mantle-calibration` and
`--mantle-spatial-calibration`, together with their runners. They are no longer
supported commands. All 38 default check groups, CAL01/CAL02 historical controls
and retained frozen-profile/integrated measurement modes remain unchanged.
[Source provenance](experiments/readme.md#retired-source-provenance) pins the
retired runners and six inert archive files to the exact historical commit.

## Fixture policy, dependencies and audit transport

The explicit authoring switches `--export-vectors`, `--export-motion-vectors`,
`--export-influence-vectors`, `--export-mantle-candidate-vectors` and
`--export-integrated-vectors` accept a new empty destination. They document
original provenance and are not routine validation commands. Never refresh
references without explicit algorithm/revision authorization and independent
compatibility review.

The original numerical dependency lock remains unchanged; the separately
authorized integration and diagnostic source transitions narrowly account for
codec/executor changes. All other protected fingerprints and numerical bytes
must match. Original P0/CAL01 source snapshots were inert .txt files, not runtime
dependencies; WG-CLEAN-02 retires those six files with pinned Git provenance.
All numerical fixtures, manifests and historical controls remain. WG-CLEAN-03
retires only obsolete CAL01 plots/derived tables/logs, with [historical provenance](experiments/readme.md#cal01-evidence-retirement); other raw evidence remains.
The local .gitattributes preserves raw evidence bytes across checkout.

Use the [standalone audit instructions](audit/readme.md) for complete Brotli
length/hash/decompression/channel checking and reproducible Git archive
transport. The original Large files must be read fully, not copied from a
truncated connector response or replaced by summaries.

## Observations and authority

[A/B/C/D history and current gates](../../../engine/worldgen/layers/tectonics/e-roadmap.md)
distinguish owner acceptance from developer evidence. [D-FIX01](../../../engine/worldgen/layers/tectonics/audit-fix01.md)
retains N01 owner-declared PASS and N02-N17 PENDING; no native screenshot or
independent developer observation of N01 is invented.

E1 MINOR-01 reading compatibility and E4-01 MINOR-01 diagnostic context are
implemented in their authorized increments, subject to review. INFO-02/MEM-01
remain open, PERF-01 awaits E5 assessment, and E5/GATE-01/Layer 01 closure are
pending. Native .NET execution limitations of the Auditor are not closed by
developer builds. Offscreen evidence does not prove native input/DPI/normal-close
or physical GPU reclamation, geological realism or cross-runtime bit identity.

## Integrated execution evidence

Historical record consolidated from [the baseline document](https://github.com/fgabo404/Evolve/blob/b0efc80612ab327764549b09277e9b8784d2bbde/engine/worldgen/layers/tectonics/e4-01.md). Its delivery dates, measurements and pending decisions describe that increment, not new CLEAN-01 execution or acceptance. Later authorizations are recorded in the current roadmap.

### Execution, representation and checked reading

One TectonicPlatesLayer.Execute invocation performs R partition, M motion and
boundaries, endpoint source extraction, boundary distances, frozen Influence,
and frozen Model-A/R0/A0 Mantle. The original three input-stream draws remain
unchanged; Mantle uses its existing separate request-seed domain. Private
results are packed, completely validated, defensively copied once into one
LayerData<uint>, then returned through one Success. CORE alone publishes,
marks progress/failure, retries, rebuilds and enforces exclusivity. No CORE or
Grid source changed, and no new stage or coordinator was added.

The [approved contract](../../../engine/worldgen/layers/tectonics/e-contracts.md) is implemented exactly: schema 2,
features 31; unchanged R/M offsets, Influence at the boundary-section end,
four words/cell for each new field, then twelve profile words. All section
arithmetic is checked in long before narrowing; lengths, revisions, reserved
words, exact frozen parameter bits and canonical zeros are validated. Bytes
are 624 + 33*N + 20*B. Partial masks, including legacy 15, remain unsupported.

TectonicData keeps only the immutable buffer and Grid. GetInfluence returns
uint distance plus C/E/S; GetMantle returns Potential/X/Y/SignedVertical with
derived Upwelling, Downwelling and Magnitude. DynamicsProfile exposes checked
readonly metadata. Accessors are O(1), allocate no world arrays, and never
rerun generators. Legacy schema-1 features 1 and 7 are read unchanged. Absent
field/profile queries throw InvalidOperationException; invalid CellIds are
rejected first. This implements **E1 MINOR-01**, pending independent acceptance.

At each checked boundary, existing connectivity/kinematics validation runs,
then sources, nearest-boundary distances and the entire frozen Gaussian field
are recomputed and compared word for word. Stored potential is range/canonical
checked and authoritative for canonical edge-flow reconstruction; U/V/W and
derived conservation budgets are validated. No partition, seed or noise is
rerun by the decoder. Consequently the decoder proves consistency, not origin
from a particular request seed (the approved payload does not store it).
The actual executor and full compatibility tests establish seed provenance.
Cache the validated view, as the existing Laboratory session already does;
full checking is deliberately not repeated by per-cell accessors.

### Compatibility and atomicity evidence

All original 15 R, 15 M, 15 Influence and 15 Mantle physical buffers and their
manifests are unchanged. Historical checks now explicitly project schema-2
output to canonical legacy R/M headers/lengths; they do not invoke a second
generator. The added integration checks compare all original section words
for all 60 size/seed/type cases, and compare complete new outputs against
15 separate [schema-2 references](integrated-vectors/manifest.json).
These total 24,794,180 logical bytes and 11,703,514 compressed bytes. All four
WorldTypes were actually generated and compared; no duplicate type files.

The historical 29-source numeric lock remains untouched. Only TectonicData
and TectonicPlatesLayer have a separately recorded, owner-authorized
[before/after source transition](integration-source-transition.json).
The remaining 27 fingerprints, all four frozen profiles and their builders
still match exactly. Both the main checks and independent binary auditor
enforce the narrow transition; no general fingerprint bypass was introduced.

The internal observer exposes phase names only, no buffers or context mutation.
It is null in normal execution. Tests inject failures at all nineteen actual
private boundaries, including full validation, the defensive copy and the
point before Success. Every failure leaves Tectonics unpublished, Grid intact,
and retry deterministic. Rebuilding retains historical complete snapshots.
Concurrent/reentrant run, rebuild and finalization attempts are rejected by
the existing CORE lease while Mantle is being computed. Malformed tests cover
all header/profile words, overlapping/overflowing offsets, revisions/masks,
nonfinite/noncanonical/range violations, complete field mismatch and lengths.

### PERF-01: measured integrated cost

Release .NET 10.0.13, Windows 10.0.26200, X64 OS/process, Intel64 Family 6
Model 154 Stepping 3 (GenuineIntel), 16 logical processors, 10 MHz Stopwatch.
Tiering was explicitly disabled for measurement only. Tests/builds finished
before measurement. Twelve size/seed cases use {0,-1,MinValue,MaxValue}, one
warmup plus three measured batches, one operation per phase: 96 raw rows,
24 summaries. Timing/memory use Pangea; full regression proves equivalence
across all four WorldTypes. No dedicated-machine guarantee or invented threshold.

The normal public layer runs with no observer and no forced GC inside timers.
Grid creation is outside. IntegratedStage includes CORE invocation/progress,
R/M/Influence/Mantle, complete draft validation and the immutable copy.
CheckedReader separately measures decoding an already published immutable
result, including complete Gaussian and flux recomputation. Delegates/row
recording, hashes and fixtures are outside allocation/timing counters; every
measured result matches its complete schema-2 hash. Summaries use conventional
medians, not means, and retain minima/maxima and allocations.

Representative seed-0 values (milliseconds, three measured samples):

| Size | Stage min / median / max | Reader min / median / max | Stage allocated bytes | Reader allocated bytes |
| --- | --- | --- | ---: | ---: |
| Small | 114.5803 / 115.8359 / 116.4673 | 39.5356 / 42.5036 / 42.5340 | 6690872 | 2051344 |
| Medium | 274.9330 / 280.6187 / 301.3529 | 106.2441 / 106.4372 / 107.8494 | 14682544 | 4546880 |
| Large | 594.8102 / 605.2221 / 608.7164 | 240.3322 / 240.9182 / 253.3322 | 25180048 | 8030968 |

[Raw timing rows](experiments/e4-01/raw/timings.csv),
[all summaries](experiments/e4-01/raw/summary.csv)
and [environment/method](experiments/e4-01/raw/environment.json)
retain every case. The cost of full checked reading is intentional; no
trusted-builder shortcut or numerical optimization was silently introduced.
PERF-01 now has integrated developer evidence, subject to independent review;
no E5 performance acceptance or responsiveness guarantee is inferred.

### MEM-01: simultaneous memory evidence

Twelve fresh child processes, one per size/seed, execute the real pipeline
without pipeline warmup. Each has 22 observations: after Grid baseline,
nineteen private boundaries, published result and retained checked view.
GC.GetTotalMemory(true) and GC heap-size snapshots observe actual simultaneous
managed live data; OS PeakWorkingSet64 records the process high-water mark
through generation/checked reading, before evidence serialization. Raw traces
retain working set, GC heap size, live bytes and allocated-thread deltas.
Timing and memory runs are separate because forced collections perturb cost.

| Size, seed 0 | Payload bytes | Baseline live bytes | Maximum observed live delta | Retained view delta | OS working-set high-water bytes |
| --- | ---: | ---: | ---: | ---: | ---: |
| Small | 698024 | 274272 | 2038712 | 700248 | 37429248 |
| Medium | 1541984 | 274280 | 4526632 | 1544208 | 40759296 |
| Large | 2719504 | 274272 | 8001672 | 2721728 | 46198784 |

For Large/0, the highest live observation is ImmutableCopy: 8,275,944 bytes
absolute, versus 7,476,384 at ValidationMantle. The source packed array and
defensive copy necessarily coexist during copying; GC.KeepAlive retains the
source through the immediately adjacent observer to expose that real overlap.
It does not add another copy. Across the four seeds, max-observed live deltas
range 2,036,600..2,040,360 (Small), 4,526,632..4,531,912 (Medium), and
7,991,592..8,001,672 (Large). Full
[memory summaries and twelve traces](experiments/e4-01/raw/memory-summary.csv)
are committed alongside raw child-process JSON/logs.

**Limits:** allocations are not peaks; GC heap size includes fragmentation;
live-byte observations contain small probe/row overhead and are approximate.
Unmodified frozen builders' temporary scratch can peak between checkpoints.
The exact global managed-live maximum is therefore not established. OS
high-water is actual resident-process memory including runtime/startup/JIT,
GC/probes and code, not a pure managed live-set figure. Do not sum phase
allocations or subtract unrelated baselines to claim a peak. MEM-01 now has
integrated simultaneous/process evidence, but closure and any further profiler
or worst-case requirements remain for independent review/owner decision.

### Validation and remaining work

Final Release checks: Tectonics **37/37 groups**, including all 34 prior groups;
60 CAL01/CAL02 historical controls; all 60 original buffers/section projections;
isolated binary audit **15/15 Mantle files, 60/60 bindings, 2,900,000 words**;
Grid V01-V06 with 1,160,000 geometry BFS plus 1,160,000 API BFS comparisons;
Laboratory **19/19**; menu **16/16**. Engine/Game Release builds: zero warnings
and errors. Game ProductVersion is v0.0.50, FileVersion 0.0.50.0. The preliminary
targeted integration run reported one nullable tooling warning; it was fixed
before the final full suite/builds and measurement (integration-initial.txt).

[Validation logs](validation/e4-01/),
[all affected files](validation/e4-01/files.csv)
and [reproduction commands](readme.md)
provide the audit entry points. Run the four custom headless projects with
dotnet run --configuration Release, and build Engine/Game in Release.
Use --integrated-performance with a new empty directory after other work ends.
git diff --check and git diff HEAD^ HEAD --check validate whitespace.

No Game source or visual design changed. The Laboratory regression only updates
the expected published capabilities to 31 while preserving existing views and
stage controls; E4-02 visualization remains pending. No native/DPI/GPU audit,
other geographic layers, active WorldState, Saves, branch merge, E5, GATE-01 or
Layer 01 closure was performed. Stop after publication for architectural review
and independent audit; final acceptance belongs to the owner.
