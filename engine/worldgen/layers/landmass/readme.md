# Layer 02: Landmass

WG-02-A establishes the shared immutable contract and unavailable executor on
`world-landmass`, v0.0.57. It does not implement a geographic generator or
Laboratory integration in that increment. WG-02-A is now formally owner-accepted;
WG-02-B is also formally accepted. The owner formally accepts the v0.0.59
MINOR-01/MINOR-02 corrections in the WG-02-C1 authorization. v0.0.60 introduces
experimental tectonic Pangea assembly. Its independent verdict is APPROVED WITH
OBSERVATIONS, without blockers; formal acceptance is distinct. The owner visually
approves the FIX01 island experiment and authorizes its v0.0.62 production
integration, pending correction audit and formal acceptance. The binary contract
is unchanged. [The single roadmap](roadmap.md) records delivery,
independent audit and owner acceptance separately. Tectonics, E5 and GATE-01
were formally owner-closed at [the preceding closure](../tectonics/e-roadmap.md).

## Responsibility and inputs

Landmass will produce land/ocean regions, connected continental groups, islands
and coastal queries using the accepted Grid, Tectonics and existing WorldType.
Pangea, two-to-four continents, archipelagos and future extensions have separate
authorized increments. RealEarth remains an existing selection without an
implemented generator. Do not produce placeholder worlds.

LandmassLayer implements IWorldGenerationLayer with GenerationStage.Landmasses
(the existing plural enum identity remains unchanged). Execute reads only
GenerationLayerInputs: one Grid descriptor matching request MapSize, and a
Tectonics result accepted by the existing checked TectonicData reader. This
reader still supports its accepted schema-1/schema-2 contracts. LandmassLayer
now additionally requires valid regions, motion, boundaries, Influence and
Mantle before its WorldType switch; valid but insufficient historical R/M
results are rejected with a prerequisite diagnostic and no candidate. This
does not remove Tectonics' legacy-reader compatibility or change its contracts.
Normal current Tectonics publication contains schema 2/features 31.

The existing WorldType switch invokes PangeaGenerator only for Pangea. The other
three branches return LayerExecutionResult.Failed, never synthetic geography. Request
enums remain validated by definitions. Argument/stage errors are explicit;
malformed prerequisites return failure diagnostics. WG-CORE alone owns execution,
publication, progress, exceptions/retry, rebuild and invalidation. No orchestrator,
context mutator, PRNG algorithm or simulation dependency is added. The supplied
GenerationLayerInputs.Random is the only source of Pangea substream seeds;
unavailable branches consume no random words.

## LandmassData immutable contract

Both builders and checked readers reuse HexGridData topology, including the
east/west seam and missing polar neighbors. Public factories:

```csharp
LayerData<int> LandmassData.CreateCandidate(HexGridData grid, IEnumerable<int> componentIds)
LandmassData LandmassData.FromLayerData(LayerData data, HexGridData grid)
```

CreateCandidate checks exact input length and all invariants, then creates the
existing defensively copied LayerData<int>, owned by GenerationStage.Landmasses.
It returns a candidate only; callers must use the existing orchestrator to publish.
FromLayerData validates ownership, element type, header and topology, then holds
the immutable buffer reference. It does not copy the world. No public constructors
or mutation APIs are exposed. No object/reference payload bypasses LayerData.

Queries: GetCellId(HexOffset), IsLand(CellId), IsOcean(CellId),
GetLandmassId(CellId), GetOceanId(CellId), IsCoastal(CellId). Metadata: Size,
CellCount, SchemaVersion, LandmassCount, OceanCount, LandCellCount,
OceanCellCount, LandCoveragePercentage. Invalid CellIds/coordinates throw
ArgumentOutOfRangeException. Coverage is `100d * LandCellCount / CellCount`,
in percent, without rounding or generator-specific quotas. All-land and all-ocean
are legal contract fixtures, not outputs of an unavailable production generator.

### Word layout and identity

One signed Int32 word per cell, preceded by four Int32 header words. Binary
transport, when needed, writes these words as little-endian Int32 without padding;
this increment defines the layout, not a save-file system or separate serializer.

| Word | Value |
| --- | --- |
| 0 | Magic `0x4C4D4153` |
| 1 | Schema revision `1` |
| 2 | Existing MapSize numeric identity |
| 3 | Exact Grid CellCount |
| 4 + CellId | Positive land component ID or negative ocean component ID |

Published bytes: `16 + 4 * CellCount`: Small 80,016; Medium 180,016;
Large 320,016. Dimensions come from Grid presets, never a second dimensions
table. HexGridData exposes dimensions rather than MapSize, so the codec resolves
the selector by comparing against those actual presets.

CellId is Grid's row-major identity. Positive IDs 1..LandmassCount and negative
labels -1..-OceanCount represent maximal connected components of each kind.
Each namespace is independently numbered by ascending minimum CellId. Thus an
equivalent partition has exactly one legal labeling, independent of traversal
order or random IDs. A disconnected reuse, gap, swapped order or adjacent
same-kind cells with different IDs is invalid. Zero and labels outside
[-CellCount, CellCount], including Int32.MinValue, are rejected in stored data.
Queries expose positive IDs; MissingId=0 means the cell belongs to the other kind.

IsCoastal is true on either side of an actual land/ocean adjacency. Missing polar
neighbors do not imply ocean; seam neighbors participate normally. Coastlines
are computed on demand over at most six neighbors, never stored as a redundant
per-cell array. Counts are derived once by checked reading, with ocean count of
cells and coverage derived from those counts. Persisted storage has no flags,
coordinates, duplicated IDs, per-cell objects or per-component arrays.

### Validation cost and limits

Ascending first visits plus a reusable queue and visited bitmap validate canonical
maximal components in O(cells + edges) time and O(cells) temporary scratch.
Only the signed-label buffer and a few aggregate values remain in the view.
Candidate construction has a private packed array followed by LayerData's
required defensive copy; invalid candidates are rejected before that copy.
Cache a validated immutable view; do not revalidate per cell or rendered frame.

The contract does not decide land coverage targets, coast smoothing, tectonic
influence policy, generator algorithms, or continent-count thresholds beyond
the already approved future two-to-four-continent objective. Those policies
belong to each authorized generator, not this shared codec.
The previous documentation under landmasses/ is consolidated here; its historical
roadmap scaffold remains in Git, without a second active plan.

## Files and validation

- LandmassLayer.cs: prerequisite checks, Pangea dispatch and explicit unavailable results for other types.
- LandmassData.cs: checked candidate/view, compact layout, canonical components and queries.
- pangea/: PangeaGenerator, its private PangeaIslandGrowth partial implementation and PangeaProfile.
- shared/: canonical component labeling and composition of the existing periodic noise primitive.
- [Headless checks](../../../../tests/worldgen/landmass/readme.md): synthetic partitions and actual WG-CORE integration.
- [General roadmap](../../roadmap.md) and [logical architecture](../../../../architecture.MD).

```powershell
dotnet run --project .\tests\worldgen\landmass\Evolve.WorldGeneration.Landmass.Checks.csproj --configuration Release
dotnet build .\Evolve.sln --configuration Debug
dotnet build .\Evolve.sln --configuration Release
```

## Experimental Pangea assembly (WG-02-C1)

`PangeaGenerator.Generate(HexGridData, TectonicData, DeterministicStageRandom)`
returns the existing checked `LayerData<int>` candidate. It neither publishes
nor changes context/progress. FIX01 replaces only secondary-land assembly with
the visually approved natural-growth strategy. Its 34 prototype outputs have
compact regression hashes; this is not a new tectonic compatibility profile.

1. Choose 4-6 connected tectonic regions using actual plate adjacency and the
   stage stream. Sample 3-6 distinct, separated partial nuclei inside those
   regions, scoring real deformation/circulation and periodic noise. Whole plate
   territory is never automatically land. Placement has no fixed map center.
2. Connect nuclei by a weighted minimum-distance spanning tree over their Grid
   distances; each edge follows a positive-cost Dijkstra route on real neighbors.
   Dilate every route by `ceil(Rows * .035)` (at least two cells), then combine
   differently sized partial core patches. Broad joins exist before coast growth.
3. Grow the connected assembly with a multi-source first-arrival frontier using
   positive tectonic/noise costs until its exact sampled land budget is reached.
   No circular/elliptical global mask or independent topology is used.
4. Rank unoccupied ocean cells by the same tectonic field, periodic noise,
   deterministic jitter, soft mainland-clearance preference and available local
   ocean space relative to planned patch size. Grow with unchanged weighted Grid
   traversal. Occupied land alone is ineligible: there is no coastal exclusion
   ring, minimum birth distance or restriction stopping a natural connection.
   Temporary union-find tracks real components, including seam connections and
   absorbed earlier islands. Raise the target land budget when a connection
   requires more independent land, always within the original coverage/share
   bounds. Never cut connections, remove continental land or fill water pockets.
5. Label maximal land/ocean components canonically, call the unchanged checked
   codec, and validate total coverage and dominant-component share. Each of at
   most three continental attempts allows three island-only attempts of at most
   96 growth operations, keeping the same continental mask and fields within
   those island retries. Exhaustion throws an explicit diagnostic; CORE records
   failure without publishing any scratch data. Retry/rebuild uses the same stream.

### Initial adjustable profile

Continental and existing scoring controls remain in the unchanged PangeaProfile.
The exact approved FIX01 constants live in the private PangeaIslandGrowth partial
implementation. Frozen R/M/Influence/Mantle profiles are read-only inputs.
Source is authoritative for exact defaults and validation.

| Control | Initial value |
| --- | --- |
| Total land fraction | 0.40-0.45, never below 0.40 |
| Main component / all land | 0.90-0.97; secondary islands are the remainder |
| Partial nuclei / selected connected regions | 3-6 / 4-6 |
| Candidate samples per nucleus | 1,024 |
| Minimum nucleus separation / maximum distance from first | Rows * 0.125 / Rows * 0.9 |
| Nucleus separation weight/cap; extent penalty | 3 / 0.35; 0.8 |
| Core radius and independent scale | Rows * 0.065; 0.7-1.5, at least two cells |
| Join radius / maximum initial assembly budget | Rows * 0.035 rounded up / 0.32 of all cells |
| Warp fraction; broad/regional/coastal frequencies | 0.045; 3 / 9 / 24 |
| Broad/regional/coastal mix | 0.55 / 0.30 / 0.15 |
| Growth cost | clamp(exp(-0.75 * favor - 2.6 * noise), 0.18, 6) |
| Individual island budget | (0.0006-0.003 of all cells) * (1 - 0.5 * reservePressure), at least three, capped to remainder |
| Island noise/jitter weights | 2 / 0.15 |
| Soft clearance weight | 1.35 + reservePressure * 1.0 |
| Soft clearance | distance / (distance + 1.7 * sqrt(plannedCells / 3)) |
| Ocean capacity score | 0.65 * min(1, available / (1.5 * plannedCells)) |
| Capacity scoring radius / candidate shortlist | ceil(1.7 * sqrt(plannedCells / 3)), at least one / 32 |
| Capacity search limit | max(plannedCells, ceil(1.5 * plannedCells)); scoring only, never a growth boundary |
| Island-only retries / growth operations per retry | 3 / 96 |
| Region / motion / compression / extension / shear weights | 0.65 / 0.25 / 0.65 / 0.45 / 0.20 |
| Boundary / potential / horizontal flow / vertical weights | 0.25 / 0.30 / 0.25 / 0.45 |
| Bounded attempts | 3 |

`favor` adds selected-region membership (+1/-1), M velocity projected on a
seed-selected heading (normalized by the accepted M maximum of 8 cm/year),
compression, negative extension, shear, boundary proximity `1/(1+distance)`,
signed mantle potential, projected horizontal flow and signed vertical motion.
Deformation channels use observed maxima; signed potential/vertical use maximum
absolute value and flow uses maximum magnitude, with zero-safe normalization.
These are dimensionless geographic preferences, not elevation or crust classes.

Noise directly reuses the existing pure PeriodicTectonicNoise Sample/Hash
implementation in the same Engine assembly. Each sample has its existing three
octaves, doubled frequencies and half amplitude. X/Y warp salts are B537/C891;
broad/regional/coastal salts are 301/702/A03 (hex), XORed with the attempt noise
seed. Coordinates use Offset column and row + 0.5 * column parity; periodic X
and open Y preserve Grid's even-column seam. No new PRNG or frozen profile change.

One UInt64 from CORE's Landmasses stream seeds a fresh existing SplitMix64 stream
per attempt. Unit values use the top 53 bits divided by 2^53; bounded integer
choices use unsigned remainder. Heap priorities explicitly break cost ties by
CellId; island ranking also breaks ties by CellId. No ambient randomness,
runtime hash ordering, parallel execution or world seed truncation participates.
Minor modulo bias is retained as an explicit experimental selection policy.

FIX01 preserves all random draws through mainland growth. A two-word lookahead
from that same PRNG is replayed as the first two island budgets before continuing
the original stream. Those two words also seed island-only retries two and three;
their selection jitter salt is noiseSeed XOR recoverySeed. The first attempt's
salt is the unchanged noiseSeed. This reproduces the prototype without reading
CORE's private PRNG state, copying its algorithm or modifying its contract.

For actual main-component size M and land count L, target limits are
max(ceil(0.40N), ceil(M/0.97)) and min(floor(0.45N), floor(M/0.90)).
Reserve pressure is clamp(max(0, ceil(M * (1/0.97 - 1)) - (L-M)) /
max(1, maximumAllowed-L), 0, 1). The previous target may increase within these
limits after unions. Infeasible reserve or bounded exhaustion rejects the private
candidate. Final canonical validation remains under the existing codec and CORE
publication remains atomic.

### Historical comparison and reuse

Reviewed at `ef35e9f8865b02081c8f532a298a314e01091a8d` under
`GEvolve.Engine/World/worldgenerationold/LandmassGeneration/`:

| Historical component | Current decision |
| --- | --- |
| PangaeaFromPlatesGenerator | Adapt its real plate-adjacency/connected-subset idea and noisy connected growth. Replace whole-plate initialization, fixed sixteen-plate assumptions and reconstructed random motion with partial nuclei and actual published 14-plate R/M/Influence/Mantle inputs. |
| Shared/PeriodicNoise | Reuse its already-adapted successor PeriodicTectonicNoise directly; add only Landmass-specific periodic domain warp and scale composition. No duplicate lattice/hash implementation. |
| Shared/HexRegionUtilities | Adapt separated-nucleus sampling, bounded local island growth and explicit budgets. Replace old topology/random APIs with accepted Grid/CORE; canonical labels follow current LandmassData. |
| PangaeaBaseFields and elevation/pocket filling | Do not import retained debug world fields, elevation or unconditional inland-water filling. Such filling would change the exact approved land budget. |
| New work | Broad weighted assembly joins, all published dynamics scoring, soft space-aware island birth, unrestricted growth, dynamic component budgets, final quota checks and canonical publication integration. |

No historical session, geography codec, topology, mantle model or graphical
framework is imported. This is an adaptation of compatible techniques, not a
restoration of old outputs.

### Limits and evidence

The [single roadmap](roadmap.md#wg-02-c1-experimental-delivery) records actual
results. Real output may touch polar boundaries, cross the seam or contain
enclosed water components; no ice margin or hydrological classification is
implemented. Broad joins do not guarantee a global minimum neck width after
growth. Statistical realism and aesthetic quality remain calibration tasks;
the 34 FIX01 cases are not exhaustive over Int64. Scratch arrays and
priority queues are temporary O(N) storage, with no persisted cell objects or
neighbor cache. Reported thread allocations are cumulative, not peak memory.
The approved isolated experiment observed 38-43% more generation time, relocated
islands and raised coverage in three cases. Narrow natural straits remain: 25
one-water-cell channel cells across the 34 cases, four in the original problem
worlds. No claim of geological realism, statistical closure or elimination of
every strait follows. MINOR-03 nucleus fallback remains unchanged and open.
