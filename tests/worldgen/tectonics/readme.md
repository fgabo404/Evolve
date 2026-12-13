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
| T04-T05 R determinism/profile | Five signed/extreme seeds, three sizes, four world types; 75 archived R cases and full replays; original fifteen [R buffers](readme.md). |
| T06 malformed/immutable data | Original 204 corruptions plus later schema/offset/revision/range/canonical-zero cases, defensive copies and disconnected ownership. |
| T07-T08 boundaries/M | Independent exact edge set/normals/projections, 75 archived M fingerprints, 324 signed/extreme category fixtures, 42,991 interfaces and binary midpoint ties; fifteen [M buffers](readme.md). |
| T10 lifecycle | Real prerequisites, complete atomic publication, failure/exception/retry, suffix/Grid rebuilds, stable history, competing/reentrant rejection. |
| Influence | Complete independent stored-source decoding, Offset target BFS and Gaussian envelopes: 725,000 real cells/2,175,000 floats plus fully dense Small and sparse controlled cases; [reference format](readme.md). |
| Mantle | Complete independent A0 signal/potential/R0 edge words, conservation budgets, canonical zeros, invalid values and sixty CAL01/CAL02 historical controls; [references](readme.md). |
| Integrated schema 2 | Every original R/M/Influence/Mantle section and full output over sixty cases; nineteen private failure boundaries, retry/rebuild/history/concurrency, malicious layouts and [complete integrated references](readme.md). |
| E4-02 diagnostics | Phase-specific errors for ArgumentException and other failures at nineteen boundaries; no partial publication, intact Grid and retry. |
| Independent binary integrity | Framework-only [auditor](audit/readme.md), fifteen full Brotli files, sixty bindings, 2,900,000 words and checked source dependencies. |
| Laboratory/menu | Separate production-model suites: [Laboratory](../../readme.md), [menu](../../readme.md); native event/GPU validation remains separate. |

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

[Experiment index](https://github.com/fgabo404/Evolve/blob/4f37e702e06c166e9474c1d76060719fbc81644f/tests/worldgen/tectonics/experiments/readme.md) preserves exact candidate matrices,
declared operators/units, seeds, operation order, measured tables and limitations.
[Historical C/D evidence](https://github.com/fgabo404/Evolve/blob/4f37e702e06c166e9474c1d76060719fbc81644f/tests/worldgen/tectonics/validation/wg01d/readme.md) retains CPU/query/graphics
methods, upper-middle versus conventional-median distinctions, inert capture
sources and pending native checklist. Timings, allocations, retained GC deltas,
live checkpoints and process high-water marks are different metrics.
Between-checkpoint managed peaks and universal performance budgets are unproven.

WG-CLEAN-02 retires only the three exploratory CLI modes
`--influence-calibration`, `--mantle-calibration` and
`--mantle-spatial-calibration`, together with their runners. They are no longer
supported commands. All 38 default check groups, CAL01/CAL02 historical controls
and retained frozen-profile/integrated measurement modes remain unchanged.
[Source provenance](https://github.com/fgabo404/Evolve/blob/4f37e702e06c166e9474c1d76060719fbc81644f/tests/worldgen/tectonics/experiments/readme.md#retired-source-provenance) pins the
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
retires only obsolete CAL01 plots/derived tables/logs, with [historical provenance](https://github.com/fgabo404/Evolve/blob/4f37e702e06c166e9474c1d76060719fbc81644f/tests/worldgen/tectonics/experiments/readme.md#cal01-evidence-retirement); only indispensable regression inputs remain active.
The local .gitattributes preserves the relocated regression input bytes across checkout.

Use the [standalone audit instructions](audit/readme.md) for complete Brotli
length/hash/decompression/channel checking and reproducible Git archive
transport. The original Large files must be read fully, not copied from a
truncated connector response or replaced by summaries.

## Observations and authority

WG-01/E5/GATE-01 are formally owner-closed following the definitive favorable
independent audit. INFO-02 is closed; MEM-01/PERF-01 are closed with documented
limits. E1 reader compatibility and E4 phase diagnostics are implemented and
accepted. N01-N15 are owner-declared manual PASS; N16/N17 preserve their technical
storage/GL-deletion/process-exit evidence. No new native dispatch, physical GPU
release, geological realism or cross-runtime identity is inferred. The
[production guide](../../../engine/worldgen/layers/tectonics/readme.md) and
[Laboratory guide](../../../game/laboratory/readme.md) preserve those distinctions.

## Permanent fixtures and reference formats

Five folders each contain fifteen original complete buffers and one manifest:
vectors (R), motion-vectors (M), influence-vectors, mantle-candidate-vectors and
integrated-vectors. All 75 buffers/five manifests remain byte-exact. Each set
covers three sizes and signed seeds 0,1,-1,Int64.MinValue,Int64.MaxValue; equivalent
WorldType cases are generated and compared without duplicate physical files.

R/M .words use complete little-endian uint32 schema-1 buffers. Influence Brotli
decodes to uint32LE boundary distance then three binary32LE C/E/S words per CellId.
Mantle Brotli decodes to Potential/FlowX/FlowY/SignedVertical binary32LE words.
Both channel-only formats have 16 bytes/cell, no header/padding: 320000, 720000,
1280000 logical bytes. Integrated Brotli contains the entire schema-2 header,
R/M prefix, fields and twelve-word profile. Its exact lengths are manifest-owned.
Canonical positive zeros and original numeric order are mandatory.

Raw SHA-256 defines logical compatibility; compressed SHA-256/length protects
physical transport. Mantle manifests retain historical candidate/status strings
because the reader/auditor deliberately pins them; current frozen acceptance
is documented in the production guide, not rewritten into these fixtures.
Manifests contain exact hashes, parameter/seed vectors and historical bindings;
do not duplicate or regenerate those tables in documentation.

Five indispensable prior-calibration inputs were moved byte-for-byte into
regression-data/, retaining their original subpaths: cal01/cases.json and
profiles.json, motion-cal01/cases.json, mantle-cal01/raw/results.csv,
mantle-cal02/raw/metrics.csv. They protect 75 R cases, 75 M cases and sixty
Mantle CAL01/CAL02 controls. Discarded-profile rows are historical controls,
not approved runtime profiles. Only path references changed; expectations did not.
MotionProfileComparison.cs is a permanent helper at this project's root: default
checks use VerifyApprovedM; --compare-motion remains a test-only measurement mode.

mantle-verification-lock.json pins 29 normalized production sources and original
Mantle identities. integration-source-transition.json and the chained
diagnostic-source-transition.json permit only their explicitly reviewed codec/
layer changes. Their bytes and the framework-only auditor are unchanged.
Root architecture.MD remains the repository-location marker used by checks.

Historical results and methods remain in Git at
4f37e702e06c166e9474c1d76060719fbc81644f. No current mode depends on retired
capture scripts, images, console logs or measurement CSVs other than the five
explicit regression inputs above. Full integrated memory/performance scope is
documented in the [production guide](../../../engine/worldgen/layers/tectonics/readme.md).
