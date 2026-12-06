# Hierarchical compression-guided Archipelagos

Experimental only, based on production v0.0.63. Accepted generators, profiles,
publication contracts and Laboratory capabilities remain unchanged. Architectural
and visual acceptance are pending; this is not an independent audit submission.

## Mechanism and exact controls

The preceding compression-growth method budgets connected fronts separately but
allows their unions to grow without a component-size limit. The same nine worlds
end with 2-6 components, the largest owning 34.80-81.85% of land. Its executable
baseline is [PreviousCompressionGrowth.cs](archipelagos/PreviousCompressionGrowth.cs),
using [the previous profile](evaluation/profile.json). This preserves the preceding
compression method, not the discarded continuous-density generator.

The new method selects actual convergent compression parents along connected
source regions. All primaries grow before medium/small offspring. Each family has
an unequal budget and six associated children; unused budget passes to later
children in that family. Birth alternatives follow bounded positive-compression
paths from the parent's source corridor. Growth can traverse any ocean neighbor:
no ocean ring, adjacency exclusion or post-growth cut is imposed. Before committing
a whole connected proposal, disjoint-set accounting includes all adjacent
components. An oversized union rejects that entire tentative proposal and tries
another birth/budget. Accepted connections are never removed. No unrelated seeds
are added to complete coverage.

Exact controls: [profile](hierarchical/profile.json) and
[source](archipelagos/ArchipelagosProfile.cs). Twenty parent contexts, six children
per parent, primary share 0.30, small-child weight multiplier 0.20, component cap
floor(0.10 * requested land), 32 birth alternatives; budget fractions 1, 1/2, 1/4,
1/8, 1/16, 1/32, 1/64. Source extent 0.30 * rows; positive-compression birth drift
0.25 * rows; convergence minimum 0.15; soft parent/child spread scales 0.35/0.14 *
rows; compression exponent 2. Growth cost remains
1 + 16*(1-sqrt(compression/maximum))^2 + 0.5*(1+noise), with periodic frequencies
7/23 and weights 0.65/0.35. Budget weight is 0.2 + 3*unit^2.5.
NucleiPerGroup is retained solely for baseline compatibility.

At most twelve budget alternatives share the original coverage target, tectonic
fields, parent locations and noise. Each trial records coverage/hash; the first
valid whole candidate is submitted to the isolated CORE adapter. Exhaustion remains
failure, not artificial fill. Original first two random draws still define the
same noise field and coverage target.

## Paired results

O = seed -1560842622393740912. Largest share is of actual land, not world area.
Full hashes, contact/rejection counts and paired costs:
[comparison.csv](hierarchical/comparison.csv).

| Size / seed | Land % old / new | Components old / new | Largest land share % old / new |
| --- | --- | --- | --- |
| Small / O | 38.690 / 36.330 | 4 / 26 | 56.66 / 10.64 |
| Small / 0 | 39.070 / 35.680 | 5 / 29 | 63.77 / 10.94 |
| Small / 17 | 36.560 / 35.970 | 3 / 23 | 77.00 / 10.16 |
| Medium / O | 38.689 / 35.587 | 3 / 47 | 81.85 / 10.87 |
| Medium / 0 | 39.069 / 35.071 | 4 / 38 | 73.27 / 11.14 |
| Medium / 17 | 35.824 / 35.516 | 2 / 24 | 57.19 / 10.29 |
| Large / O | 38.688 / 36.119 | 6 / 30 | 34.80 / 10.71 |
| Large / 0 | 39.069 / 35.810 | 3 / 36 | 79.44 / 10.90 |
| Large / 17 | 36.560 / 35.00125 | 5 / 40 | 57.24 / 10.43 |

All nine old hashes match their references exactly. All nine new candidates meet
35-40% coverage and the prospective component cap. There are 60-91 accepted
proposals contacting existing land per world; these are not distinct final unions.
[structure.json](hierarchical/structure.json) contains tiers, births, connected
compression paths, group contributions, component sizes, mixed-parent components,
trial outcomes and growth checkpoints. Twenty parent contexts do not prove twenty
visually separate archipelagos. Some worlds retain 2-9 components under eight
cells; Large cases have none. Fragmentation/group recognition requires review.

Land mean compression is 2.56-2.78 times the world mean. Removing local compression
ranking/cost changes 5,444-24,508 cells; removing secondary noise changes
1,965-7,807. Ablations retain the selected budget alternative without another
search. Real convergent-source eligibility remains, so this conditional comparison
does not isolate a causal tectonic percentage. Ablation coverage is recorded even
when outside target.

Unsuccessful variants remain in [trial-summary.csv](trial-summary.csv): strict
caps, narrow birth banks and sequential family growth repeatedly left coverage
below 35%, including outcomes around 19-34%. No quota-fill islands hid those
shortfalls. Redundant pilot images/builds were retired; the historical summary
does not promise executable reproduction of discarded source versions.

Grouping comparison: the previous eight parent contexts leave 1-3 multi-parent
components per world, each mixing up to 3-6 parents. The new twenty contexts leave
10-13 multi-parent components, mixing up to 5-8 parents. Independent bounded
positive-compression paths from parent to accepted birth reach 47-109 steps across
the nine cases. These measurements establish association and permitted natural
unions, not distinct visual groups: substantial family mixing remains. Every
component's cell count is retained for the full size distribution; Shape.Main is
the reused Continents diagnostic threshold, not an Archipelagos acceptance rule.

## Cost and limitations

Paired generator-only samples are warmed and serial on identical input fields.
They include bookkeeping and all budget alternatives, excluding Tectonics/image
export. Previous: 22.790-81.803 ms, 8,577,240-33,324,088 allocated bytes.
New: 290.714-12,197.555 ms, 32,551,760-1,326,097,728 allocated bytes.
Allocation is cumulative current-thread allocation, not simultaneous retained
memory or process peak. No universal threshold/confidence interval is claimed.
[Environment](hierarchical/environment.json): .NET 10.0.13, Windows 10.0.26300,
x64, Intel Family 6 Model 154, 16 logical processors.

Medium/0 needs seven alternatives, Large/0 two, Large/17 eleven. Large/17 ends at
28,001 cells, only one above the 35% minimum. This remains coverage-sensitive and
expensive; nine cases are not broad statistical acceptance. Twenty parent contexts
exceed the earlier soft 4-8 grouping reference. A cap of 10% requested land permits
10.16-11.14% actual land, above the earlier soft 8% reference. Straight/coarse coast
segments, close straits and chunky bodies remain. No physical geological realism
or aesthetic acceptance is claimed.

## Reproduction and verification

From the repository root, .NET 10, choose a NEW result directory:

```powershell
dotnet run --project .\output\archipelagos-compression-c3\CompressionExperiment.csproj --configuration Release -- .\output\compression-review-new
Start-Process .\output\archipelagos-compression-c3\index.html
```

Optional single case: append `--case Large 17`. Dependencies are relative repository
links; no font installation, native GPU or external package is needed. Builds
recreate ignored bin/obj. The runner verifies old hashes, identical fields/targets,
new replay hashes, immutable ownership, independent component caps, positive
compression paths and CORE rebuild/replay. Only its isolated adapter can submit
experimental results; production Archipelagos stays unavailable.

The gallery retains 47 CPU diagnostic plots: 18 previous compression/geography,
27 new nuclei/geography/overlays and two owner-case ablations. These are not native
Laboratory screenshots. White crosses are accepted growth births; parents/tiers
are in structure.json. Existing observations and broader WG-02-D statistics remain
pending. VERSION stays v0.0.63 by explicit task authorization. No final integration.

Executed regression commands (all from repository root):

```powershell
dotnet build Evolve.sln --configuration Release --no-restore
dotnet build Evolve.sln --configuration Debug --no-restore
dotnet run --project tests/worldgen/landmass/Evolve.WorldGeneration.Landmass.Checks.csproj --configuration Release --no-build -- --report output/hierarchy-regression-validation
dotnet run --project tests/worldgen/tectonics/Evolve.WorldGeneration.Tectonics.Checks.csproj --configuration Release --no-build
dotnet run --project tests/worldgen/grid/Evolve.WorldGeneration.Grid.Checks.csproj --configuration Release --no-build
dotnet run --project tests/laboratory/Evolve.Laboratory.Checks.csproj --configuration Release --no-build
dotnet run --project tests/menu/Evolve.Menu.Checks.csproj --configuration Release --no-build
dotnet run --project tests/worldgen/tectonics/audit/Evolve.Mantle.BinaryAudit.csproj --configuration Release --no-build -- tests/worldgen/tectonics output/hierarchy-mantle-validation
```

Results: both builds, nine projects, zero warnings/errors; Landmass 22/22,
Tectonics 38/38, Laboratory 35/35, menu 16/16; Grid V01-V06 including both sets of
1,160,000 BFS comparisons; Mantle 15/15 buffers and 2,900,000 complete float words.
All 34 accepted Pangea and 30 Continents hashes matched fresh reports. Regression
and audit report destinations are intentionally ignored and not published. Choose
new destinations when repeating. No native GUI/driver validation was performed;
this task changes only experimental/headless code and publication configuration.
