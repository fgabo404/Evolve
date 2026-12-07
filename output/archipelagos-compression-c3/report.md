# Archipelagos: multiscale connected-growth fracturing

Experimental delivery based on v0.0.63 / f106f0a62a3208afa763730b6f2da1358dbb914d.
Coastal remains the reference/default. No intensity is selected or integrated;
architectural/owner visual selection is pending. Production, accepted generators,
CORE, Grid, Tectonics, LandmassData and VERSION are unchanged.

## Metric investigation and method

A constant-cost six-neighbor front has hexagonal graph-distance level sets.
The actual Grid ring oracle gives maximum/minimum Euclidean radius 1.15470,
matching 2/sqrt(3), on all three sizes. This explains a polygonal tendency,
not every coastline feature. Raising high-frequency noise alone does not change
that underlying graph metric. [Metric evidence](calibration/metric-checks.json)
also checks positive reciprocal edge costs, east/west seam reciprocity, periodic
sampling and the real prospective-topology validator.

[GrowthDeformation.cs](archipelagos/GrowthDeformation.cs) adapts costs for the
existing hierarchical Dijkstra front. It does not warp rendered hexagons or move
published cells. Primary nuclei, child hierarchy, compression coefficient 16,
Coastal noise, seed/target draws, component cap and twelve-attempt ceiling remain.

| Profile | Strength s | Coverage-valid worlds |
| --- | --- | --- |
| Coastal | 0, original code path | 15/15 |
| Moderate | 0.65 | 15/15 |
| High | 1.10 | 13/15 |
| Very high | 1.60 | 14/15 |

Warp displacement uses amplitude rows*0.045*s and periodic fields at base
frequencies 3/9, weights 0.65/0.35. Intermediate structural costs use warped
samples at 5/13, weights 0.65/0.35, with exp(2*s*field) clamped to [0.5,2.5].
Directional tensors follow the tangent of the real compression gradient, rotated
by 0.5*s times a frequency-7 field; flat gradients use a coherent frequency-4
orientation. Tensor eigenvalues are exp(-0.9*s) and exp(0.9*s). The edge uses the
endpoint-average tensor on the warped physical displacement, divided by sqrt(3)
and clamped to [0.35,3.5], multiplied by the geometric mean structural cost.
Exact salts, formulas and controls are in source and [profiles](calibration/profiles.json).
Every edge stays finite and positive; no cell is made ineligible by deformation.

Coefficients are computed once per generation and reused across budgets; Large
uses 3,840,000 transient coefficient bytes. Incremental clearance, search epochs,
early component-cap rejection and CORE ownership remain. There is no new topology,
PRNG, per-frame work, persistent geographic cache or quota-completion seed system.

## Perforations and connectedness

An initial unguarded pilot produced small enclosed ocean cells (including 2-16
enclosures in displayed test cases) and was rejected. Its redundant images/builds
are not retained. The final [prospective validator](archipelagos/ProspectiveOceanTopology.cs)
checks a whole uncommitted proposal using local boundary arcs and temporary land
connectivity. Distinct components may join naturally; a proposal leaving a new
closed ocean cycle is rejected as a whole. A transient enclosure filled by cells
already in that same proposal is allowed. No published land is cut, no ocean ring
is reserved, and no extra cells fill holes after growth. Missing polar neighbors
remain missing; polar-connected water pockets are distinguished from enclosed
perforations. Independent complete ocean-component measurements find zero enclosed
perforations in all 45 deformed candidates, including the rejected coverage cases.
Interior/seam ring, complete ring-plus-center and natural-merger oracles passed.
Coastal remains unchanged and retains its existing enclosed-water components.

## All fifteen worlds and unfavorable outcomes

Small/Medium/Large each use seeds -1560842622393740912, 0, 17, -1 and 42.
All fifteen Coastal hashes match [the frozen reference](coastal-hashes.csv),
and all 60 timed replays match their corresponding complete candidates.
[Complete metrics](calibration/metrics.csv), [summary](alternatives.csv),
[structures and budget trials](calibration/structure.json), and
[failed candidates](unfavorable-trials.json) preserve all outcomes.

Means over all fifteen cases per profile, INCLUDING rejected diagnostics:

| Metric | Coastal | Moderate | High | Very high |
| --- | --- | --- | --- | --- |
| Outline/hull ratio | 1.5095 | 1.5571 | 1.5859 | 1.6259 |
| Compactness | 0.2551 | 0.2246 | 0.2086 | 0.1897 |
| Hull deficit | 0.3041 | 0.3268 | 0.3461 | 0.3690 |
| Thin-arm cell share | 0.00238 | 0.00497 | 0.00678 | 0.00879 |
| Tiny components under 8 cells | 3.40 | 3.20 | 3.27 | 4.60 |
| One-cell strait proxy | 115.73 | 123.13 | 148.80 | 147.47 |
| Budget attempts | 1.67 | 2.13 | 3.53 | 2.47 |
| Generator milliseconds | 600.71 | 794.74 | 1237.79 | 1001.23 |
| Cumulative managed MB (decimal) | 43.63 | 54.89 | 85.41 | 68.50 |

Rejected: High Medium/42 = 34.988889%, High Large/-1 = 34.605%, and Very-high
Large/-1 = 34.25625%. They exhaust twelve attempts and remain Failed/unpublished;
red gallery panels show raw diagnostics, not accepted worlds. No retries, new
seeds, budget relaxation or hidden repairs were added to conceal failures.
Moderate is the only new intensity meeting coverage in every reference world.
High/Very-high require further quality work before being viable for every case.
Valid candidates retain 35-40% coverage and every candidate respects the original
component-size cap. No extra algorithm is selected automatically.

Conditional compression ablations change more cells than deformation ablations
in all fifteen worlds for each profile. Compression enrichment stays approximately
2.44-2.77 across the new intensities. Ablations fix the selected budget alternative
without re-search: compression removal suppresses local compression scoring/costs
and gradient orientation but retains real convergent-source eligibility; deformation
removal keeps Coastal noise and disables warp/tensor/structural costs. Their full
coverage values, even invalid ones, remain in structure.json. This is model
sensitivity, not an isolated physical causal percentage.

## Interpretation and limitations

Size quartiles use floor((n-1)*q). Outline/hull, compactness and hull deficit are
area-weighted component descriptors with periodic-unwrapping/polar-edge limits.
Elongation now includes each regular hexagon's own area moment 5/24, avoiding
spurious near-infinite ratios from thin components treated as point masses;
this metric correction does not change masks or accepted C2 measurement code.
ThinArmShare counts degree-at-most-two land cells only in components of at least
64 cells, divided by total land. ErodedCores is diagnostic erosion at
round(0.015*rows), never an operation on generated geography. Fewer eroded cores
may mean thin bodies disappear, not fewer branches. Ocean perforations exclude
the largest ocean and polar-contact components. NarrowOceanCells counts water
cells adjacent to two distinct land components; it is not a complete channel-width
or distinct-strait count. More components, narrow cells or boundary length do not
establish naturalness. Some coasts remain coarse and some gaps remain narrow.

The series shows lower compactness and more concavity/thin arms on average,
with increased strait proxies and some tiny-fragment growth. It does not prove
universally natural branching, deep-bay realism, all-width strait diversity or
physical geological realism. Coverage differs and three masks are invalid;
aggregate metrics cannot be used as a simple naturalness ranking. Visual selection
belongs to the owner; no independent audit or integration is requested.

Timing is one warmed generator-only sample per case/profile, excluding Grid,
Tectonics, metric extraction and images, including all budget attempts, hashing
and topology checks. Allocations are cumulative current-thread bytes, not retained,
peak, GPU or native memory. Environment is in calibration/environment.json.
Fixed order, OS load/JIT and only fifteen cases limit generalization. Historical
optimization evidence remains in performance/ and Git; new costs are not compared
against historical wall times on a different run.

## Reproduction and evidence retention

From repository root with .NET 10, choose a NEW destination:

```powershell
dotnet run --project .\output\archipelagos-compression-c3\CompressionExperiment.csproj --configuration Release -- .\output\fracturing-review-new --images --ablations --metric-checks
Start-Process .\output\archipelagos-compression-c3\index.html
```

Optional --case Small -1560842622393740912 or --selected moderate/high/very-high
limits comparisons; --reference-only retains the earlier neutral optimization
check. VerifyOptimization.ps1 still recovers the original hierarchy from Git
6c492b70354d623f86d0bfdb5be0007ec48c616a temporarily. Coastal's exact baseline
snapshot/report is available at f106f0a62a3208afa763730b6f2da1358dbb914d. No copy
of the old generator is kept. Paths are relative and resources local.

One active report/gallery, 75 necessary plots (15 inputs plus 60 alternatives),
complete metrics/profiles/trials and compact metric checks are retained. Nine
obsolete pre-Coastal neutral images were retired; all eighteen previously retained
Coastal/input PNGs remain byte-identical. Pangea, Continents and Laboratory WG-02-D
references, pending observations and all accepted production are preserved.
Temporary pilots, builds and console logs are not published. This is experimental
calibration only; VERSION stays v0.0.63 and WG-02-C4 is not started.

## Executed verification

- All 60 candidates replayed deterministically; all fifteen Coastal hashes and
  the eighteen previously retained Coastal/compression PNGs match exactly.
- All three Grid metric ring oracles, all deformation edge positivity/reciprocity
  checks, periodic sampling and interior/seam topology fixtures passed.
- Original/optimized/Coastal Git comparator: 24/24 unchanged hashes.
- Landmass 22/22, Tectonics 38/38, Laboratory 35/35, menu 16/16, Grid V01-V06
  (1,160,000 geometry BFS + 1,160,000 API comparisons) and Mantle binary audit
  (15 buffers / 2,900,000 complete words) passed. Fresh reports match the exact
  34 accepted Pangea and 30 Continents hashes. No references were regenerated.
- Evolve.sln Debug and Release: nine projects, zero warnings/errors.
- Scoped source/evidence review, relative project/gallery/document paths and
  sensitive/local-machine-path scan passed. No native GUI approval is inferred.

Regression commands: dotnet build Evolve.sln --configuration Debug / Release
with --no-restore; dotnet run --project for the existing Landmass, Tectonics,
Grid, Laboratory and menu checks in Release with --no-build --no-restore.
Landmass used --report output/fracturing-workspace-check/regressions; the Mantle
binary auditor used tests/worldgen/tectonics and the new ignored destination
output/fracturing-workspace-check/mantle-audit. Temporary regression, pilot and
benchmark files are retired after checking; retained evidence remains unchanged.
