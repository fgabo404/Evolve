# Tectonic experiments: methods and preserved measurements

This index consolidates R/P0/CAL01, Influence CAL01/FINAL and Mantle CAL01/CAL02
methods and results. The profiles actually selected later remain authoritative:
[R](../../../../engine/worldgen/layers/tectonics/calibration.md),
[M](../../../../engine/worldgen/layers/tectonics/motion-calibration.md),
[Influence](../../../../engine/worldgen/layers/tectonics/influence-profile.md) and
[Mantle](../../../../engine/worldgen/layers/tectonics/e3-final.md).
Experimental alternatives never replace those frozen production policies.

- [R CAL01 archive](#r-cal01-archive) and [statistical source](#cal01-statistical-source).
- [Influence CAL01](#influence-cal01) and [selected-profile verification/costs](#influence-final).
- [Mantle CAL01](#mantle-cal01), [declared CAL02 design](#mantle-cal02-declared-design)
  and [complementary CAL02 results](#mantle-cal02).
- [M measurements and comparison](../../../../engine/worldgen/layers/tectonics/motion-calibration.md).
- [Integrated execution/memory/performance](../readme.md#integrated-execution-evidence).

All measured tables retain their environment, seeds, iteration counts, raw
evidence links and limitations. Historical proposed/not-authorized statements
describe the named increment, not current production. Later owner authority is
tracked in the [consolidated roadmap](../../../../engine/worldgen/layers/tectonics/e-roadmap.md).
Active regression data, all 75 buffers and their manifests remain unchanged.
Retired source and CAL01 evidence retain pinned historical provenance below.

## Retired source provenance

WG-CLEAN-02 removes only these nine files and the three exploratory CLI routes.
Their exact contents are retained at commit e78cda937fc4654545a0a36fed434ffa3832a6e2.
Use that historical checkout for source review; these are not current CLI commands.
Existing delivery-files.csv/local-files.csv inventories remain unchanged records
of their original deliveries, not lists of files still present in this checkout.

- [TectonicInfluenceCalibration.cs](https://github.com/fgabo404/Evolve/blob/e78cda937fc4654545a0a36fed434ffa3832a6e2/tests/worldgen/tectonics/TectonicInfluenceCalibration.cs)
- [MantleCalibrationRunner.cs](https://github.com/fgabo404/Evolve/blob/e78cda937fc4654545a0a36fed434ffa3832a6e2/tests/worldgen/tectonics/MantleCalibrationRunner.cs)
- [MantleSpatialRunner.cs](https://github.com/fgabo404/Evolve/blob/e78cda937fc4654545a0a36fed434ffa3832a6e2/tests/worldgen/tectonics/MantleSpatialRunner.cs)
- [RenderComparisons.ps1.txt](https://github.com/fgabo404/Evolve/blob/e78cda937fc4654545a0a36fed434ffa3832a6e2/tests/worldgen/tectonics/experiments/archive/RenderComparisons.ps1.txt)
- [SummarizeComparisons.ps1.txt](https://github.com/fgabo404/Evolve/blob/e78cda937fc4654545a0a36fed434ffa3832a6e2/tests/worldgen/tectonics/experiments/archive/SummarizeComparisons.ps1.txt)
- [TectonicComparisonRasterizer.cs.txt](https://github.com/fgabo404/Evolve/blob/e78cda937fc4654545a0a36fed434ffa3832a6e2/tests/worldgen/tectonics/experiments/archive/TectonicComparisonRasterizer.cs.txt)
- [TectonicGenerationProfile.cs.txt](https://github.com/fgabo404/Evolve/blob/e78cda937fc4654545a0a36fed434ffa3832a6e2/tests/worldgen/tectonics/experiments/archive/TectonicGenerationProfile.cs.txt)
- [TectonicProfileComparison.cs.txt](https://github.com/fgabo404/Evolve/blob/e78cda937fc4654545a0a36fed434ffa3832a6e2/tests/worldgen/tectonics/experiments/archive/TectonicProfileComparison.cs.txt)
- [readme-cal01.md.txt](https://github.com/fgabo404/Evolve/blob/e78cda937fc4654545a0a36fed434ffa3832a6e2/tests/worldgen/tectonics/experiments/archive/readme-cal01.md.txt)

All 38 default groups, historical CAL01/CAL02 controls, the 75 buffers and their
manifests, locks, raw measurements and visual evidence remain. Frozen-profile
and integrated performance tools remain available for MEM-01/PERF-01 review.
CLEAN-02 did not authorize further cleanup. The subsequent CLEAN-03 retirement
is recorded below; E5 is not started and GATE-01 remains pending.

## CAL01 evidence retirement

WG-CLEAN-03 retires exactly 23 PNGs and areas.csv, cases.csv, local-files.csv,
checks.txt and summary.csv from this checkout. Their exact historical content
remains at commit 209b9c199e71bcbbba176dbdd08a4a86c50d3459; current links below
and the image index point there. No historical result is regenerated or changed.
The original cases.json/profiles.json remain active inputs, and environment.json,
seeds.json and image-index.md remain. Other experiments, captures, raw metrics,
the 75 buffers/manifests and observations INFO-02/MEM-01/PERF-01/GATE-01 are
preserved. Historical "retained" statements in consolidated reports describe
their original deliveries; they do not imply that these 28 files remain local.

## R CAL01 archive

The owner selected profile R after CAL01. Current production uses only frozen
tectonic-partition-r-v2, revision 2. Historical P0/CAL01 evidence is retained;
its local-only/pending approval statements describe that earlier experiment and
are superseded by the final record in
[calibration.md](../../../../engine/worldgen/layers/tectonics/calibration.md).

## Preserved evidence

- [Original P0 measurements](../candidate-calibration.txt): unchanged archive.
- cal01/profiles.json and seeds.json: exact experiment definitions and samples.
- cal01/cases.json: retained complete case data and active R compatibility input.
- [Historical cases.csv](https://github.com/fgabo404/Evolve/blob/209b9c199e71bcbbba176dbdd08a4a86c50d3459/tests/worldgen/tectonics/experiments/cal01/cases.csv)
  and [areas.csv](https://github.com/fgabo404/Evolve/blob/209b9c199e71bcbbba176dbdd08a4a86c50d3459/tests/worldgen/tectonics/experiments/cal01/areas.csv):
  retired derived tables; the original experiment covered 375 cases and 5,250 plate rows.
- [Historical checks.txt](https://github.com/fgabo404/Evolve/blob/209b9c199e71bcbbba176dbdd08a4a86c50d3459/tests/worldgen/tectonics/experiments/cal01/checks.txt): retired CAL01 coverage/connectivity/replay log.
- [Historical summary.csv](https://github.com/fgabo404/Evolve/blob/209b9c199e71bcbbba176dbdd08a4a86c50d3459/tests/worldgen/tectonics/experiments/cal01/summary.csv): retired statistics; environment.json remains local.
- [image-index.md](cal01/image-index.md): pinned historical links for all 23 retired PNG comparisons.
- [Historical local-files.csv](https://github.com/fgabo404/Evolve/blob/209b9c199e71bcbbba176dbdd08a4a86c50d3459/tests/worldgen/tectonics/experiments/cal01/local-files.csv): retired pre-finalization inventory, not a current
  delivery manifest; some source paths were archived and scene files removed.
- [Historical archive](https://github.com/fgabo404/Evolve/tree/e78cda937fc4654545a0a36fed434ffa3832a6e2/tests/worldgen/tectonics/experiments/archive):
  six original code/profile/tool/readme snapshots, retired by WG-CLEAN-02.
  Their .txt suffixes excluded them from compilation and runtime selection.

The 23 bulky .scene files held regenerable centers/masks/owners used to make
the PNGs. They were removed during final cleanup; no original numeric result,
profile, PNG or compatibility evidence was deleted. No generated graphics are
bundled into Engine or Game. The historical source snapshots have no build dependency
on Windows GDI+, old models, System.Drawing.Common or a dynamic profile factory.

Historical CLI options --compare-profiles/--export-control-maps and the
production experiment factory have been removed. Do not invoke archived
instructions against frozen production or overwrite historical data. Any
future comparative experiment needs separate authorization/workflow.

Current executable verification and measurement commands:
[tests readme](../readme.md).
The complete final delivery inventory is [delivery-files.csv](../delivery-files.csv).


## Influence CAL01

Historical record consolidated from [the baseline document](https://github.com/fgabo404/Evolve/blob/b0efc80612ab327764549b09277e9b8784d2bbde/engine/worldgen/layers/tectonics/e2-calibration.md). Its delivery dates, measurements and pending decisions describe that increment, not new CLEAN-01 execution or acceptance. Later authorizations are recorded in the current roadmap.

### Numerical policy and historical relation

The formula is `max_v a[v,c] * exp(-(d(v,x)/R)^2)` for integer Grid distance
`d <= K`, with inclusive `K=min(N-1,ceil(double(R)*double(cutoff)))`.
Use actual Grid neighbor queries, horizontal wrapping and bounded poles.
Distance to any boundary endpoint is computed separately and is independent
of amplitude/channel. An empty boundary set is rejected rather than returning
a fabricated finite distance; actual fourteen-region M results have boundaries.

E1 audit **MINOR-02** is addressed in the design and internal parameter checks:
both stored float radius and cutoff must be finite and strictly positive.
Validate product/ceiling representability as int before clipping to N-1;
throw OverflowException for excessive reach or an unrepresentable resolved
float radius. Invalid/nonfinite inputs throw ArgumentOutOfRangeException.
No numeric cutoff interval has been approved. Values below 1 and above 5 are
tested as valid when their reach is representable; legacy limits are not adopted.

Proposed experimental evaluation order, not a frozen Influence revision:

1. Resolve `float(max(double(minimum),double(fraction)*min(columns,rows)))`.
2. Promote stored radius/cutoff to double for reach/kernel evaluation.
3. Store `(float)Math.Exp(-Math.Pow(distance/(double)radius,2))` once per shell.
4. Multiply each source float by that stored float weight, rounding to float
   before maximum reduction. No fused accumulation or double-product shortcut.
5. Traverse ascending CellId sources and canonical Grid directions. Maximum
   reduction with finite nonnegative amplitudes is independent of input order.
   Canonical positive zero is retained, including underflow; zero fields remain
   zero. No output normalization is performed.

This preserves the operation shape of historical Spread reviewed in
[Historical source review](../../../../engine/worldgen/layers/tectonics/e-architecture.md#historical-source-review), without importing HexTopology,
ushort distance arrays, mutable State or legacy settings. The N-1 traversal cap
omits no shortest path on this connected N-cell graph. Unlike the old unchecked
cast, integer overflow is rejected before allocation. Huge radii can still be
valid but expensive; representability is not a performance acceptance criterion.

### Candidate set (all preliminary)

All candidates have minimum radius 1. Fraction/cutoff values below are local
test-harness inputs, absent from normal production execution and not assigned
an approved Influence revision.

| Candidate | Fraction | Cutoff | Radius Small/Medium/Large | Inclusive reach Small/Medium/Large |
| --- | ---: | ---: | --- | --- |
| NARROW | .01 | 3 | 1 / 1.5 / 2 | 3 / 5 / 6 |
| HISTORICAL | .02 | 3 | 2 / 3 / 4 | 6 / 9 / 12 |
| WIDE | .04 | 3 | 4 / 6 / 8 | 12 / 18 / 24 |
| SHORT-CUTOFF | .02 | 2 | 2 / 3 / 4 | 4 / 6 / 8 |
| LONG-CUTOFF | .02 | 4 | 2 / 3 / 4 | 8 / 12 / 16 |

These isolate narrower/wider radius and shorter/longer tails. The same source
amplitudes and fourteen R/M plates are used for every candidate in each case.
The Gaussian reaches 1/e at distance R; integer shell rounding can include a
last shell beyond the continuous cutoff multiple. This is deliberate historical
semantics, not an unrecorded distance approximation.

### Reproducible measurements

[Raw evidence](influence-cal01/raw/environment.json):
.NET 10.0.13, SDK 10.0.402, Windows 10.0.26200, x64 OS/process,
Intel64 Family 6 Model 154 Stepping 3, GenuineIntel; 16 logical processors.
Stopwatch frequency 10,000,000 Hz. Release, one process/thread,
DOTNET_TieredCompilation=0. No dedicated-machine/isolation guarantee.

Three sizes x seeds {0,-1,long.MaxValue} x five candidates = **45 cases**.
Each has one complete warmup (batch 0) followed by three measured batches,
one operation per phase per batch: **135 measured runs**. All 180 warmup/measured
runs hash the complete distance/C/E/S fields and require identical hashes for
equivalent case settings. All four phases warm up before measured batches.

GC.GetTotalMemory(true) before/after each phase is outside its timer. Allocation
uses current-thread allocated-byte deltas. Delegates are constructed before
timing; phase rows, hashes, distribution analysis and serialization are outside
timing/allocation windows. Source extraction's own enumerators/boundary copy
are included. Each operation builds a whole-map component; costs below are not
per-cell nanoseconds. Retained deltas are signed noisy managed-heap observations,
not peak memory, leak proof or process working set. The cold empty-operation
control recorded 0 allocated bytes, 0.1084 ms and -64 retained bytes; it includes
first-call JIT and is not subtracted from warmed measurements.

- [timings.csv](influence-cal01/raw/timings.csv):
  720 phase rows, explicitly marked warmup vs measured; phase time/allocation/
  retention, radius/cutoff/reach, active sources, source-cell visits, attenuation
  evaluations and channel products.
- [fields.csv](influence-cal01/raw/fields.csv):
  405 measured channel rows, full-result SHA-256, maxima/means/p50/p90/p99,
  coverage, channel overlap, seam/polar/interior summaries.
- [summary.csv](influence-cal01/raw/summary.csv):
  nine measured samples per size/candidate/phase (three seeds x three batches),
  min/conventional median/max and allocation/retention ranges. Raw per-seed
  batches permit separating machine variation from seed-dependent workloads.

Field quantiles use `sorted[floor(q*(N-1))]`; timing summaries use the conventional
median (averaging the two central samples for an even count).

#### Gaussian time and allocation

Median milliseconds [minimum, maximum] over nine measured runs; bytes allocated
per run (fixed within each row). These are actual local measurements, not
universal thresholds or claims of acceptance.

| Candidate | Small ms | Medium ms | Large ms | Allocated bytes S / M / L |
| --- | --- | --- | --- | --- |
| NARROW | 5.462 [4.925,5.936] | 37.198 [23.329,40.251] | 78.378 [65.753,98.716] | 480184 / 1080192 / 1920200 |
| HISTORICAL | 28.046 [24.307,40.449] | 147.140 [135.537,159.183] | 337.884 [283.067,403.138] | 480200 / 1080208 / 1920224 |
| WIDE | 109.167 [105.527,182.948] | 586.431 [545.609,685.804] | 1409.070 [1317.069,1550.772] | 480224 / 1080248 / 1920272 |
| SHORT-CUTOFF | 10.831 [9.036,17.655] | 63.768 [56.112,74.771] | 160.330 [149.227,198.262] | 480192 / 1080200 / 1920208 |
| LONG-CUTOFF | 49.846 [43.655,75.640] | 259.048 [222.176,285.941] | 637.700 [570.978,709.079] | 480208 / 1080224 / 1920240 |

Within-case Large/HISTORICAL batch variation (minimum / median / maximum ms)
was 283.067 / 346.257 / 358.166 for seed 0; 316.485 / 320.540 / 336.119
for -1; and 337.884 / 344.101 / 403.138 for long.MaxValue. Variation is
reported, not removed as an outlier or hidden by a pooled average.

Gaussian allocations are approximately 24N bytes: 12N retained channel values,
12N reusable traversal scratch, plus attenuation table/objects. There is no
N-sized allocation per source. Large retained Gaussian deltas ranged
951,784..968,232 bytes across candidates/batches, near the 960,000-byte value
payload, with GC observation noise. This does not include concurrently live
sources/distances/R/M/decoder/harness or future packed publication copies.

| HISTORICAL phase | Median ms S / M / L | Mean allocated bytes S / M / L |
| --- | --- | --- |
| Source extraction | .710 / 1.529 / 2.422 | 350304 / 722520 / 1224720 |
| Boundary-distance BFS | 3.044 / 9.453 / 16.713 | 160072 / 360072 / 640072 |
| Structural/range validation | 3.457 / 9.930 / 17.288 | 0 / 0 / 0 |

Distance allocation is approximately 8N (uint result plus int queue), with 4N
retained data. Source retained data is approximately 13N (three floats plus
boundary bool); extraction also includes temporary boundary records. See raw
summary for actual signed GC ranges. Structural validation verifies finite
nonnegative/canonical values, source-channel bounds and exact nearest-boundary
distance invariants through zero membership, neighbor Lipschitz bounds and
descent paths. **It does not recompute the Gaussian envelope**. E4's proposed
full-field decoding validation may roughly double Gaussian work and is not
implemented or benchmarked here.

Large had 3,665..3,918 active source cells. Source-cell visits per run ranged:
NARROW 462,744..494,304; HISTORICAL 1,698,829..1,814,541;
WIDE 6,442,018..6,881,976; SHORT 789,170..842,918;
LONG 2,947,266..3,148,217. Each visit performs three channel products.
Actual exponential evaluations are only K+1 per field: Large 7/13/25/9/17
for the table's candidate order, cached across all source traversals. BFS still
dominates; this is not a constant-cost nearest-source approximation.

### Field comparison and implications

Coverage below is the fraction with Compression >=1% of that run's maximum
Compression source amplitude, averaged over the three seeds (batch 1 only;
repeated batches have identical fields). Overlap means at least two channels
exceed their respective 1% source maximum. Thresholds are analysis labels only,
not physical cutoffs, new approved settings or per-world value normalization.

| Candidate | Compression coverage % S / M / L | Channel overlap % S / M / L | Nonzero Compression % S / M / L |
| --- | --- | --- | --- |
| NARROW | 15.81 / 15.48 / 14.80 | 19.42 / 18.92 / 19.03 | 29.24 / 29.59 / 25.95 |
| HISTORICAL | 29.81 / 29.53 / 28.32 | 34.69 / 34.26 / 34.45 | 49.87 / 48.03 / 46.78 |
| WIDE | 54.28 / 54.11 / 52.58 | 59.67 / 59.39 / 59.88 | 80.17 / 78.82 / 77.88 |
| SHORT-CUTOFF | 29.81 / 29.53 / 28.32 | 34.69 / 34.26 / 34.45 | 36.45 / 34.44 / 33.20 |
| LONG-CUTOFF | 29.81 / 29.53 / 28.32 | 34.69 / 34.26 / 34.45 | 61.83 / 60.01 / 58.91 |

Wider radius broadens the modeled boundary signal and increases competing
channels inside plates; it does not create more physical force or classify
crust. Narrower radius leaves more quiet interior. Approximate scale consistency
across sizes is visible in these samples, not a guarantee over all seeds.

For Large, mean Compression was .429789 / .813054 / 1.585418 for
NARROW/HISTORICAL/WIDE. At fixed radius, SHORT and LONG gave .811500 and .813058:
cutoff 4 mainly preserves extremely weak tails at substantially greater cost.
Equal 1% coverage does not imply bit-identical fields or downstream equivalence;
tiny tails can matter to future response models that are not yet implemented.

Seam means use first/last columns; polar means use first/last rows. HISTORICAL
Compression seam means S/M/L were .459268/.859252/.754320 and polar means
.376750/.239579/.334212. Topology correctness is established by independent
fixtures, not by demanding equal geographic-band means. Interior here means
boundary distance >=2R, so each candidate can select a different population;
its mean is conditional, not a same-cell controlled difference. HISTORICAL
interior Compression means were .007494/.006483/.005897. Raw rows preserve the
other channels and distributions for review.

**Technical recommendation:** review radius/coverage first, then the tail
dynamic range needed by later geology. Retain HISTORICAL as the comparison
anchor, examine SHORT against it for tail/cost tradeoffs, and keep NARROW/WIDE
as explicit narrower/broader alternatives. Do not select solely by appearance
or runtime. No winner, numeric revision, compatibility golden or final profile
is approved by this report.

### Executed correctness and regressions

[Validation logs](influence-cal01/validation/tectonics.txt)
record **21/21 Tectonics groups**: all original seventeen plus four new groups.
The new tests exercise actual internal Engine components, without GPU:

- Endpoint maxima, shared edges, simultaneous channels, quiet/unequal sources,
  input ownership and canonical zero.
- Invalid amplitudes/radius/cutoff, default struct rejection, checked overflow,
  float extremes/underflow and valid values outside historical cutoff bounds.
- Complete 20,000-cell sparse-source envelopes using independent Offset BFS,
  direct reversed all-source maxima and exact float-bit comparisons; separate
  complete nearest-boundary oracle. Successive/inclusive/following shells,
  stronger farther source, reordered inputs, seam and polar cases.
- All sizes x five seeds {0,1,-1,long.MinValue,long.MaxValue} x all four world
  types: complete replay equality, stable distance fields, unchanged R/M payload,
  fourteen plates, schema 1/features 7 and absent published Influence. Real dense
  fields additionally compare six seam/polar/interior targets per size/seed
  against all-source expectations using independent target BFS. This is not
  an exhaustive all-target oracle for every dense field.

Original fifteen B and fifteen M full buffers remain untouched and match;
all 75 archived R and all 75 M cases pass existing regressions. Grid passes
1,160,000 geometry BFS plus 1,160,000 Grid API comparisons and existing A/B/C/D
checks. Laboratory **19/19**, menu **16/16**, Release Engine and Game **zero
warnings/errors**. git diff --check and the staged diff whitespace check passed.
Initial sandbox
restore could not read the user NuGet.Config; the authorized rerun with access
completed successfully. That access failure is not a passed build.
The compiled Game ProductVersion is v0.0.44, read from the existing centralized
game version configuration. Engine retains its existing SDK assembly-version
policy; changing that unrelated configuration is outside E2-CAL01.

The [file inventory](influence-cal01/delivery-files.csv)
lists all 26 added/modified paths. Documentary checks verified 40 local Markdown
targets (zero missing), headers/comment syntax in all six new C# files,
calibration row/hash counts and an empty diff for protected CORE/Grid/R/M/UI/
vector paths. No files are deleted. Console logs were transcribed from the
PowerShell default encoding to UTF-8 with exact decoded-content comparisons.


## Influence FINAL

Historical record consolidated from [the baseline document](https://github.com/fgabo404/Evolve/blob/b0efc80612ab327764549b09277e9b8784d2bbde/engine/worldgen/layers/tectonics/e2-final.md). Its delivery dates, measurements and pending decisions describe that increment, not new CLEAN-01 execution or acceptance. Later authorizations are recorded in the current roadmap.

### TEST-01: independent and complete verification

The normal Tectonics executable passes **24/24 groups**, retaining all original
21. The three additions exercise actual internal Engine code and complete
review fixtures, with no OpenTK/GPU dependency:

| Requirement | Executed evidence |
| --- | --- |
| Exact selected policy | Identifier/revision/constant bits and effective radius/reach for every MapSize. |
| Complete real M source extraction | Direct decoding of stored normal/tangential words into independent per-endpoint maxima; compare every source channel and boundary-membership bit on fifteen maps. No production Convergence/Divergence/Shear accessor used as expected-value logic. |
| Exact distances | Independent explicit Offset multi-source BFS; compare all uint distances. Zero membership includes quiet edges, independent of channel amplitude. |
| Complete real envelopes | Target-centered BFS, opposite traversal order, independent Offset neighbors, direct per-source exp/Pow without production weight tables or traversal. All targets, all channels and exact float words for 3 sizes x 5 seeds: 725,000 cells and 2,175,000 floats. |
| Dense case | Every Small cell is a source with varied positive channel amplitudes; all 20,000 distances and 60,000 float values match. This is a test-only controlled field, not an extra plate/world model. |
| Sparse/edge/numeric cases | Preserved CAL01 full sparse envelopes and independent BFS; stronger farther source, shared endpoints, simultaneous channels, permutation, seam/poles, final inclusive/following shell, invalid/nonfinite/negative inputs, checked overflow and canonical underflow zeros. |
| Immutability/corruption | Changing original sample arrays does not change retained outputs; deliberate reflection injection of an in-range wrong candidate passes structural checks but fails complete recomputation; NaN is rejected. No mutator is exposed to facilitate tests. |
| Complete references | Every decompressed byte and SHA-256 matches all 60 size/seed/world-type cases; same raw fields across equivalent world types and unchanged R/M full-buffer bindings. |

Full real oracles use seeds 0,1,-1,long.MinValue,long.MaxValue. The dense fixture
adds 20,000 cells to the unique all-target coverage above. No dense/real target
sampling is substituted for these checks. Preserved CAL01 six-target dense-map
checks remain additional sampled evidence and are not mislabeled exhaustive.
Same-production recomputation is explicitly distinct from the independent
oracle; both are measured and validated separately.

### Review vectors and hashes

[Manifest](../influence-vectors/manifest.json):
60 explicit size/seed/world-type cases referencing fifteen unique complete
buffers. Each decoded row is uintLE distance plus three float32LE channel words
in ascending CellId order, exactly 16N bytes. No production schema header or
LayerData publication is added. Data totals **11,600,000 raw bytes**, compressed
losslessly into **757,644 bytes** across fifteen Brotli files (metadata excluded).

Each manifest case records profile/revision/parameter words, dimensions, raw
and compressed SHA-256, and original Ownership/Motion full-buffer SHA-256.
The exporter verified policy, complete independent oracles and all-world-type
replays before pinning the review references. The normal suite verifies exact
bytes against fresh production fields; it never regenerates historical vectors.
All fifteen B and fifteen M fixtures, 75 archived R and 75 M cases remain intact.
All nine archived CAL01 HISTORICAL full-field hashes (three sizes x seeds
0,-1,long.MaxValue) also match these new reference hashes exactly.

Seed-zero raw field hashes (all four world types):

| Size | SHA-256 |
| --- | --- |
| Small | 100616616A27C2EC741F504245867F7BD648855CA4651957C65FF89D73A77DBE |
| Medium | 48B527ED647830908F2A0B89A34C890313CF38E3E53E756A9D15929D6B9D538A |
| Large | 4D6C0ABCCB01773A3F018C7A7C9532B953695F748E569155B0E520BF96217DD3 |

The manifest supplies all remaining seeds and compressed/R/M hashes. Raw hashes
identify the numeric contract; compressed hashes protect the fixture files and
do not promise identical compressor output on other runtime versions.

### PERF-01: separated costs

[Environment](../validation/influence-final/performance/environment.json):
.NET 10.0.13, Windows 10.0.26200, x64 OS/process, Intel64 Family 6 Model 154
Stepping 3 (GenuineIntel), 16 logical processors, Stopwatch 10 MHz. Release,
one thread, DOTNET_TieredCompilation=0. No dedicated-machine claim.

Nine cases: three sizes x seeds 0,-1,long.MaxValue. One warmup then three
measured batches per case, one whole-map operation per phase per batch.
[216 raw phase rows](../validation/influence-final/performance/timings.csv)
retain 54 warmup and 162 measured rows. Each case checks complete replay hashes,
source extraction and the independent full-field oracle. Per-case
[summaries](../validation/influence-final/performance/summary.csv)
show min/conventional median/max across repeated batches, allocations and
signed retained-GC ranges. Warmups are excluded, not discarded from evidence.

Median milliseconds [minimum, maximum], pooling the nine measured samples
per size/phase (three seeds x three batches):

| Phase | Small | Medium | Large |
| --- | --- | --- | --- |
| Extract sources | .559 [.514,.620] | 1.291 [.955,1.638] | 2.183 [2.066,2.621] |
| Boundary distance | 2.442 [2.183,2.675] | 8.807 [4.939,11.511] | 15.729 [15.269,16.477] |
| Gaussian | 20.931 [19.155,22.567] | 128.613 [71.183,164.411] | 311.899 [294.049,323.711] |
| Structural validation | 2.760 [2.475,2.891] | 8.911 [5.624,11.445] | 15.793 [15.488,19.018] |
| Production recomputed validation | 25.875 [24.450,28.641] | 143.853 [80.772,149.793] | 343.105 [327.297,396.846] |
| Independent complete-oracle validation | 30.408 [28.509,33.204] | 228.780 [132.733,231.321] | 695.825 [692.734,744.358] |

For Large Gaussian, within-seed min/median/max ms: seed 0,
317.007/319.031/323.711; seed -1, 294.049/299.084/301.659; long.MaxValue,
311.659/311.899/315.754. Seed-dependent workload and repeated-run variation
are visible separately in raw rows; no outlier trimming or universal threshold.

The paired per-run added cost of replacing structural-only checks with full
production recomputation has median **23.217 / 134.583 / 327.571 ms** S/M/L.
Gaussian construction plus recomputed validation, paired per run, has median
**47.450 / 273.363 / 654.792 ms**. The validation includes structural scanning,
fresh distance BFS, a fresh Gaussian and all-bit comparison; these totals do
not include initial source extraction/distance creation or future schema packing.
Independent-oracle validation separately includes independent distances/target
envelopes and exact comparison, using independent M source decoding prepared
outside its timing. It is not called by the production validator.

#### Allocation and retention

| Phase | Allocated bytes per operation S / M / L |
| --- | --- |
| Sources | 350304 / 722520 / 1224720 (means across seeds) |
| Boundary distance | 160072 / 360072 / 640072 |
| Gaussian | 480200 / 1080208 / 1920224 |
| Structural validation | 0 / 0 / 0 |
| Production recomputed validation | 640272 / 1440280 / 2560296 |
| Independent complete-oracle validation | 560160 / 1260160 / 2240160 |

Production recomputation allocates about 32N additional bytes (new Gaussian
output/traversal plus distance result/queue), but releases its temporary result;
Large retained delta was +4,152..+8,184 bytes, a noisy GC observation. Gaussian
Large retained delta ranged 930,960..968,232 bytes near its 960,000-byte channel
payload. The independent oracle retains its returned four-word result during
measurement: Large +1,280,024 bytes, with additional temporary queues/marks.
These deltas are not peak heap, process memory or leak proof. Sources/distances,
reference inputs, R/M and future packed copies can coexist and are excluded
from those per-phase retention interpretations.

Delegates are created before timing; row objects, hashes, CSV/JSON output and
analysis are outside operation allocation/time windows. GC.GetTotalMemory(true)
runs before/after outside the timer; allocated bytes use the current thread.
An empty-operation diagnostic after warming the measurement wrapper reports
zero allocated bytes, .0529 ms and -40 retained bytes; its separate delegate
may still include first-call JIT. It is recorded, not treated as a calibrated
timing floor or subtracted. Source extraction includes
its existing GetBoundary normal reconstruction and boundary materialization.

Active source ranges S/M/L: 1,802..1,884 / 2,788..2,845 / 3,665..3,918.
Source-centric Gaussian visits: 225,661..235,971 / 743,972..760,894 /
1,698,829..1,814,541. Cached table exponentials are K+1 = 7/10/13;
the oracle does not use a table. The raw Visits column counts Gaussian
source-cell pairs, oracle target-neighborhood visits, or N scanned cells for
linear phases; it is not a claim that these different operations have equal cost.

**Recommendation for E4 review:** quantify and explicitly approve the one-time
complete-validation cost and temporary copies before integration; reuse the
validated immutable view instead of revalidating per frame/accessor. No faster
model, trusted-builder shortcut, budget or profile change is adopted here.

### Regressions, observations and limitations

[Executed logs](../validation/influence-final/tectonics.txt):
Tectonics 24/24; Grid complete with 1,160,000 geometry + 1,160,000 Grid API BFS
comparisons; Laboratory 19/19; menu 16/16. Release Engine, Game and check project
builds have zero warnings/errors. VERSION and compiled Game display metadata
are v0.0.45; Engine's existing SDK assembly-version policy is unchanged.
No GUI validation was needed or performed for this headless-only change.

| Observation | Delivery status |
| --- | --- |
| TEST-01 | Expanded complete oracles and review vectors implemented/executed; independent assessment and profile acceptance pending. |
| PERF-01 | Complete structural/recomputation/independent-oracle costs and allocations measured; no approved performance budget or E4 strategy inferred. |
| E1 MINOR-02 | Previously resolved finite-positive cutoff/checked reach policy preserved, with old regression evidence retained. |
| E1 MINOR-01 | Schema-1/schema-2 reader compatibility remains pending for E4; active codec untouched. |
| GATE-01 | N01 PASS by owner declaration; N02-N17 PENDING, no native/DPI/GPU closure. |

The owner's specifications communicate CAL01 acceptance with observations;
a standalone CAL01 independent audit report is not tracked or supplied here.
The reported observations are followed without inventing a new audit verdict.
Only the recorded .NET/OS/CPU environment and five correctness/three performance
seeds are verified; no cross-platform bit identity, geophysical realism or
hardware-independent timing guarantee is claimed. Historical CAL01/D/FIX01
evidence and original R/M fixtures are preserved.

The proposed profile and complete references are ready for independent review
without another numeric change being recommended. Definitive freezing remains
the owner's decision after architectural review and independent audit.
Stop after E2-FINAL publication; no E3/E4, Layer 02, merge or Layer 01 closure.


## Mantle CAL02 declared design

Historical record consolidated from [the baseline document](https://github.com/fgabo404/Evolve/blob/b0efc80612ab327764549b09277e9b8784d2bbde/engine/worldgen/layers/tectonics/e3-cal02-design.md). Its delivery dates, measurements and pending decisions describe that increment, not new CLEAN-01 execution or acceptance. Later authorizations are recorded in the current roadmap.


Baseline v0.0.46 / aadfb5775cdb95c449beb8b18fd922d59af19b8f, clean
world-tectonics. All new numerical alternatives live exclusively in the
headless test project. Canonical Engine code, sampler, RNG, geometry, normals,
R/M/Influence and CAL01 CSVs remain unchanged. BALANCED is the conceptual
direction, not an accepted numerical profile. See [report](readme.md#mantle-cal02).

### Operators and units

Let P=PeriodWidth, s the length-unit conversion, ell=s the regular hex side,
A=(3*sqrt(3)/2)*s*s the full regular hex area, d the actual periodic distance
between approved float centers times s, n the approved unit normal and
f=double(phi[i])-phi[j]. Use the same canonical i<j edge order and paired signs.

| Operator | Horizontal coefficient multiplying f*n | Vertical coefficient multiplying f | Units |
| --- | --- | --- | --- |
| R0 | 1 | 1 | Original dimensionless graph diagnostics; call unchanged CAL01 builder. |
| R1 | 1/(3*d) | 1/(3*d) | Potential per length; horizontal negative-gradient reconstruction in a regular six-neighbor interior. Vertical is a summed gradient proxy, not a physical divergence. |
| R2 | ell/(2*A) | ell/(A*d) | Horizontal potential/length, vertical potential/length squared; equal-area finite-volume negative Laplacian. |

The factor 3 in R1 follows from sum of the six n*n-transposes=3I. R2 follows
from shared-edge length and cell area; its horizontal reconstruction reproduces
an affine negative gradient in a regular interior. Missing polar faces are
closed/no external flux; boundary gradient consistency is not claimed.
All cells use the same full-hex area, so paired vertical terms conserve the
global sum (and area-weighted sum) ideally. No per-degree renormalization.

Compare s=1 (native hex-side units) and s=1/P (width-one cylindrical units).
This is an explicitly declared coordinate-unit choice, not rescaling by
observed RMS. Native maps grow in physical extent as dimensions grow; native
R1/R2 alone cannot guarantee resolution-independent magnitudes. Fixed-width
R2 derives its scale from ell, A and d, rather than an empirical map-size factor.

### Geometry and sampling

A0 calls the unchanged MantleNoiseFields.Build. A1 calls the same immutable
sampler/seeds with xSampler=X/P*Columns and ySampler=Y/P*Rows (instead of
Y/H*Rows). Thus wavelengths P/f match on the two physical axes, while X remains
periodic and Y open. No new topology/projection or sampler change.

For every actual octave k=f,2f,4f record axis samples per wavelength and the
largest edge advance |dx|*kx+|dy|*ky, where kx=k/P and ky=k/H (A0) or k/P (A1).
Classify the modeled octave envelope: advance >=.5 insufficient (Nyquist
boundary), .25<advance<.5 warning, <=.25 twofold Nyquist margin. This is a
proposed verifiable base-octave screen, not proof of alias-free cubic noise,
which is not strictly band-limited. A frequency-24 diagnostic must exercise
the insufficient classification; it is not an additional Mantle candidate.

Measure noise/potential responses to shifts (0,0),(.375,0),(0,sqrt(3)/4),
(.375,sqrt(3)/4): quarter-column/quarter-row offsets in native coordinates.
Influence stays fixed at the original cells; no invented interpolation of
tectonic inputs. Record seam roundoff and shifted full-field differences.

### Isolated candidate matrix

Sizes: Small/Medium/Large. Seeds: 0,-1,long.MinValue,long.MaxValue. All weights
2/2/2, frequencies 2/6, Vref=1, A0 and R0 unless the row changes them.

| Row | Only intended change |
| --- | --- |
| CONTROL | Exact BALANCED CAL01 hash reproduction. |
| R1-NATIVE / R2-NATIVE | Operator R1/R2 with s=1. |
| R1-WIDTH / R2-WIDTH | Operator R1/R2 with s=1/P, explicitly different units. |
| A1 | Geometry policy only, R0. |
| LOW / HIGH | Frequencies 1/3 or 4/12 only. |
| VREF-Q25 / VREF-Q50 / VREF-Q75 | Vref only, derived as described below. |
| TECTONIC-DOM / BROAD-DOM | CAL01 weight controls 4/1/1 and 1/4/1, checked against archived hashes. |
| COMBINED-A1-R2 / COMBINED-A1-LOW-R2 | Prespecified interaction probes: A1 + R2 width units, optionally low frequencies; no parameter selected from apparent visual uniformity. |

Fifteen rows rather than a Cartesian parameter search. First survey the frozen
C+E distributions on the twelve real worlds. Report zero fraction and positive
cell quantiles. Derive each Vref as float(median of twelve per-world positive
quantiles at .25/.5/.75), giving every world equal weight. No aesthetic rounding;
record decimal values and binary32 words before the main experiments. Retain
Vref=1 as the separate control. Save the fully resolved design JSON before runs.

### Controlled resolution and oracles

In addition to real worlds, sample one continuous field
phi(x,y)=(sin(2*pi*x)+.5*cos(2*pi*y))/1.5 in width-one coordinates at every approved
Grid size. Its known negative gradient/Laplacian provide independent reference
metrics; compare interior rows only for derivative accuracy, all cells for
topology/conservation. No expectation of equal fields from different plate
realizations. Report truncation, input/output rounding and geometry separately.
The fixed analytic amplitude divisor enforces the existing [-1,1] potential
contract; it was present in the initial control code, not fitted to measured RMS.

Independent Offset edge enumeration, float-center reconstruction and scalar
coefficient evaluation compare every alternative output word. Constant/affine
controls, seam/poles, seed replay, invalid inputs and ownership checks apply.
Conservation bounds reuse the mathematical gamma(6)/gamma(N) derivation with
the *represented scaled vertical edge terms*, observed float rounding and
outward-rounded positive bounds. Component limits become 12*maximum edge
coefficient, not the R0 constant 12. No arbitrary geological epsilon.

Metrics: per-phase elapsed time, allocated bytes and signed retained-GC deltas;
all-channel ranges/RMS, z statistics/correlations, boundary/interior summaries,
paired differences from CONTROL, full replay hashes and per-case conservation.
One warmup then three measured batches, with analysis/output outside timers;
separate regression and benchmark execution. No performance budget or new
frozen Mantle vectors. Critical failures prevent publication.


## Mantle CAL01

Historical record consolidated from [the baseline document](https://github.com/fgabo404/Evolve/blob/b0efc80612ab327764549b09277e9b8784d2bbde/engine/worldgen/layers/tectonics/e3-calibration.md). Its delivery dates, measurements and pending decisions describe that increment, not new CLEAN-01 execution or acceptance. Later authorizations are recorded in the current roadmap.

### Exact experimental numerical and seed policy

Physical centers are the approved float Vector2 coordinates. Sample at
`xSampler=(double)center.X/PeriodWidth*Columns` and
`ySampler=(double)center.Y/MapHeight*Rows`, using the existing double sampler.
Offset column is never substituted for physical X. X wraps through the existing
periodic lattice; Y remains open. Frequencies obey positive broad < regional
and the sampler's frequency <= int.MaxValue/4 limit. Noise is validated in [-1,1].

Promote stored Influence floats and candidate floats before arithmetic:

```text
z = (double(Extension)-Compression) / ((double(Vref)+Extension)+Compression)
numerator = (double(wt)*z + double(wb)*Nb) + double(wr)*Nr
denominator = (double(wt)+wb)+wr
phi = float(numerator/denominator)
```

Validate finite nonnegative weights, positive double weight sum, finite positive
Vref and nonnegative finite C/E; reject invalid inputs, zero sums and unsupported
frequencies. Store only finite phi in [-1,1], canonicalizing zero. No clamping
or map-dependent rescaling masks an invalid result. Vref is diagnostic
cm/year-equivalent; all four mantle channels are dimensionless proxies.

Candidate domain: ASCII bytes `57 47 30 31 4D 4E 54 31` (`WG01MNT1`), explicitly
little-endian ulong **0x31544E4D31304757**. Construct a fresh current SplitMix64
stream with `DeriveSeed(request.Seed,Tectonics) XOR domain`; its first draw
seeds Nb and second seeds Nr. No draw is made from the original stage stream.
Independent packing/stream checks cover seeds 0,1,-1,long.MinValue,long.MaxValue;
the original three R/M draws remain unchanged. This is a candidate seed policy,
not a frozen Mantle revision. World type does not enter this calculation.

Traverse CellId ascending, then the existing North/NE/SE/S/SW/NW direction order,
handling only i<j. Reuse the approved periodic unit normal for every real edge,
including same-plate edges. Compute `f=double(phi[i])-phi[j]`, `x=f*n.X`, `y=f*n.Y`;
add f/-f to W and the same x/y to both endpoint U/V accumulators. Accumulate
in separate double arrays; cast each final value once to float and canonicalize
zero. No fake polar edges, reverse-edge duplicates or change to plate motion.
Positive W denotes compensating upwelling, negative W downwelling; U/V are
map-direction proxies (east/south), not physical velocity or fluid-solver output.

### Candidate matrix: all provisional

All values below are experimental, local to the test harness. Integer weights
1/2/4 have exact float words 3F800000/40000000/40800000; zero is 00000000.
All Vref values are exactly 1 (3F800000). The matrix varies one structural
choice at a time rather than searching a large parameter space.

| Candidate | Broad / regional frequency | wt / wb / wr | Purpose |
| --- | --- | --- | --- |
| TECTONIC-DOM | 2 / 6 | 4 / 1 / 1 | Two-thirds forcing weight; retains interior noise. |
| BALANCED | 2 / 6 | 2 / 2 / 2 | Equal normalized contributions, comparison anchor. |
| BROAD-DOM | 2 / 6 | 1 / 4 / 1 | Broad-pattern predominance. |
| REGIONAL-DOM | 2 / 6 | 1 / 1 / 4 | Regional-pattern predominance. |
| TECTONIC-ONLY | 2 / 6 | 1 / 0 / 0 | Control isolating frozen Influence response. |
| NOISE-ONLY | 2 / 6 | 0 / 1 / 1 | Control isolating multiscale anomalies. |
| LOW-FREQUENCY | 1 / 3 | 2 / 2 / 2 | Balanced weights, longer spatial wavelengths. |
| HIGH-FREQUENCY | 4 / 12 | 2 / 2 / 2 | Balanced weights, shorter spatial wavelengths and alias-risk probe. |

Two base scales and a 3:1 frequency ratio give separable broad/regional roles;
weights expose directional sensitivity without changing other inputs. Vref=1
sets an explicit diagnostic reference, not an approved physical constant. No
Vref sensitivity sweep is claimed. Frequencies are cycles in the normalized
domain; the sampler's highest octave is 4*frequency. At Small, the high-frequency
case reaches 48 cycles per normalized Y height, about 2.09 vertical row samples
per shortest wavelength. The standard regional case has about 4.19. This is
an analytical sampling-risk observation, not an alias-free certification.

### Conservation and error budget

Use u=2^-53 and gamma(k)=k*u/(1-k*u). For each represented edge f the opposite
vertical contributions cancel exactly in real arithmetic, regardless of the
rounding used to form f. Each vertex accumulates at most six terms. Let
A=2*sum_edges(abs(f)), D=sum_cells(abs(Wdouble)), F=sum_cells(abs(Wfloat)), and
R=sum_cells(abs(double(Wfloat)-Wdouble)). Then conservative bounds on the
**computed sequential double sums** are:

```text
Bdouble = gamma(6)*A + gamma(N)*D
Bfloat  = gamma(6)*A + R + gamma(N)*F
```

The standard accumulation bound follows by bounding the product of at most k
rounding factors by gamma(k). Positive sums/products and subtraction-error
magnitudes are outward-rounded with Math.BitIncrement; gamma's denominator is
rounded downward. Thus computed metadata does not silently underestimate the
bound. Underflow contributions are conservatively covered by outward steps.
These are numerical error bounds, not tunable geological tolerances. Ideal
per-component bound 12 follows from degree <=6 and |phi difference|<=2; validation
allows its next float to cover final rounding, not a calibrated physical cap.

E3 MINOR-01 correction: ideal paired cancellation does not imply an exactly
zero computed global double sum. Medium / seed 9223372036854775807 /
TECTONIC-ONLY records DoubleBalance=1.7763568394002505E-15, within its derived
budget 2.0063475155697538E-08. Finite accumulation can leave nonzero residuals.
This documentary correction does not change the calculation or original CSVs.

| Size | Maximum absolute float residual | Float budget range across candidates/seeds | Maximum budget fraction used |
| --- | ---: | --- | ---: |
| Small | 1.640e-6 | 7.889e-7 .. 4.964e-5 | .06738 |
| Medium | 2.117e-6 | 4.372e-7 .. 6.884e-5 | .06164 |
| Large | 2.687e-6 | 2.960e-7 .. 7.446e-5 | .06149 |

Ranges are across different cases; each residual is checked against its own
budget, not against the minimum budget in another row/candidate. No residual
exceeded its derived case bound. Double budget maxima S/M/L were
6.880e-9 / 2.216e-8 / 4.878e-8. Full signed balances, R bounds and metadata are
retained in [results.csv](mantle-cal01/raw/results.csv).

### Executed oracles and coverage

Tectonics passes **27/27 groups**, preserving the previous 24 and all R/M/
Influence compatibility checks. New E-T05/E-T06 checks exercise actual private
components without calling the same mantle builder as expected-value logic:

- Independent explicit Offset neighbor enumeration, canonical unique pair set,
  float-center reconstruction and periodic unit normals; complete expected U/V/W
  accumulation with exact final float-bit comparison. The oracle preserves
  specified order while independently constructing geometry/edges.
- A second per-vertex divergence calculation uses all incident neighbors in its
  own order and a rounding bound (cast error plus 32*u*sum(abs(terms)), covering
  the two at-most-six-term sums). Vertical edge antisymmetry, exact edge totals,
  pole/seam behavior and derived global budgets are checked.
- Complete potential combination comparisons use independent scalar expression
  evaluation. The unchanged sampler itself is reused and protected by prior
  frozen tests; a second competing noise implementation is not introduced.
- Invalid frequencies/defaults/weights/zero sum/Vref/nonfinite signals, exact
  potential endpoint bounds, evaluation order, zero canonicalization, constant
  potential, convergent/divergent forcing, isolated signed anomalies, noise-only
  forcing without tectonic signal, input ownership and malformed output injection.
- Seed-domain byte order and independent SplitMix64 first/second draws over five
  signed/extreme seeds. Twenty broad-signal center/seam probes at frequency 2
  use a conservative 256*binary64-epsilon guard for coordinate/interpolation
  roundoff; this sampled signal check is not an exhaustive aliasing proof.

Complete candidate tests cover **96 maps** (3 sizes x 4 seeds x 8 candidates):
4,640,000 cells, 13,920,000 U/V/W float comparisons plus complete potential
checks, and 13,862,400 canonical edge instances. Replays compare every cell
between fresh Pangea and RealEarth requests. Other world types retain prior
R/M/Influence exhaustive coverage; new Mantle replay explicitly tests these
two types, not a claimed four-type matrix. Seed variation is measured and
recorded separately from repeatability. No target/edge sampling substitutes
for the complete potential/flux oracles.

Structural production validation checks dimensions, finite/range/canonical-zero
fields, edge counts, balance diagnostics and recomputed stored W sum. It does
not claim to recompute noise or the complete potential/flow algorithm at a
future untrusted codec boundary. Such a boundary is not implemented here;
independent complete oracles provide the present semantic evidence.

### Measurements and spatial distributions

[Environment](mantle-cal01/raw/environment.json):
.NET 10.0.13, Windows 10.0.26200, x64 OS/process, Intel64 Family 6 Model 154
Stepping 3, GenuineIntel, 16 logical processors, Stopwatch 10 MHz. Release,
single thread, DOTNET_TieredCompilation=0; no dedicated-machine guarantee.

Seeds 0,-1,long.MinValue,long.MaxValue; 96 cases, one full warmup followed by
three measured batches, one complete operation per phase. Raw evidence:

- [timings.csv](mantle-cal01/raw/timings.csv):
  1,536 rows, 384 warmup and 1,152 measured; signals, potential, edges and structural
  validation separately. Upstream R/M/Influence generation is excluded.
- [distributions.csv](mantle-cal01/raw/distributions.csv):
  1,152 measured rows, all four channels with min/max/mean/RMS and lower empirical
  order statistics at floor(q*(N-1)) for q=.01,.5,.99.
- [results.csv](mantle-cal01/raw/results.csv):
  288 rows: full four-channel replay hashes, conservation, up/down proportions,
  interior population/potential RMS and Pearson correlation with z.
- [summary.csv](mantle-cal01/raw/summary.csv):
  per-size/candidate/phase min/conventional median/max over twelve measured
  operations (four seeds x three batches), allocation and signed retention ranges.

Below, RMS/correlation/proportions are means over four seeds at Large, using
batch 1 only because repeated batches have identical fields. All channels
remain dimensionless and no per-map normalization is performed.

| Candidate | Potential RMS | FlowX RMS | FlowY RMS | W RMS | Interior potential RMS | phi/z correlation |
| --- | ---: | ---: | ---: | ---: | ---: | ---: |
| TECTONIC-DOM | .18143 | .08463 | .08967 | .09236 | .06426 | .94573 |
| BALANCED | .14660 | .04392 | .05037 | .04629 | .12852 | .55139 |
| BROAD-DOM | .19071 | .02316 | .02893 | .02315 | .19271 | .22820 |
| REGIONAL-DOM | .18929 | .03247 | .05070 | .02396 | .19066 | .12199 |
| TECTONIC-ONLY | .26365 | .12686 | .13346 | .13853 | 0 | 1.00000 |
| NOISE-ONLY | .18749 | .01967 | .03588 | .00483 | .19278 | -.11056 |
| LOW-FREQUENCY | .16170 | .04271 | .04620 | .04618 | .13015 | .61763 |
| HIGH-FREQUENCY | .15647 | .05025 | .06497 | .04784 | .12798 | .56575 |

Interior means boundary distance greater than the complete Influence reach;
C/E are therefore zero there. Counts range S 9,013..9,448; M 20,401..21,669;
L 37,428..39,973. Nonzero interior RMS in noise-weighted candidates demonstrates
modeled intraplate anomalies; TECTONIC-ONLY is identically zero there. This is
not a hotspot, crust or temperature classification. Negative sample correlation
in NOISE-ONLY is incidental in four worlds, not coupling back into tectonics.

Large up/down percentages were near 50/50 for all noise-weighted candidates
(up 49.70..50.21%). TECTONIC-ONLY had 27.36% up and 27.29% down, leaving quiet
cells. Equal global balance does not require equal positive/negative cell counts.
For BALANCED, complete extrema across the four Large worlds were phi
[-.54660,.55856], X[-.40755,.35404], Y[-.46667,.41301], W[-.45618,.45457].
TECTONIC-ONLY's Small W extrema reached [-2.49813,2.49214]; raw distributions
preserve every candidate/size/channel range and quantile.

#### Resolution/frequency limitations

| Candidate | W RMS Small / Medium / Large |
| --- | --- |
| BALANCED | .09586 / .06264 / .04629 |
| TECTONIC-DOM | .19020 / .12482 / .09236 |
| BROAD-DOM | .04801 / .03134 / .02315 |
| REGIONAL-DOM | .05350 / .03315 / .02396 |
| TECTONIC-ONLY | .28514 / .18719 / .13853 |
| NOISE-ONLY | .01847 / .00847 / .00483 |
| LOW-FREQUENCY | .09510 / .06241 / .04618 |
| HIGH-FREQUENCY | .10478 / .06599 / .04784 |

The unscaled graph difference/divergence operators are not resolution-invariant
physical derivatives: finer samples of the same normalized noise reduce edge
differences and vertical divergence. No hidden h or h-squared correction was
introduced. Normalized-domain frequencies also do not guarantee physically
isotropic wavelengths on the actual aspect ratio; noise-only Y/X RMS differs.
HIGH-FREQUENCY increases short-scale gradients and approaches the Small sampling
limit. Neither resolution behavior nor aliasing is considered calibrated away.

### Performance and memory

BALANCED median milliseconds [minimum,maximum] over twelve measured runs:

| Phase | Small | Medium | Large |
| --- | --- | --- | --- |
| Two signals | 6.741 [6.212,7.142] | 12.991 [10.997,15.764] | 19.576 [18.817,22.174] |
| Potential | .268 [.257,.369] | .545 [.466,1.160] | .830 [.781,.989] |
| Edge accumulation + balance diagnostics | 5.525 [5.215,6.357] | 11.511 [10.089,15.880] | 18.286 [17.121,19.713] |
| Structural/balance validation | .253 [.244,.553] | .535 [.439,1.081] | .884 [.826,1.075] |

All candidates compute both signals, even when a control weight is zero, so
control timings do not silently use a different optimized path. Large signal
medians across the eight candidates were 19.576..21.392 ms; individual raw
observations extended to 36.730 ms. No performance budget or universal threshold.
Exact cell counts are 20,000/45,000/80,000 and edge counts 59,600/134,400/239,200.

| Phase | Allocated bytes per run S / M / L | Large retained-GC interpretation |
| --- | --- | --- |
| Signals | 320920 / 720920 / 1280920 | About 16N signal data plus object overhead; request creation/validation included. |
| Potential | 80048 / 180048 / 320048 | About 4N potential data. |
| Edges/diagnostics | 800176 / 1800176 / 3200176 | About 16N retained tuple rows; three temporary double arrays add 24N allocation. |
| Validation | 0 / 0 / 0 | Signed small GC noise, not an independent retained result. |

The current runtime's measured tuple-row allocation is 16N despite three
logical floats, separate from 4N potential storage. Combined retained mantle
values therefore use about 20N bytes in this prototype; no 16N compact-output
claim is made. A future compact storage review can address representation
without changing the mathematical model, but no new publication layout is
implemented by CAL01. Noise/earlier fields and future packing copies coexist;
phase deltas are not peak heap, process memory or proof of absence of leaks.

GC before/after operations is outside timers; allocated-byte deltas are
current-thread. Delegates are constructed before timing. Distribution sorting,
hashing, row objects and file output are outside measured windows. A reused,
warmed empty delegate recorded .0002 ms, zero allocated bytes and -40 retained
bytes; no subtraction is applied. Validation timing is structural/balance only;
independent all-edge test oracles are not included in those timing numbers.


## Mantle CAL02

Historical record consolidated from [the baseline document](https://github.com/fgabo404/Evolve/blob/b0efc80612ab327764549b09277e9b8784d2bbde/engine/worldgen/layers/tectonics/e3-calibration-02.md). Its delivery dates, measurements and pending decisions describe that increment, not new CLEAN-01 execution or acceptance. Later authorizations are recorded in the current roadmap.

### Declared design and exact resolved inputs

[Pre-execution design](readme.md#mantle-cal02-declared-design) specifies formulas, units, independent
oracles, controls, seeds and criteria. Its bounded analytic field was in the
initial test code; the fixed /1.5 amplitude divisor is not fitted to outcomes.
The runner first surveys frozen inputs and persists the resolved
[design.json](mantle-cal02/raw/design.json)
before executing alternatives. Seeds are 0,-1,long.MinValue,long.MaxValue;
all three accepted sizes. Fifteen cases per world, with one-factor comparisons
and two prespecified interaction probes, rather than a Cartesian search.

| Cases | Variable isolated; all unspecified settings remain CONTROL |
| --- | --- |
| CONTROL | Original BALANCED, A0, R0, frequencies 2/6, weights 2/2/2, Vref=1. |
| R1-NATIVE, R2-NATIVE | Geometric operator, native length units. |
| R1-WIDTH, R2-WIDTH | Geometric operator, explicitly width-one length units. |
| A1 | Spatial frequency interpretation only. |
| LOW, HIGH | Frequencies 1/3 or 4/12 only. |
| VREF-Q25/Q50/Q75 | Derived Vref only, BALANCED weights/frequencies unchanged. |
| TECTONIC-DOM, BROAD-DOM | Exact CAL01 weight controls 4/1/1 and 1/4/1. |
| COMBINED-A1-R2 | A1 plus R2 in width-one units. |
| COMBINED-A1-LOW-R2 | Same interaction plus low frequencies; exploratory, not an accepted replacement. |

Candidate seed policy remains the existing experimental WG01MNT1 domain,
with broad/regional draws ordered and isolated from R/M. Float/double potential
arithmetic remains CAL01's exact sequence. All candidate weights and frequencies
remain experimental; no seed policy or profile is newly frozen.

### RES-01: geometric meaning before RMS comparisons

Let s be 1 in native units, or 1/PeriodWidth in width-one units. Let ell=s,
A=(3*sqrt(3)/2)*s*s, d=periodic distance between accepted float centers times s,
f=double(phi_i)-phi_j and n the unchanged approved unit normal. Each edge is
handled once, in original CellId/direction order with i<j.

| Operator | Horizontal term at both endpoints | Opposite vertical terms | Interpretation |
| --- | --- | --- | --- |
| R0 | f*n | f | Original dimensionless graph proxies. |
| R1 | (f/(3*d))*n | f/(3*d) | Negative-gradient reconstruction in the regular interior; W is a summed gradient proxy, not a true divergence. |
| R2 | (f*ell/(2*A))*n | f*ell/(A*d) | Equal-area orthogonal finite-volume negative gradient/Laplacian. |

Implementation computes each reciprocal coefficient first, multiplies by f,
then multiplies the horizontal value by n. Record exact parentheses in the
source/oracles; no reassociation with the unmodified R0 expression.
R1 channels have potential/length units. R2 U/V have potential/length and W
potential/length squared. These are arbitrary declared coordinate units, not
physical mantle velocity, pressure or geophysical length calibration.

The factor 3 follows from six regular directions with sum(n*n^T)=3I. R2 uses
regular full hex cell areas and shared face lengths, while respecting actual
float-center distances/normals. Float coordinate perturbations are not silently
treated as a new Voronoi mesh. Polar missing faces represent closed external
flux; interior derivative consistency is not claimed at polar boundaries.

#### Controlled same-function experiment

The same continuous bounded field `(sin(2*pi*x)+.5*cos(2*pi*y))/1.5` is sampled
at every size in width-one coordinates. There is no plate/noise realization
change in this control. Native physical extents differ; normalized Y extent
also changes slightly through the approved Rows+.5 height. Derivative errors
are measured on rows excluding the first/last two; all cells still participate
in edge/conservation checks.

R2-WIDTH errors against known negative gradient/Laplacian:

| Size | Horizontal vector RMS error | Vertical RMS error | Maximum error / derived Taylor bound |
| --- | ---: | ---: | ---: |
| Small | .000540125 | .00301495 | .03119 |
| Medium | .000239839 | .00545948 | .09507 |
| Large | .000134995 | .00949260 | .18349 |

Horizontal consistency improves, while second derivatives amplify stored
potential float quantization as spacing shrinks. The independent bound includes
actual stencil first/second moments, analytic third-derivative remainder,
measured input rounding, final float ULP and arithmetic roundoff. It does not
hide growth in vertical error with an arbitrary geology tolerance. Transcendental
reference values are evaluated on the recorded runtime; no cross-platform
accuracy theorem for Math.Sin/Math.Cos is claimed.

All fifteen operator/size control rows, including native-unit errors, are in
[controlled-resolution.csv](mantle-cal02/raw/controlled-resolution.csv).
Those controls isolate operator behavior; the real worlds below do not.

#### Real-world comparison

Means over four seeds, batch 1 only (repeated fields are identical):

| Operator | W RMS Small / Medium / Large | Large X / Y RMS |
| --- | --- | --- |
| R0 | .09586 / .06264 / .04629 | .04392 / .05037 |
| R1-NATIVE | .01845 / .01206 / .00891 | .00845 / .00969 |
| R2-NATIVE | .02130 / .01392 / .01029 | .00845 / .00969 |
| R1-WIDTH | 5.53464 / 5.42501 / 5.34468 | 5.07094 / 5.81661 |
| R2-WIDTH | 1917.254 / 2818.916 / 3702.904 | 5.07094 / 5.81661 |

Native center spacing stays about sqrt(3) as map dimensions increase, so
native R1/R2 largely change constants/units rather than cure resolution effects.
Width-one R1's relatively similar RMS is not evidence that its W is a correct
divergence. Width-one R2's larger real-world W shows the importance of changing
plate realizations, boundary roughness, stored-potential quantization and units.
Do not infer convergence or physical suitability from aggregate RMS similarity.
None of these operators replaces R0.

#### Limits and conservation

For represented scaled vertical edge terms q, use Aflux=2*sum(abs(q)), at most
six additions per cell, D=sum(abs(Wdouble)), F=sum(abs(Wfloat)), and observed
float rounding bound R. The same mathematical derivation gives
`Bdouble=gamma(6)*Aflux+gamma(N)*D` and
`Bfloat=gamma(6)*Aflux+R+gamma(N)*F`, with outward-rounded positive arithmetic.
Bounds therefore track coefficients/units rather than reuse an R0 epsilon.
U/V component limits are 12*max(horizontal coefficient); W uses 12*max(vertical
coefficient), with a final-float outward allowance. Areas are equal within each
case, so ideal unweighted and area-weighted vertical sums cancel; no per-degree
renormalization breaks antisymmetry.

Maximum measured absolute float residuals by operator were R0 2.511e-6,
R1-NATIVE 1.541e-7, R2-NATIVE 2.105e-7, R1-WIDTH 8.217e-5 and R2-WIDTH .04539.
Each is checked in its own units against its own budget. Maximum fractions of
budget used were .06633/.03544/.03959/.01890/.02971 respectively. No critical
balance check failed. Raw signed balances and budgets accompany every metric row.

### ANISO-01: A0/A1 comparison

A0 is unchanged: xSampler=X/P*Columns, ySampler=Y/H*Rows. A1 changes only the
Y denominator to P. Thus a frequency f means native wavelengths P/f on both
axes under A1, versus P/f and H/f under A0. Horizontal periodicity and open
polar sampling remain intact. No new projection or second production topology.

The effective aspect P/H is about 1.723..1.728 across sizes; A0's normalized
axes therefore do not imply equal physical wavelengths. A1 is an alternative
interpretation, not a correction declaring historical anisotropy wrong.

At Large, A0 X/Y RMS were .04392/.05037 and A1 .04391/.04632. A1 potential RMS
was .15832 versus .14660, with paired potential delta RMS .14545; these are
substantial pattern changes even when flow aggregate ratios look closer to one.
Interior potential RMS changed from .12852 to .13141. Fewer vertical cycles,
open boundaries and different noise phases alter realizations. The owner's
historical-pattern preference cannot be satisfied merely by choosing the most
isotropic-looking aggregate. A0 remains the exact control.

### ALIAS-01: octaves, shifts and proposed screen

The unchanged sampler uses frequencies f,2f,4f. The
[sampling table](mantle-cal02/raw/sampling.csv)
contains all three octaves for seven frequencies and both policies at all sizes
(126 rows). A frequency-24 diagnostic exercises insufficient sampling; it is
not an additional candidate or a change to the sampler.

The proposed screen uses maximum directional envelope advance
`max(|dx|*kx+|dy|*ky)` over real hex edge orientations. Advance >=.5 is
INSUFFICIENT; .25<advance<.5 is WARNING; <=.25 has a twofold Nyquist margin for
the modeled octave envelope. Axis counts alone can overlook diagonal modes.
The quarter-cycle worst-direction advance is an explicit review margin, not an approved production
frequency budget. Cubic interpolated value noise is not strictly band-limited,
so passing this screen does not prove absence of aliasing.

Worst regional octave axis samples X/Y (Small):

| Pair | A0 | A1 | Screen Small / Medium / Large |
| --- | --- | --- | --- |
| 1/3 | 16.667 / 8.375 | 16.667 / 14.434 | Margin / Margin / Margin for both policies |
| 2/6 | 8.333 / 4.1875 | 8.333 / 7.2169 | Margin / Margin / Margin for both policies |
| 4/12 | 4.167 / 2.09375 | 4.167 / 3.60844 | Warning / Warning / Margin for both policies |

Subcell offsets are zero, quarter-column .375, quarter-row sqrt(3)/4, and both.
Influence is held fixed at original cells: this probes noise/combined-potential
phase sensitivity, not an invented subcell interpolation of tectonics. Across
four seeds and the three nonzero shifts, Small A0 W-delta RMS means were
.0003335 / .0020038 / .0118871 for low/balanced/high. A1 gave .0001187 /
.0007109 / .0044550. Increased high-frequency phase sensitivity is measurable,
but phase sensitivity alone is not a unique diagnosis of aliasing. Maximum
measured seam-probe difference was 6.107e-16. All four channels/differences,
hashes and the 288 shift rows are preserved in
[shifts.csv](mantle-cal02/raw/shifts.csv).
No candidate is declared alias-free or rejected by finiteness alone.

### Vref: measured sensitivity without changing Influence

The twelve frozen C+E surveys had 45.065..49.966% zero cells. Positive-cell
Q25/Q50/Q75 are measured per world, then their twelve-world medians are cast
once to float, avoiding size-weighted domination by Large. These are proposed
coupling scales, not new amplitudes or physically fitted constants.

| Label | Exact round-trip float | Binary32 word |
| --- | ---: | --- |
| Reference | 1 | 3F800000 |
| VREF-Q25 | .046172723 | 3D3D1F9C |
| VREF-Q50 | .9367168 | 3F6FCCAC |
| VREF-Q75 | 4.445543 | 408E41E3 |

Large four-seed means at fixed BALANCED 2/2/2, A0, R0:

| Vref | z RMS | \|z\|>=.9 percent | phi/z correlation | Boundary mean \|z\| | W RMS |
| --- | ---: | ---: | ---: | ---: | ---: |
| 1 | .26365 | .2431 | .55139 | .43905 | .04629 |
| Q25 | .38418 | 7.6969 | .70681 | .50287 | .07960 |
| Q50 | .26745 | .3563 | .55758 | .44264 | .04709 |
| Q75 | .16280 | 0 | .34980 | .31083 | .02769 |

The .9 saturation label is an analysis band only, not a model clamp or approved
acceptance threshold. Signed z quantiles, deformation correlations and all-channel
ranges are retained. Q25 strengthens coupling into weak tails; Q75 attenuates
it; Q50 is close to the reference. All four variants have the identical far-
interior potential RMS .12852058, because C=E=0 beyond the complete Influence
reach and the noise/weights there are unchanged. No Vref winner is selected.

### Combined cases and interpretation

A1 plus R2-WIDTH gave W RMS 1904.686/2809.928/3696.009 across sizes. With low
frequency it gave 1901.175/2808.093/3694.295. Similar aggregate values do not
justify choosing either combination: boundary forcing/realization and the
different operator units dominate. The combinations are prespecified interaction
probes only, not a hidden parameter search or selection.

### Oracles, coverage and regression results

Tectonics passes **30/30 groups**, retaining all 27 earlier groups. New tests
cover the common continuous field/constant field, exact geometric operator
oracles, ownership, invalid policies/inputs, octaves/shifted seams and the full
fifteen-case real-world matrix. R1/R2 comparisons independently enumerate Offset
edges, reconstruct float centers/normals, evaluate coefficients and compare
every output float word; R0 retains the prior complete CAL01 oracle plus exact
archived hashes. No scalar coefficient helper or builder is recalled as the
expected geometric result.

Real tests cover 180 configurations (3 sizes x 4 seeds x 15 rows) and repeat
every full result. Exact geometric all-cell oracles cover the four R1/R2 rows
and two combined R2 rows: 72 real configurations, 3,480,000 cells plus their
three flow channels. Controlled tests add all five operators at each size.
Sampling coordinate/periodicity tests are explicitly sampled: 3 sizes x 2
policies x 4 frequencies x 4 cells; shift metrics compare all cells, while seam
roundoff probes use four cells per shifted case. Taylor controls compare
interior derivatives only; topology/conservation checks still include poles.

All 45 frozen B/M/Influence buffers and manifests pass existing full regressions.
Grid passes 1,160,000 geometry + 1,160,000 Grid API BFS comparisons; Laboratory
19/19, menu 16/16. Release Engine, Game and check project builds report zero
warnings/errors. Normal publication stays schema 1/features 7. No GUI/GPU
validation is claimed for this test-only change.

### Runtime and memory evidence

Environment in design.json: .NET 10.0.13, Windows 10.0.26200, x64, Intel64 Family
6 Model 154 Stepping 3/GenuineIntel, 16 logical processors; Stopwatch 10 MHz,
single-threaded Release, tiering disabled. No dedicated-machine guarantee.
One warmup then three measured batches per configuration yields 2,880 phase
rows (720 warmup, 2,160 measured), 540 paired metric rows, 288 shift rows and
15 controlled-resolution rows. Upstream surveys/generation, scalar analysis,
hashing and file output are outside measured phase windows.

Large medians over twelve measurements per case/phase:

| Case | Signals ms | Potential ms | Edges ms | Validation ms |
| --- | ---: | ---: | ---: | ---: |
| CONTROL | 18.136 | .789 | 16.062 | .837 |
| R2-WIDTH | 18.040 | .792 | 24.279 | 1.221 |
| A1 | 18.638 | 1.047 | 16.280 | .812 |

CONTROL edge observations ranged 15.086..52.490 ms, so medians are not a
universal budget. Exact min/median/max and signed retention ranges for every
case are in [summary.csv](mantle-cal02/raw/summary.csv);
[timings.csv](mantle-cal02/raw/timings.csv)
retains per-seed/batch variation. GC runs before/after outside the timer and
allocations use current-thread deltas. Delegate creation, analysis and row
serialization are excluded. Retained deltas are noisy GC observations, not
peak heap, process memory or leak proof.

Large per-operation allocation: CONTROL signals 1,281,232 bytes, potential
320,048, edges 3,200,536, validation zero. R2-WIDTH edges allocate 2,880,456
bytes and retain about 960,000 bytes of compact three-float rows, plus the
already owned 320,000-byte potential. R0's original tuple rows retain about
1,280,000 bytes plus potential. A1 potential allocates 640,072 bytes because
the experimental adapter uses the existing defensive FromValues factory;
it does not change the canonical implementation to eliminate that temporary
copy. Extra geometric distance work also contributes to R2's edge time.

The compact experimental rows demonstrate a possible temporary representation
independently of which operator is selected. They do not approve a production
schema/ownership change. Future packing copies, input arrays and simultaneous
historical views are not included in per-phase retention interpretations.

### E3 MINOR-01 and outstanding decisions

Only the incorrect double-zero paragraph in `e3-calibration.md` is corrected:
Medium / long.MaxValue / TECTONIC-ONLY had DoubleBalance
1.7763568394002505E-15 within 2.0063475155697538E-08. Ideal cancellation and
computed finite sums are distinguished. No CAL01 calculation or raw CSV was
changed. The inventory identifies this documentary correction explicitly.

Recommendations for review, **not automatic selections**:

- Preserve R0/A0/BALANCED as the exact historical-behavior reference. R1/R2
  native units do not solve resolution by themselves; width units require an
  explicit semantic decision, and R2 amplifies float quantization.
- A1 supplies equal-axis wavelength interpretation but changes patterns
  substantially. Closer RMS ratios are not evidence that A0 was wrong.
- Low/balanced frequencies have more sampling margin; high needs Small/Medium
  warnings under this proposed screen. No cubic-noise alias-free guarantee.
- Keep Vref=1 and measured Q50 as close comparison points; Q25/Q75 expose
  stronger/weaker coupling. The owner must choose any definitive value.
- Review compact temporary storage separately from mathematical selection.

Only four measured seeds and one platform are covered. No physical calibration,
cross-runtime bit identity, new frozen Mantle vectors or performance budget is
claimed. MINOR-01 reader compatibility remains for E4, and GATE-01 remains
partially open. Stop after CAL02 for architectural review, independent audit
and owner decisions; no E3-FINAL/E4/E5, Layer 02 or branch merge is authorized.


## CAL01 statistical source

The retired summary.md duplicated [summary.csv](https://github.com/fgabo404/Evolve/blob/209b9c199e71bcbbba176dbdd08a4a86c50d3459/tests/worldgen/tectonics/experiments/cal01/summary.csv). The original table remains available at the pinned historical commit; [environment](cal01/environment.json), exact profiles, seeds, complete cases.json and the updated image index remain local. Historical P0/CAL01 acceptance language is interpreted at its original delivery; the frozen R contract remains authoritative.
