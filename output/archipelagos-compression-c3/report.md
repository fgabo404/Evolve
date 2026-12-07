# Compression-guided Archipelagos: calibration and optimization

Isolated experiment, production v0.0.63 unchanged. The owner gave preliminary
conformity to the hierarchy at **6c492b70354d623f86d0bfdb5be0007ec48c616a**;
this delivery selects a candidate for architectural/visual review, not integration
or independent audit. That commit preserves the complete original source,
profiles, metrics and images. Git history is the authoritative previous snapshot.

## Separate optimization from calibration

The neutral profile reproduces all nine original and six additional complete
outputs: [15 equivalence records](optimization-equivalence.csv) and
[reference hashes](reference-hashes.csv). No geographic control changes are
needed for these optimizations:

- Incrementally relax exact nearest-land distances instead of allocating and
  recomputing a whole multi-source BFS before every birth.
- Reuse compression, source placements and periodic costs across budget attempts.
  Preserve the original random-word sequence and budget decisions.
- Track touched components in reusable epoch arrays. Reject a whole prospective
  island once its monotonic component-size lower bound exceeds the same cap;
  this cannot turn a previously accepted proposal into a rejection.
- Query accepted Grid neighbors directly instead of allocating neighbor arrays
  in the union path. No neighbor cache or second topology is introduced.

[VerifyOptimization.ps1](VerifyOptimization.ps1) reconstructs the original class
from the base Git commit in an ignored temporary project, compares complete
outputs and measures original, optimized-neutral and selected implementations.
It removes that temporary source/build directory. Following explicit owner
authorization, the older pre-hierarchy comparator and duplicate result trees are
retired into Git history. The full base snapshot remains reproducible from the
commit above, and current reference hashes/comparisons remain available.

## Calibration choice and exact parameters

Twenty primary contexts, six children, 0.30 primary budget share and 0.20 small
child weight remain. Coverage 35-40%, compression weight 16, original random
seed/target draws, 10% requested-land component cap, twelve maximum budget
alternatives, 32 birth hypotheses and all budget fractions remain unchanged.
No ocean exclusion ring, post-growth cut or unrelated quota-fill seeds are added.

| Selected control | Reference | Coastal |
| --- | --- | --- |
| Noise cost weight | 0.5 | 2.5 |
| Fine octave mix | 0, disabled | 0.35 |
| Fine octave frequency | disabled | 53 |

The original periodic blend uses frequencies 7/23 with weights 0.65/0.35.
Coastal blends 65% of that signal with 35% frequency-53 noise, using seed XOR
0xC815. Existing broad/coastal seed policy is unchanged. Costs remain
1 + 16*(1-sqrt(C/max(C)))^2 + noiseWeight*(1+noise). Compression remains the
source/birth guide. It is not replaced by a density mask or new growth algorithm.
Complete numerical controls and every evaluated alternative:
[profiles.json](calibration/profiles.json), [profile source](archipelagos/ArchipelagosProfile.cs)
and [named alternatives](archipelagos/CalibrationProfiles.cs).

## Fifteen-world comparison

Small/Medium/Large each use -1560842622393740912, 0, 17, -1 and 42. The first
three seeds reproduce the nine reference cases; the last two add six unseen
cases. [Sixty alternative records](alternatives.csv) preserve unfavorable results;
[thirty final paired records](calibration/metrics.csv) reproduce neutral/coastal
hashes independently. [Structure](calibration/structure.json) retains births,
component-size distributions, budgets, checkpoints and all failed budget trials.
[Unfavorable trials](unfavorable-trials.json) retains the exhausted alternatives.

| Descriptive mean, 15 worlds | Reference | Coastal | Grouped | Varied |
| --- | --- | --- | --- | --- |
| Coverage-valid worlds | 14/15 | 15/15 | 13/15 | 15/15 |
| Tiny components under 8 cells | 4.33 | 3.40 | 5.73 | 6.00 |
| One-cell strait proxy | 121.13 | 115.73 | 139.13 | 112.67 |
| Area-weighted family purity | 0.5281 | 0.5452 | 0.5675 | 0.5422 |
| Area-weighted outline/hull ratio | 1.50996 | 1.50950 | 1.50796 | 1.50562 |
| Budget alternatives consumed | 3.60 | 1.67 | 3.07 | 1.20 |

Coastal is selected for coverage, less tiny fragmentation and modest grouping
improvement. Varied is faster but makes more tiny fragments; Grouped improves
family purity but fails Large/17 (34.5075%) and Large/-1 (34.82625%). Neutral
reference fails Large/-1 at 34.66875%; Coastal reaches 36.46% without special-case
seed logic. None of these unsuccessful candidates is published by the local CORE
adapter. No extra geographic attempt is hidden behind a retry outside the bounded
algorithm.

Selected coverage is 35.055-38.000%; 21-44 components; largest share of actual
land 10.17-11.03%. Mean land compression is 2.459-2.711 times the world mean.
Fixed-budget conditional compression ablations change more land/ocean cells than
noise ablations in all fifteen cases. Ablations preserve the chosen budget
alternative and real convergent-source eligibility; they do not establish an
isolated causal percentage or physical realism. All ablation coverage, including
out-of-range results, is retained in structure.json.

The mandatory Small/owner case changes 36.33% -> 35.055% land, 26 -> 34 components,
The hierarchy reference largest share is 10.64% -> 11.03% of land.
Its outline/hull ratio rises 1.4439 -> 1.5105, but tiny components increase 9 -> 14
and the strait proxy increases 96 -> 122. This unfavorable local tradeoff remains
visible. Largest shares must not be compared with the older pre-hierarchy method.

## Measurement definitions and limitations

Component-size quartiles use floor((n-1)*q) on sorted cell counts, including small
components. Shapes reuse the existing diagnostic utility; its Main flag is not
an Archipelagos acceptance rule. Outline/hull and compactness are area-weighted;
periodic planar unwrapping and polar outline edges affect those descriptors.
Family purity sums each final component's dominant contributing family's cells,
divided by total land cells. It does not prove visually separate archipelagos.
The strait proxy counts ocean hexagons adjacent to at least two distinct land
components, with actual cylindrical neighbors; it is not a complete channel-width
or navigability metric. OpenOceanShare is the ocean fraction at graph distance
at least ceil(0.06*rows) from land; this is descriptive, not an acceptance threshold.

Mean open-ocean share slightly declines 0.46057 -> 0.45678. Mean coastal
irregularity is essentially unchanged; some worlds look smoother, some rougher.
Therefore larger ocean gaps and universally more natural coasts are **not**
demonstrated. Close straits, coarse coast segments, merged families and residual
tiny fragments remain. Fifteen cases do not establish broad statistical safety
or physical geological realism. Existing WG-02 observations remain open.

## Performance and reproduction

[Serial performance samples](performance/performance.csv) and
[environment](performance/environment.json) separate original, optimized-neutral
and selected scopes on Small/owner, Medium/0, Large/0 and Large/17. One full warm-up
per implementation/case precedes two measurement batches. Timings exclude Grid,
Tectonics, image export and metric collection, and include all budget attempts.
Allocated bytes are cumulative current-thread allocations including bookkeeping
and the Stopwatch; they are not peak/retained/native memory. Two batches do not
provide a hardware-independent threshold or confidence interval.

Measured means over the two controlled batches (milliseconds / cumulative bytes):

| Case | Original | Optimized, identical geography | Coastal |
| --- | --- | --- | --- |
| Small / owner | 525.466 / 33,499,000 | 182.181 / 12,917,812 | 373.313 / 21,492,884 |
| Medium / 0 | 9,114.136 / 502,984,672 | 2,610.358 / 141,012,768 | 1,128.017 / 64,171,292 |
| Large / 0 | 4,269.453 / 244,081,928 | 1,172.614 / 74,673,344 | 638.015 / 42,660,276 |
| Large / 17 | 24,214.349 / 1,326,204,536 | 6,167.141 / 355,449,932 | 1,720.869 / 104,715,640 |

Environment: .NET 10.0.13, Windows 10.0.26300, x64, Intel Family 6 Model 154,
16 logical processors. OS load, JIT/tiering and thermal state are not controlled.
Initial cold equivalence-run timings were discarded rather than presented as
speedups. Optimized-neutral reduces allocations without changing geography;
Coastal additionally changes geography and number of budget alternatives. Its
Small/owner case remains slower than optimized-neutral and takes two alternatives.

From the repository root, .NET 10 and Git history including the base commit:

```powershell
dotnet run --project .\output\archipelagos-compression-c3\CompressionExperiment.csproj --configuration Release -- .\output\archipelagos-review-new --images --ablations
# To reproduce all four alternatives, use another new destination and --all-profiles.
& .\output\archipelagos-compression-c3\VerifyOptimization.ps1 -Destination output/archipelagos-performance-new
Start-Process .\output\archipelagos-compression-c3\index.html
```

Optional --case Small -1560842622393740912, --pilot, --reference-only and
--selected <coastal|grouped|varied> limit diagnostics without changing production.
Destinations must not already exist. Source/project links are relative. The
benchmark recovers base code from Git only temporarily; no machine-specific path
or external package is required. The gallery has 27 CPU diagnostic images for the
nine reference worlds; six additional pairs remain in complete metrics/structures.
There is one active experiment/gallery/report. The owner explicitly authorized
retirement of evaluation/, hierarchical/, archipelagos/PreviousCompressionGrowth.cs
and trial-summary.csv: exactly 57 files and 12,020,420 bytes. All nine previous
reference hashes remain in current comparisons; the original source and evidence
remain in Git. Accepted Pangea, Continents and Laboratory WG-02-D evidence stays
intact. Coastal code, parameters and current numeric evidence are unchanged.

## Executed regression evidence and delivery status

The regression results below belong to the calibration delivery at
17d006bebb61a86ce18837fe76a12929d9406941. Cleanup-specific checks are recorded
separately below; no unchanged production suite is claimed to have been rerun.

- Solution Debug and Release: all nine projects, zero warnings/errors.
- Landmass 22/22; exact 34 Pangea FIX01 and 30 Continents hashes preserved.
- Tectonics 38/38; Laboratory 35/35; menu 16/16.
- Grid V01-V06 PASS, including both sets of 1,160,000 independent BFS comparisons.
- Mantle audit 15/15 buffers, 60 bindings and 2,900,000 complete float words PASS.
- Sixty profile/case alternatives; thirty neutral/coastal replay hashes matched.
- Isolated candidate-tree copy: mandatory Small/owner case reproduced both profiles,
  complete logical metrics and 3/3 exact PNG bytes. This was a copied candidate
  tree over the base clone, not a claim of a new published commit.
- Source header, relative-link and sensitive/machine-specific-path checks passed.
- Protected production, accepted tests, solution and VERSION remain unchanged.
- Final experimental project build passes after excluding temporary comparator
  source folders; interrupted benchmarks cannot introduce duplicate entry points.

Commands executed for regressions from the repository root:

```powershell
dotnet build Evolve.sln --configuration Release --no-restore
dotnet build Evolve.sln --configuration Debug --no-restore
dotnet run --project tests/worldgen/landmass/Evolve.WorldGeneration.Landmass.Checks.csproj --configuration Release --no-build --no-restore -- --report output/calibration-workspace-check/regressions
dotnet run --project tests/worldgen/tectonics/Evolve.WorldGeneration.Tectonics.Checks.csproj --configuration Release --no-build --no-restore
dotnet run --project tests/worldgen/grid/Evolve.WorldGeneration.Grid.Checks.csproj --configuration Release --no-build --no-restore
dotnet run --project tests/laboratory/Evolve.Laboratory.Checks.csproj --configuration Release --no-build --no-restore
dotnet run --project tests/menu/Evolve.Menu.Checks.csproj --configuration Release --no-build --no-restore
dotnet run --project tests/worldgen/tectonics/audit/Evolve.Mantle.BinaryAudit.csproj --configuration Release --no-build --no-restore -- tests/worldgen/tectonics output/calibration-workspace-check/mantle-audit
git diff --check
```

Temporary regression/audit outputs were checked then retired. Choose fresh
destinations to repeat. No native GUI validation or acceptance is inferred.
The calibration publication initially retained prior reference copies. The owner
subsequently authorized their exact removal in the cleanup delivery; no other
historical reference, current comparison or geographic algorithm is removed.

## Authorized reference cleanup

The owner explicitly authorized retiring exactly the four paths listed above,
57 files and 12,020,420 bytes, while keeping v0.0.63. No Coastal algorithm,
profile, current comparison, published image or accepted production was changed.
The original snapshot remains in Git at 6c492b70354d623f86d0bfdb5be0007ec48c616a;
reference-hashes.csv and current neutral/coastal comparisons preserve its hashes.

Executed after deletion:

```powershell
dotnet run --project output/archipelagos-compression-c3/CompressionExperiment.csproj --configuration Release -- output/cleanup-workspace-check/reproduction --images --ablations
& .\output\archipelagos-compression-c3\VerifyOptimization.ps1 -Destination output/cleanup-workspace-check/git-reproduction
git diff --check
```

Full experiment replay passed: 30/30 complete hashes and all logical CSV metrics
match retained comparisons, excluding elapsed time and allocations. Profiles and
complete structural JSON match, and all 27 regenerated PNGs are byte-identical.
Coastal publishes valid results in all fifteen cases. The known failed neutral
Large/-1 remains unchanged, documented and unpublished. Relative project links,
gallery links and the Git-based historical source are available after removal.
Temporary verification outputs are not replacements for preserved evidence.

The Git-reconstructed original/optimized/Coastal procedure also completed after
removal: 24/24 hashes and coverage values match retained performance records.
New timings and allocations were not substituted for historical measurements.
