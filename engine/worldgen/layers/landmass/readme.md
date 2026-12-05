# Layer 02: Landmass

WG-02-A establishes the shared immutable contract and unavailable executor on
`world-landmass`, v0.0.57. It does not implement a geographic generator or
Laboratory integration in that increment. WG-02-A is now formally owner-accepted;
WG-02-B is also formally accepted. The owner formally accepts the v0.0.59
MINOR-01/MINOR-02 corrections in the WG-02-C1 authorization. v0.0.60 introduces
experimental tectonic Pangea assembly. Its independent verdict is APPROVED WITH
OBSERVATIONS, without blockers. The owner formally accepts Pangea C1, its v0.0.62
FIX01 and LAB-WRAP-01 in the C2 authorization. v0.0.63 implements experimental
Continents, formally owner-accepted in the C3 authorization. v0.0.64 introduces experimental Archipelagos pending architectural and visual review. The binary contract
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

The existing WorldType switch invokes PangeaGenerator for Pangea and
ContinentsGenerator for Continents and ArchipelagosGenerator for Archipelagos. RealEarth returns
LayerExecutionResult.Failed, never synthetic geography. Request
enums remain validated by definitions. Argument/stage errors are explicit;
malformed prerequisites return failure diagnostics. WG-CORE alone owns execution,
publication, progress, exceptions/retry, rebuild and invalidation. No orchestrator,
context mutator, PRNG algorithm or simulation dependency is added. The supplied
GenerationLayerInputs.Random is the only source of each generator's substream seeds;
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

- LandmassLayer.cs: prerequisite checks, Pangea/Continents dispatch and explicit unavailable results for other types.
- LandmassData.cs: checked candidate/view, compact layout, canonical components and queries.
- pangea/: PangeaGenerator, its private PangeaIslandGrowth partial implementation and PangeaProfile.
- continents/: independent experimental ContinentsGenerator and its centralized ContinentsProfile.
- shared/: canonical component labeling, separate noise entries preserving Pangea, and C2 weighted assembly/growth primitives.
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

## Experimental Continents assembly (WG-02-C2)

ContinentsGenerator.Generate(HexGridData, TectonicData, DeterministicStageRandom)
returns the same immutable LayerData<int> candidate as Pangea. Only the existing
LandmassLayer switch selects it; only CORE publishes it. Complete R/M/Influence/
Mantle and the request-matched Grid remain prerequisites. Laboratory changes
only its real-generator capability guard and reuses all existing views/resources.
Archipelagos, RealEarth and later layers remain unavailable.

### Main-continent criterion

A main continent is a maximal connected land component with at least
ceil(totalLandCells * MinimumContinentShare) cells; the default share is 0.10.
The final partition must contain two to four such components. All other components
together occupy at most 5% of land and number zero to six. Consequently a component
between 5% and 10% cannot be hidden as an island: the candidate fails. No tiny
island can count toward the two-continent minimum. These are generator validation
rules, not new LandmassData flags, IDs or binary fields. Existing Laboratory
MASAS TERRESTRES counts every land component, including secondary islands.

### Assembly, competition and natural connections

1. Sample the total land budget (40-45%), two to four initial groups and zero to
   six possible island patches from CORE's existing Landmasses substream. Each
   bounded attempt consumes one stage word and creates a private SplitMix64 stream.
2. Sample anchors over the whole real Grid, with tectonic/noise preferences and
   cylindrical graph-distance spread. Anchors have no fixed longitude/latitude,
   symmetric layout or Voronoi territory. Each group has its own direction and
   connected set of two to four tectonic preference regions; no whole plate is land.
3. Allocate unequal continental budgets. For k groups, a non-final quota share is
   0.14 + (1 - 0.14*k) * weight / sum(weights), with weights sampled in [0.55,2).
   The last group receives the integer remainder. Reserve at most 3.5% of the
   selected land budget for secondary patches, or zero when none are sampled.
4. Sample two to four separated asymmetric nuclei per group, using its actual
   fields, spacing, extent and preferred axis. Join them by positive weighted
   Dijkstra routes on actual Grid neighbors; broaden paths and differently sized
   core patches before further growth. Reject over-budget initial assemblies.
5. Grow all groups with one competitive priority queue, unequal quotas and
   direction-dependent edge cost. Every unoccupied neighbor is eligible. Existing
   land can be traversed and initial groups may touch or overlap; components merge
   naturally. Group ownership is temporary accounting, never a geographic fence
   or published ID. Connected global land remains the only final interpretation.
6. Grow the small remaining island budget with soft mainland clearance and local
   ocean capacity scores, using FIX01 principles. Adjacent ocean is eligible.
   Recompute actual canonical components and independent-land reserve per patch.
   Absorption reduces the independent share; zero independent islands is valid.
   No compensating archipelago, ocean band, connection cut or water-pocket fill
   is applied. The selected total land target stays fixed.
7. Canonically label and check actual final components against coverage, primary
   count, primary share and secondary count/share before constructing LandmassData.
   An all-united candidate is rejected intact. At most sixteen complete attempts
   resample from deterministic substreams; exhaustion throws a diagnostic and
   CORE publishes nothing. Retry/rebuild reproduces the same sequence.

The private ContinentalAssembly record retains nuclei only during candidate construction and
phase diagnostics. Initial groups are not final continents: Small/0, for example,
starts with four groups and returns three main connected components. No persistent
group data, parallel generator, PRNG, topology, renderer or orchestrator is added.

### Exact initial controls and numerical inputs

ContinentsProfile is the source of truth for all adjustable controls; this first
revision is experimental and is not a frozen compatibility profile.

| Control | Default |
| --- | --- |
| Land / main count / main threshold | 40-45% / 2-4 / 10% of land |
| Secondary count / total secondary share / reserved budget | 0-6 / at most 5% / sampled 0-3.5% |
| Initial groups / nuclei per group / preferred regions per field | 2-4 / 2-4 / 2-4 |
| Full bounded attempts | 16 |
| Anchor samples / minimum graph spacing / spread weight | 768 / Rows * 0.60 / 4 |
| Nucleus samples / minimum spacing / maximum reach | 512 / Rows * 0.06 / 1.2 * sqrt(groupBudget/3) |
| Nucleus spread / distance penalty / axis preference | 1.1 / 0.3 / 0.9 |
| Join radius / core radius and scale / initial budget ceiling | max(2, ceil(Rows*0.018)) / max(1, int(Rows*0.025*scale)), scale 0.6-1.5 / less than 60% of group quota |
| Domain warp / broad, regional, coastal frequencies | 0.08 / 2, 7, 24 |
| Broad, regional, coastal noise mix | 0.62, 0.30, 0.08 |
| Cost | clamp(exp(-0.7*favor - 2.3*noise), 0.18, 6) |
| Directional edge multiplier | 1 + 0.75*(1-abs(dot)) + 0.2*(1-dot) |
| Region / M motion / compression / negative extension / shear | 0.55 / 0.25 / 0.65 / 0.45 / 0.20 |
| Boundary / potential / projected flow / signed vertical | 0.25 / 0.30 / 0.25 / 0.45 |
| Island remaining-slot scale | 0.6-1.4; final patch takes the exact remainder |
| Island score noise / hash jitter / clearance / capacity | 2 / 0.15 / 1.35 / 0.65 |
| Island shortlist / estimated radius / capacity | 32 / 1.7*sqrt(patchBudget/3) / 1.5*patchBudget |

Direction uses actual nearest periodic Grid centers. For neighbor edges, dot is
the projection on the group's unit heading divided by sqrt(3), the accepted
unit-radius center spacing. Graph queries and horizontal period come from Grid.
All deformation/circulation terms use observed zero-safe channel maxima; M motion
uses the unchanged 8 cm/year reference from profile M, and boundary preference is
1/(1+distance). Fields are dimensionless geography preferences, not elevation.

LandmassNoise.SampleContinents composes the existing pure PeriodicTectonicNoise
primitive with separate C2 controls and unchanged salt identities B537/C891 for
warp and 301/702/A03 for broad/regional/coastal noise (hex). The original Pangea
Sample method and all Pangea/FIX01 source remain intact. Small shared growth
primitives serve C2 assembly, broadening and island growth; accepted private Pangea
routines are not extracted or rewritten. There is no reflection in production.
Cost/group/cell heap tuples and explicit CellId seed ties fix ordering; numeric
compatibility outside the measured runtime/platform is not claimed frozen.

### Validation and limits

The [single roadmap](roadmap.md#wg-02-c2-experimental-continents-delivery) records
actual checks, shape/performance measurements and visual-review scope. The
[headless suite](../../../../tests/worldgen/landmass/readme.md#continents-checks)
protects the real executor and all 34 accepted Pangea outputs.

Broad warped fields, multiple nuclei, weighted routes and directional competition
supply structural irregularity before fine coastal noise; twelve ablations
measure actual influence. They do not prove geological realism or that every
shape satisfies the owner's desired very high irregularity. Some results remain
compact, reach polar edges, wrap the map or enclose water. Natural unions can
collapse all groups and cause bounded retries; all rejected cases are retained
in local evidence. A sampled matrix does not prove success for every Int64 seed.
No elevation, depths, continents naming, active game, saves or C3 is implemented.

## Archipelagos C3 construction and validation

C3 adds ArchipelagosGenerator/ArchipelagosProfile under archipelagos/, plus
ArchipelagoConvergence for real boundary-curve extraction and source-distance
fields. This additional file separates provenance/topology from candidate growth.
The common schema, accepted generators, CORE and frozen tectonic profiles are
unchanged. RealEarth remains unavailable. This is an experimental geographic
model requiring architectural and visual review, not physical geological proof.

Each nucleus stores a genuine compressional boundary index: negative SignedNormal,
Convergence at least 0.1, and Convergent or Mixed interaction. Pure transform,
divergent and quiet boundaries cannot supply nuclei. Edges on the same unordered
plate pair connect only through shared physical hex corners. A curve may bridge
at most four noneligible edges on that same actual boundary; these guide edges
never seed land. Eligible edges must cover at least half of the retained guide
curve, with length at least ceil(0.08 * Rows), minimum two. Selection balances
length, mean convergence and cylindrical spread; insufficient sources fail.

The selected four-to-eight curves are the source lineages of island families.
Nuclei have a normal offset of at most floor(0.20 * Rows) hex steps. The offset may cross another regional plate edge; region IDs are not placement fences. Land must remain within
ceil(0.30 * Rows) steps of a genuine source of its own island. These are explicit
regional geometric belts, not kilometers or a physical subduction-width law.
They allow island breadth and forearc/backarc displacement with the approved
35-40% coverage; they remain subject to owner review. Earlier narrower belts and
their unfavorable outputs are retained in the local diagnostic evidence.

An attempt proposes 60-80 variable-budget births (intermediate nuclei, not
final islands). The initial whole-patch union cap is 2.5% of the original land
target, reserving room for later growth/mergers. Connected Dijkstra growth uses
the local genuine source tangent, plate motion, normalized compression,
extension, shear and all three Mantle channels, plus independent warped
broad/regional/coastal noise. Clearance and source distance contribute finite positive costs. Expansion clearance excludes the growing island itself; exact shared BFS fields are cached only while the accepted mask is unchanged. Immediately adjacent ocean is never forbidden by a moat mask.

Each birth receives at most 24 whole-candidate trials. Rejected patches are
discarded intact, never cropped or cut. An unplaceable budget is deferred to expansion of sourced components. When count headroom falls to the minimum plus eight, remaining genuine-source births may be retried with smaller budgets, within the total 80-nucleus cap. A whole deferred birth is rejected if it consumes this reserve without adding an independent island; subsequent expansion can still join it naturally. No unrelated filler is created.
At most 512 expansion trials add up to 0.2% of Grid cells each. Actual connected
components constrain natural mergers; no provisional accepted patch can bypass
the final 8% maximum or 20-island minimum. A complete attempt must meet the
original target exactly. At most 24 complete attempts use CORE-derived substreams.
Failure exhausts explicitly and publishes no candidate; no quota is relaxed.

Final labels are canonical maximal components from the shared topology. Every
island must contain a sourced nucleus. An island joining multiple source lineages
belongs to its most numerous nucleus lineage, ties by selected-source index;
its original sources remain valid for association checks. This prevents a single
natural union from transitively renaming all neighboring chains as one group.
A family must form one spatial graph through ocean gaps no longer than
ceil(0.14 * Rows) cells. Foreign-family land cannot serve as a bridge. These
families need not be separated by an artificial empty-water boundary. Validation
requires four-to-eight represented coherent families, 20-60 final independent
islands, no island over 8% of all land, and 35-40% actual land coverage.

Profile controls centralize all quotas, source belts, recovery limits, costs and
noise settings. Validation permits tightening quotas, never exceeding the owner
envelope; non-finite values are rejected. Full defaults are exported by the
permanent checks. No reference hashes freeze this experimental C3 algorithm.
The [single roadmap](roadmap.md) records actual validation and limitations.
