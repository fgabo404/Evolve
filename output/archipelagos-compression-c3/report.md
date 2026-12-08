# Archipelagos FIX01: bounded residual coverage recovery

Delivery v0.0.65 on world-landmass, baseline
0abf9f4a5584c36eb50338ffe09444e0636111d5 (v0.0.64).
The owner authorizes only the residual coverage correction; the approved 1.80
geographic profile is unchanged. Thirty-world criteria are satisfied, pending
architectural review, independent audit and formal owner acceptance. C4/D remain
unstarted. No final cleanup or branch merge is performed.

## Diagnosis and implementation

The original twelve deterministic alternatives leave four cells missing on
Small/Int64.MinValue and nineteen on Small/8675309. Reduced accepted growths
leave family budget unconsumed after the last planned child. No retry or geographic
parameter is recalibrated. The unchanged early return preserves every successful
original candidate; only complete exhaustion enables recovery from the best
immutable private buffer (ties retain the first alternative).

ArchipelagosResidualGrowth.cs is a private partial implementation of the existing
generator, not a new layer or orchestrator. It:

1. Reads the best checked Landmass candidate and original sampled component cap.
   Rejects existing enclosed non-polar ocean components instead of filling them.
2. Initializes private land/connectivity state and a priority queue of actual
   ocean-to-land edges. Ranking is the minimum existing step cost:
   `(cost[a] + cost[b]) / 2 * approvedDeformation[a,b]`, with CellId tie-breaking.
   These are the original compression-16/Coastal/1.80 fields, without new weights.
3. Evaluates a connected one-cell extension once per ocean cell. The existing
   component-size/union rule and ArchipelagosOceanTopology validate each whole
   proposal before committing to scratch state. Natural mergers remain possible.
4. Stops at ceil(.35*CellCount); relabels canonically using the existing codec.
   If constraints exhaust the frontier before completion, returns no result and
   CORE receives the ordinary atomic failure. No partial scratch mask escapes.

Each cell is considered at most once; coast enqueue calls are bounded by
CellCount + 6*addedCells and at most seven entries per cell. Growth is bounded
by the missing minimum-budget cells, with no new random draws or nuclei. No
source land is removed, ocean hole filled, coast exclusion ring created or
profile value changed. This finite greedy pass does not explore every possible growth sequence: rejected cells are not reconsidered and other seeds may still fail atomically. Thirty passes are not a universal guarantee. The public API, publication authority and binary codec
are unchanged. No production dependency on output/ is introduced.

## Exact outcomes and references

| Small seed | Before | After | Added | Original alternatives |
| --- | --- | --- | --- | --- |
| -9223372036854775808 | 6996 (34.98%) | 7000 (35%) | 4 | 12 |
| 8675309 | 6981 (34.905%) | 7000 (35%) | 19 | 12 |

New complete production-buffer SHA-256 values:

- Int64.MinValue: `2BE642AC57CA32A0BB3017A2142ADB2F11D808802FC3826864BA832A64C5A4B6`
- 8675309: `637315533C04691E1468630D5552D20B1B8ACF39FC567D833EB93E399939A105`

[Thirty-case comparison](integration/results/comparison.csv) confirms all 28
previous successful buffers remain equal in every Int32 word to the unchanged
approved prototype, including all fifteen owner-approved references. The new
archipelagos-c3-baseline.csv fixture protects the 28 v0.0.64 hashes separately.
Both new candidates add exactly their deficit and preserve every prior land cell;
[changed CellIds and isolated costs](integration/results/residual/recovery-costs.csv)
make the edits reproducible. No unfavorable outcome is omitted: the original
failed coverage/hashes remain in the comparison and historical Git report.

All thirty actual production worlds meet 35-40% coverage. Independent BFS checks
canonical land/ocean components across the cylindrical seam, coast queries,
existing component caps, absence of enclosed non-polar ocean perforations,
immutable history and deterministic rebuilding. There are ten worlds per size,
using the unchanged seeds -1560842622393740912, 0, 17, -1, 42,
Int64.MinValue, Int64.MaxValue, 1, 2 and 8675309.

## Measurements and visual comparisons

RunNext costs, one warmed sample per world including CORE and all original
alternatives, excluding prerequisites/BFS/hash verification/rendering:

| Size | Valid | Mean ms | Mean allocated MB |
| --- | --- | --- | --- |
| Small | 10/10 | 491.60 | 47.57 |
| Medium | 10/10 | 469.33 | 46.42 |
| Large | 10/10 | 1318.36 | 131.99 |

Isolated recovery, one warm-up plus three measured batches, prepared fields and
original attempts excluded (reflection invocation/timer/codec included):

| Small seed | Mean ms | Observed range ms | Mean allocated MB |
| --- | --- | --- | --- |
| Int64.MinValue | 9.766 | 9.002-10.885 | 6.582 |
| 8675309 | 8.459 | 8.135-9.053 | 6.584 |

Allocations are cumulative current-thread managed bytes, not peak/retained/GPU
memory. .NET 10.0.13, Windows 10.0.26300, X64, Intel family 6/model 154,
16 logical processors. Single-host samples and OS/JIT load limit generalization;
do not infer an overall speedup from historical timings taken in different runs.

The [existing gallery](index.html#residual-fix01) contains six inspected CPU
snapshots: before, after and highlighted added cells for each failed case.
They show real Grid/data and are explicitly labeled as diagnostics, not native
Laboratory screenshots. Historical fifteen native Laboratory captures remain
available, unchanged, as v0.0.64 evidence; no new native/manual/DPI acceptance is
claimed by this engine-only correction.

## Executed validation and reproduction

- Landmass 25/25, exit 0; all thirty worlds and 28 successful baseline hashes.
- Controlled real recovery fixtures: saturated caps and insufficient residual
  capacity return no result; valid coast completion is deterministic; enclosed
  oceans are rejected rather than filled; source buffers remain immutable.
  CORE failure/retry preserves prerequisites and does not publish private progress.
- All 34 Pangea FIX01 and 30 Continents hashes match unchanged accepted references.
- Tectonics 38/38 PASS, including all frozen profiles and integrated atomicity.
- Grid V01-V06 PASS, including 1,160,000 geometry BFS and 1,160,000 API comparisons.
- Laboratory 35/35 PASS.
- Menu 16/16 PASS; standalone Mantle audit PASS: fifteen original buffers,
  sixty bindings and 2,900,000 complete words, without regeneration.
- Evolve.sln Debug and Release: nine projects, zero errors/warnings.

The narrow private recovery seam is accessed through reflection only in tests
and the measurement tool. No public mutator, profile knob or friend assembly is
added for testing. Synthetic striped worlds exist solely in headless checks;
production always consumes real Grid/Tectonics through the existing layer.

From repository root, choose NEW output destinations:

```powershell
dotnet build .\Evolve.sln --configuration Debug
dotnet build .\Evolve.sln --configuration Release
dotnet run --project .\tests\worldgen\landmass\Evolve.WorldGeneration.Landmass.Checks.csproj --configuration Release -- --report .\output\archipelagos-compression-c3\review-workspace-check\landmass
dotnet run --project .\output\archipelagos-compression-c3\integration\ProductionComparison.csproj --configuration Release -- .\output\archipelagos-compression-c3\review-workspace-check\comparison
Start-Process .\output\archipelagos-compression-c3\index.html
```

Optional --failed-only on the comparator reproduces just the two residual cases.
Executed builds used --no-restore; regression runners used Release --no-build
--no-restore after compilation. Tectonics, Laboratory, Grid, menu and Mantle
commands remain in their project readmes. Temporary build/comparison reruns are
retired after validation; retained CSVs and six necessary images remain indexed.

The [single Landmass roadmap](../../engine/worldgen/layers/landmass/roadmap.md)
retains pending observations and owner-mandated final cleanup AFTER WG-02-D audit,
validation and formal acceptance. No such cleanup is performed here. Baseline
integration/calibration explanations remain in Git at 0abf9f4a5584c36eb50338ffe09444e0636111d5;
existing profile source, calibration metrics, reference hashes and historical
native evidence are preserved for WG-02-D. No new geographic calibration or
independent acceptance is asserted.
