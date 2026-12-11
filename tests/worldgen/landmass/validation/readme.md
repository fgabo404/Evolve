# WG-02-D final Landmass verification

Delivery v0.0.67 on world-landmass, baseline
cb0584f7d6624f629dc08cf0dd23dfa581a421ad. The owner formally accepts C4 and
its favorable independent audit without new observations/blockers, closing all
of C. This delivery is developer verification for the single Landmass roadmap,
not the independent Auditor's verdict or formal acceptance of D/WG-02.

Production remains the accepted implementation from v0.0.65. No generator,
profile, recovery algorithm, CORE, Grid, Tectonics, LandmassData, WorldType,
GenerationStage, Laboratory or project reference changes. No observation is
automatically resolved by modifying a production algorithm. Discarded structural
calibration variants are not used. No output/evidence/test cleanup is executed.

## Reproducible population and execution

The list is fixed before geography is generated:
SHA-256(UTF8("Evolve/WG-02-D/fixed-seed/" + three-digit index)), indices 000-099;
interpret the first eight digest bytes as little-endian signed Int64. The runner
rejects duplicate seeds or a collision with any approved reference; it does not
replace an unfavorable seed. [seeds.csv](final/seeds.csv) records all 100 values.
The same list is used for each of Pangea, Continents and Archipelagos, and each
of Small, Medium and Large: exactly 900 additional worlds.

Before the expansion, the runner re-executes 34 Pangea, 30 Continents and 30
Archipelagos references, comparing complete immutable-buffer SHA-256 values
against the existing approved CSVs. No reference is regenerated. Production
HexGridLayer, TectonicPlatesLayer and LandmassLayer execute through the existing
orchestrator with the actual request type/size/seed. Later-stage executors are
deliberately unavailable test fixtures; they cannot create geography or a game.

One Small/42 warm-up per generator precedes the serial matrix. Each timed sample
is one actual RunNext, including LandmassLayer prerequisite reading and CORE
publication/failure. Grid/Tectonics setup, instrumentation, topology/oracles,
hashing, files and replay are outside that timer. Current-thread allocated bytes
are cumulative managed allocations, not peak, retained or physical/GPU memory.
No other regression suite is run concurrently with the timed matrix. OS/GC/JIT
noise and diagnostic work between samples still limit comparisons. These are
single-host descriptive samples, not performance thresholds or isolated
hardware-independent algorithm timings. Type-7 interpolation computes medians/P95.
Failures remain in timing distributions with their actual cost and diagnostic.

## Independent checks and private diagnostics

Public Grid neighbor traversal independently labels all land/ocean components,
checks exact canonical IDs/counts, land/ocean complement and every coast query.
Seam and polar semantics come only from actual Grid adjacency. Geographic checks
read production profiles: Pangea 40-45% coverage, 90-97% principal share; Continents
40-45%, 2-4 main components using the default 10% cutoff, at most six secondary
islands and at most 5% secondary land; Archipelagos 35-40%, component cap based
on the actual sampled target, compression weight 16 and deformation 1.80.
No new coastline, shape, island-count or physical-realism quota is imposed.

The supplied stage random stream is reused exactly. A test-only observer copies
only exception-free production method IL into transient DynamicMethods and
inserts callbacks that record diagnostic state without mutating generator inputs.
It widens branches and preserves
every arithmetic instruction, local, original branch target and production
method call. It never patches, writes or substitutes the original assembly used
by CORE. Private growth methods still execute the original implementation.
Unsupported source IL fails explicitly. The traced complete result/failure must
agree with the actual CORE result for every case; diagnostic results never enter
the context. This avoids changing public APIs, granting new friend access or
maintaining an independent copy of a geographic algorithm.

[instrumentation-selftest.json](final/instrumentation-selftest.json) forces six
fallback calls using a test-only one-sample Pangea profile. The original and
observed SelectNuclei results must agree. This is not a production geography,
calibration or sampled matrix world. It checks that an unused branch can still
be observed. Normal matrix calls use the unmodified default profiles.

The observer records Pangea outer attempts and each actual island-recovery call,
Continents attempts and private assembly presence/group count, and Archipelagos
budget alternatives, best private coverage and residual recovery. Intermediate
rejection text is intentionally coarse where production exposes no detailed
reason; the actual final CORE failure text is retained. It is not replaced with
an invented diagnosis. Generic Recovery in worlds.csv means any outer retry,
Pangea island recovery or Archipelagos residual path; details.jsonl distinguishes
these mechanisms. An Archipelagos budget retry alone is not evidence that FIX01
ran; use Probe.Residual and ResidualCells for that distinction.

A separate --final-rejections pass enriches only recorded Continents retry/failure
cases after the timed matrix. It reads the actual private assemblies, independently
counts areas/main/secondary quotas and maps original nuclei to final components.
It preserves each matrix hash/failure exactly. These facts classify individual
rejections and natural mergers without modifying the production generator or
including diagnostic traversal in generation timing.

Each successful full buffer is replayed through the observed production methods
and independently checked. Extracted mutable copies cannot alter publications.
Rebuild invalidates Landmass while preserving both prerequisite object references,
source hashes and historical Landmass data. The first new seed for each of nine
type/size combinations also undergoes actual CORE rebuild/re-execution. Every
generation failure is retried through CORE and must remain atomic/deterministic.
Existing regressions additionally cover invalid inputs, exceptions, RealEarth,
unknown settings, manual Laboratory progression and three common Landmass views.

The global ocean oracle separately floods actual ocean cells. It permits the
largest component and additional components touching a polar row; any other
component is an enclosed ocean under the approved convention. This is distinct
from LandmassData's canonical-component validation, which permits legal labels
for enclosed components and imposes no Archipelagos-specific ocean rule.
GlobalOceanMs/GlobalOceanBytes measure only this flood fill over an already
prepared land mask, including its timer allocation. They exclude mask preparation,
codec reading and any unimplemented production guard integration; they are not
claimed as the complete cost of a drop-in guard.

For each published Archipelagos buffer, the actual incremental checker is also
called once on the complete final land set from an empty base, in CellId order.
This compares its net topology judgment with the final global oracle; it does
not intercept or claim to replay every individual production growth proposal.
[topology-fixtures.json](final/topology-fixtures.json) covers interior/seam/polar
rings, same-proposal fill and full cylindrical rows. The separate observation
mode adds deterministic local/seam/polar random-walk proposals, retaining bases
that already violate the ocean convention as explicitly non-comparable inputs.
Its exact initial/proposal CellIds make counterexamples reproducible.

## Evidence and actual outcomes

The serial matrix completed with exit 0: **900/900 additional worlds valid and
94/94 approved full-buffer hashes unchanged**. All nine combinations contain
exactly 100 new worlds. There were zero generation failures, zero invalid
published worlds and no replaced/omitted case. Successful observed-production
replays agree word-for-word with CORE for all 994 cases. Controlled default-suite
fixtures, rather than a naturally failing seed in this sample, test exhaustion,
exceptions, partial-publication rejection and failure/retry atomicity.

Mean/median/P95/maximum are milliseconds. MB is decimal cumulative allocated
managed bytes / 1,000,000, not peak or retained memory:

| Type | Size | Valid | Mean | Median | P95 | Maximum | Mean / max MB | Mean / max attempts |
| --- | --- | --- | --- | --- | --- | --- | --- | --- |
| Pangea | Small | 100/100 | 102.88 | 99.14 | 126.85 | 223.09 | 13.87 / 16.31 | 1.00 / 1 |
| Pangea | Medium | 100/100 | 263.88 | 254.26 | 337.76 | 484.26 | 31.34 / 50.55 | 1.01 / 2 |
| Pangea | Large | 100/100 | 405.05 | 379.69 | 566.73 | 698.27 | 55.10 / 69.69 | 1.00 / 1 |
| Continents | Small | 100/100 | 171.33 | 144.08 | 289.80 | 581.04 | 15.43 / 48.63 | 1.50 / 6 |
| Continents | Medium | 100/100 | 391.11 | 331.93 | 736.49 | 1049.79 | 32.85 / 65.93 | 1.43 / 4 |
| Continents | Large | 100/100 | 861.97 | 789.34 | 1560.98 | 1944.06 | 57.75 / 122.60 | 1.42 / 4 |
| Archipelagos | Small | 100/100 | 1228.09 | 730.05 | 2734.75 | 2997.97 | 57.64 / 124.27 | 5.47 / 12 |
| Archipelagos | Medium | 100/100 | 2413.36 | 1291.95 | 5780.39 | 6622.45 | 116.64 / 279.02 | 5.09 / 12 |
| Archipelagos | Large | 100/100 | 3983.87 | 1833.15 | 9938.87 | 12291.02 | 187.65 / 492.77 | 4.62 / 12 |

Pangea Small has no outer/island retry; Medium has one outer-retry world and
two island-recovery worlds (three extra island calls); Large has one island-
recovery world (one extra call). Continents uses more than one attempt in
36/100 Small, 30/100 Medium and 28/100 Large worlds. Its attempt maxima are
6/4/4, within the unchanged sixteen-attempt policy.

Archipelagos retries budgets in 67/100 Small, 66/100 Medium and 52/100 Large
worlds. FIX01 residual growth is attempted successfully in 30/100, 27/100 and
24/100 respectively, adding 5,924 / 7,754 / 11,308 cells in aggregate. It remains
bounded by the original missing minimum budget and component/ocean checks;
there is no new retry count or seed exception. The original two failed reference
cases remain valid. The cap uses the actual sampled target, not 10% of the final
land count, which may be smaller than that target after recovery.

Worst new case: Archipelagos Large/-2641665774045327149, 12,291.0192ms and
492,765,368 allocated bytes, twelve alternatives and 1,477 residual cells.
Large/-56566426619954035 takes 12,081.8321ms and 477,750,240 bytes, with 1,245
residual cells. These are valid but practically expensive cases. No arbitrary
new residual-size threshold is imposed. Laboratory currently calls RunNext
synchronously, so these observed generation costs are a responsiveness concern,
not evidence of a new native rendering failure. No asynchronous redesign or
speculative optimization is introduced.

The environment is .NET 10.0.13, Microsoft Windows 10.0.26300, X64, Intel family
6/model 154 and 16 logical processors. The frozen shared list represents 100
seed values evaluated nine ways, not 900 independent random draws or a success
probability guarantee over all Int64 seeds.

- [worlds.csv](final/worlds.csv): all 994 reference/expansion rows, including
  actual status, validity, failure text, time, allocations, attempts, recovery,
  fallback/constraint observations, global-ocean cost and full-buffer hashes.
- [details.jsonl](final/details.jsonl): per-case production/probe agreement,
  private attempt evidence, exact nuclei and final component area distributions.
- [summary.json](final/summary.json): all nine additional-world timing/cost groups,
  including unsuccessful cases, conditional ocean costs and worst seeds.
- [environment.json](final/environment.json): runtime, OS, architecture, CPU,
  warm-up and measurement scope.
- [assessment.json](assessment.json): observation counts, conditional retry costs,
  recovery frequencies, worst cases and bounded topology comparisons.
- [detailed Continents rejections](rejections/continents-rejections.jsonl): 101
  retry worlds (94 new, seven reference), all exact original results preserved.
- [supplemental topology fixtures](observations/topology-supplement.json) and
  [constructor observations](observations/continents-profile.json): reproducible
  non-production inputs, not substituted geographic worlds.
- The original 94 fixtures and all retained output/ evidence remain unchanged.

Final existing regressions also return exit 0: Landmass 25/25, Tectonics 38/38,
Laboratory 35/35, menu 16/16, Grid V01-V06 (1,160,000 independent geometry BFS
and 1,160,000 Grid API comparisons), and the Mantle binary auditor (15 original
buffers, 60 bindings, 2,900,000 complete words and 29 source fingerprints).
All nine projects build in Debug and Release with zero errors/warnings; generated
Game informational metadata reads v0.0.67 in both configurations. The
[executed regression commands/results](regressions.csv) identify their exact
Release/no-build/no-restore scope. Those later diagnostic/regression runs may
overlap each other; none overlaps the serial timed 994-case matrix.

## Observation decisions and limits

Findings below are recommendations to the Architect/owner, not automatic closure
of observations. No corrective production patch is authorized or applied by this
verification. Proposed guards/policy changes require separate review before any
behavior change, even when all currently sampled hashes would remain unchanged.

| Observation | Evidence and technical judgment | Recommended disposition for owner review |
| --- | --- | --- |
| MINOR-03: Pangea fallback | 334 production worlds, 335 SelectNuclei calls and 1,545 nucleus positions; zero fallback selections and zero separation/extent violations. The forced low-sample private fixture demonstrates that fallback can bypass spacing, but its duplicate nuclei are rejected by the existing distinctness gate; it is not an invalid published world. | Justified deferral for the current default profile, with the latent branch documented. Recommend revalidating a fallback before admitting wider/low-sample experimental profiles. A fallback-only guard would not execute in the measured 34+300 worlds; unmeasured seeds may change. No guard is applied automatically. |
| MINOR-04: Continents threshold | Default is exactly .10; every normal LandmassLayer construction uses the default generator. Existing validation also accepts test-only .08/.12 constructors; no such geography is published or counted in the matrix. All 30+300 normal results use the approved 10% classification. | Recommend documented retention as an experimental API possibility outside normal settings, subject to explicit owner acceptance. Fixing constructor acceptance would change public behavior and requires a separate decision; this task does not freeze/change the parameter. |
| MINOR-05: global ocean policy | 330/330 published Archipelagos results satisfy the independent global flood fill; zero complete-set checker disagreements. Six ring/fill fixtures agree, while five winding-row fixtures are conservative incremental rejections allowed by the global largest/polar convention. All 120 global-valid-base supplemental proposals agree; eight already-invalid bases remain recorded separately. No false acceptance is observed. | Recommend documented empirical acceptance of current outputs, retaining the defense-in-depth guard proposal for Architect/owner decision. The predicates are not universally equivalent, and canonical component validation alone does not enforce ocean policy. Reuse the existing residual precheck policy for a future global prepublication guard if authorized; do not silently replace the incremental checker or recalibrate geography. |
| INFO-01: minimum zoom | Historical native timings and current uncapped visible-instance policy show a genuine profiling concern. This delivery adds no native GPU/DPI/input proof. | Justified deferral to separately authorized native profiling with a defined target/frame budget; retain the observation open until owner disposition. |
| INFO-02: broader seeds | All 900 requested additional worlds and the exact predetermined list are retained, with no failures hidden. The seed list is shared, so combinations are correlated. | Recommend documented acceptance of the requested sampling work, retaining explicit population/physical-realism limits; broader sampling is a future decision, not automatic closure. |
| INFO-03: permitted natural joins | The historical accepted Pangea FIX01 evidence records 34 contact/union operations in fourteen worlds. The unchanged 34 hashes preserve that geography. Among the selected 101 Continents retry worlds, 59 final results contain nuclei from different original groups in a shared component. This is not a population merger rate or chronological union count. Approved final quotas/caps hold throughout the current matrix. | Recommend documented acceptance of permitted natural joins; do not add exclusion barriers or change approved algorithms. |
| C2 INFO-04: recovery cost | 94/300 new Continents worlds retry. Mean first-attempt versus retried costs are Small 130.89/243.21ms, Medium 308.62/583.58ms, Large 702.95/1270.87ms. These are different-seed conditional samples, not paired causal overheads. Detailed traces record 147 rejected assemblies, all failing the main-component-count quota, followed by valid output. | Recommend documented acceptance of measured bounded recovery; keep a future performance decision separate from geographic calibration. No unrequested optimization or retry increase. |
| Performance/memory limits | Large Archipelagos reaches 12.291s and 492.765MB cumulative allocations; residual growth is common in the new sample. Timing is measured generation scope, not full session latency. No peak/retained/GPU-memory benchmark or universal seed/runtime guarantee is supplied. | Document the practical cost and defer changes until a budget/requirement is approved. No observation is closed solely for being informational. |

The independent global-ocean oracle over prepared masks averages 8.3383ms,
median 7.4290ms, P95 15.7423ms and maximum 26.6963ms across 330 results; mean
allocations are 4.2845MB (maximum 7.1569MB). These include a general-purpose
independent traversal, not an optimized or installed production guard. The current
residual precheck already expresses the largest-ocean/polar policy using validated
component IDs; extending that policy to every final candidate could avoid another
independent traversal, but is a proposal only. Neither full guard integration
cost nor a zero-impact guarantee outside the measured references is claimed.

The five conservative winding fixtures are not valid Archipelagos worlds under
all geographic quotas and do not demonstrate a published defect. Supplemental
global-valid bases are not all proven reachable by the production growth path.
This evidence limits any universal equivalence claim without inventing an unsafe
output. The exact supplied MINOR-05 statement remains in the single roadmap.

No new native Laboratory/GPU/DPI test is claimed. The unchanged minimum-zoom
camera may show many repeated instances; native historical evidence remains at
output/lab-wrap-01-capture/final-evidence. Its v0.0.61 one-warm/one-sample
Draw+glFinish costs (Small 55.700ms/326 instances, Medium 71.262ms/218, Large
112.882ms/164) are historical, not current v0.0.67 measurements or a new performance
acceptance. Normal/max zoom used two copies. Renderer instance count/actual GPU
cost remains a separate native profiling concern; no rendering redesign is made.

The population is a fixed sample of 100 new seeds per combination, not proof for
all Int64 seeds or geological realism. Dynamic-method diagnostics require a JIT
runtime supporting Reflection.Emit; no NativeAOT/cross-runtime compatibility is
claimed. A global prepublication guard is only evaluated, never added to production.

## Reproduce and prepare cleanup

From repository root with .NET 10, choose NEW destinations:

```powershell
dotnet build .\Evolve.sln --configuration Release
dotnet run --project .\tests\worldgen\landmass\Evolve.WorldGeneration.Landmass.Checks.csproj --configuration Release --no-build -- --final-validation .\output\wg02d-review\final
dotnet run --project .\tests\worldgen\landmass\Evolve.WorldGeneration.Landmass.Checks.csproj --configuration Release --no-build -- --final-observations .\output\wg02d-review\observations
dotnet run --project .\tests\worldgen\landmass\Evolve.WorldGeneration.Landmass.Checks.csproj --configuration Release --no-build -- --final-rejections .\output\wg02d-review\final .\output\wg02d-review\rejections
powershell -NoProfile -ExecutionPolicy Bypass -File .\tests\worldgen\landmass\validation\SummarizeFinalValidation.ps1 -Evidence .\output\wg02d-review
powershell -NoProfile -ExecutionPolicy Bypass -File .\tests\worldgen\landmass\validation\PrepareCleanupInventory.ps1 -Destination .\output\wg02d-review
```

Matrix exit 0 means all recorded cases passed; exit 3 means a complete matrix
contains unsuccessful/invalid worlds; exit 1 means an exception prevented
completion. No case is hidden or replaced to obtain an exit code. The observation
command records facts/counterexamples and does not treat every checker disagreement
as an invalid published world. Default execution without either option still
runs all 25 existing Landmass regression groups.

The cleanup script only inventories existing files and dependency references:
[cleanup-files.csv](cleanup-files.csv), [cleanup-folders.csv](cleanup-folders.csv),
[cleanup-dependencies.csv](cleanup-dependencies.csv) and
[cleanup-scope.json](cleanup-scope.json). It records all of output/, the WG-02-only headless project/
fixtures/diagnostics and regenerable build/cache files. Its four generated
inventory products are explicitly listed separately to avoid self-reference.
Rerun immediately before any approved deletion; this is a snapshot, not a future
guarantee. Baseline Git membership refers to cb0584f, not post-delivery staging.
The new validation-scoped .gitattributes LF rule keeps published audit text stable
across clean checkouts; review/remove that rule along with this temporary phase
evidence only during the later approved cleanup. Existing output rules are retained.

Preserve production, all other phases' permanent tests, the 75 frozen tectonic
buffers/manifests and the existing LaboratoryLandmassChecks (current shared
presentation/lifecycle coverage). No surviving project references the Landmass
check project; after authorized removal its solution entry/configurations and
active documentation commands must be updated. Production LandmassData and
generation contracts are retained. Review the curated output/ allow rules in
.gitignore and output-specific .gitattributes rules only during the authorized
cleanup, not now. Identify any new indispensable dependencies before deletion.

The owner requires complete removal of output/, experimental projects, WG-02-
specific tests/tools/captures/metrics/buffers/results and regenerable artifacts
only AFTER favorable independent audit and formal owner acceptance of WG-02-D.
That cleanup is not executed, no WG-03 is started, and no branch is merged here.

## Technical recommendation

The requested empirical gates pass, and no blocking invalid output was found.
Submit this evidence for independent technical audit. Formal closure is reasonable
only after the Architect/owner accepts or explicitly defers the documented
MINOR-03/04/05 and informative limitations, including synchronous worst-case
latency and the absence of a universal ocean-equivalence proof. No result here
authorizes an automatic algorithm change, observation closure or final deletion.
The independent Auditor verifies and the owner decides acceptance of D/WG-02.
