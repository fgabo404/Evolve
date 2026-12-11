# Layer 02: Landmass

WG-02-A establishes the shared immutable contract and unavailable executor on
`world-landmass`, v0.0.57. It does not implement a geographic generator or
Laboratory integration in that increment. WG-02-A is now formally owner-accepted;
WG-02-B is also formally accepted. The owner formally accepts the v0.0.59
MINOR-01/MINOR-02 corrections in the WG-02-C1 authorization. v0.0.60 introduces
experimental tectonic Pangea assembly. Its independent verdict is APPROVED WITH
OBSERVATIONS, without blockers. The owner formally accepts Pangea C1, its v0.0.62
FIX01 and LAB-WRAP-01 in the C2 authorization. v0.0.63 implements experimental
Continents, subsequently formally owner-accepted. Earlier C3 implementations were
visually rejected and reverted. In the WG-02-C4 authorization, the owner formally
accepts C3 and residual FIX01 following the favorable independent verdict without
blockers. Production remains the v0.0.65 hierarchical compression-guided 1.80
implementation; the later structural alternatives A/B/C are discarded. v0.0.66
consolidates documentation and validates extensibility without changing code.
The owner subsequently accepts C4 and its favorable independent audit in the D
authorization, formally closing all of C. v0.0.67 performs WG-02-D validation and
evaluates pending observations without automatically changing production. D and
the whole layer remain subject to independent audit and formal acceptance. The binary contract
is unchanged. [The single roadmap](roadmap.md) records delivery,
independent audit and owner acceptance separately. Tectonics, E5 and GATE-01
were formally owner-closed at [the preceding closure](../tectonics/e-roadmap.md).

## Responsibility and inputs

Landmass produces land/ocean regions, connected continental groups, islands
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

- LandmassLayer.cs: prerequisite checks, Pangea/Continents/Archipelagos dispatch and explicit unavailable results for other types.
- LandmassData.cs: checked candidate/view, compact layout, canonical components and queries.
- pangea/: PangeaGenerator, its private PangeaIslandGrowth partial implementation and PangeaProfile.
- continents/: independent ContinentsGenerator and its centralized ContinentsProfile.
- archipelagos/: independent ArchipelagosGenerator, its fixed ArchipelagosProfile, deformation, ocean-topology and bounded residual-recovery partials.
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
RealEarth and later layers remain unavailable; Archipelagos is now available with explicit bounded coverage failures.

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

## Hierarchical compression-guided Archipelagos (WG-02-C3)

The owner originally approved variant C/1.80's geographic design and authorized
v0.0.64 production integration from c1150750208df86f44814cff31471689a77edf08;
that integration authorization alone was not formal acceptance. The v0.0.64
matrix failed on two seeds; v0.0.65 FIX01 resolves that historical coverage gate
as documented below. The later WG-02-C4 authorization formally accepts both C3
and FIX01. The original approved variant C/1.80 must not be confused with the
discarded structural-calibration alternative C from commit c54188ee50a9a71dea34c512351485a954817f6c.

`ArchipelagosGenerator.Generate(HexGridData, TectonicData, DeterministicStageRandom)`
returns the same checked `LayerData<int>` candidate. It uses the existing stage
stream's noise/target/budget draws and twelve deterministic budget alternatives.
A valid candidate alone returns; v0.0.65 tries bounded residual coast growth only after all twelve alternatives fail. Exhaustion of both paths throws with the best original private coverage,
so CORE marks Failed without partial publication or changing prerequisites.

- `archipelagos/ArchipelagosGenerator.cs`: real compressed-source hierarchy,
  connected positive-cost growth, unequal family budgets, controlled natural
  mergers, incremental clearance and reusable epoch workspaces.
- `archipelagos/ArchipelagosProfile.cs`: fixed owner-approved production settings;
  20 parents, six children each, primary share .30, cap .10 of target land,
  compression weight 16, Coastal noise 2.5/.35/53, deformation 1.80, 35-40%
  coverage, twelve budget alternatives and 32 birth alternatives.
- `archipelagos/ArchipelagosGrowthDeformation.cs`: the approved periodic warped
  multiscale reciprocal metric; no alternate Grid or rendering deformation.
- `archipelagos/ArchipelagosOceanTopology.cs`: whole uncommitted proposal
  validation for new ocean cycles, allowing natural joins and same-proposal fill.

No experimental exporters, alternative profiles, ablations, output dependencies,
new public configuration knobs or shared-generator changes are introduced.
Accepted Pangea, Continents, CORE, Grid, Tectonics and LandmassData are unchanged.
RealEarth remains unavailable. Laboratory uses its existing views/inspection.

All fifteen approved C outputs match complete prototype buffers and hashes.
Historical v0.0.64 matrix: Small 8/10, Medium 10/10, Large 10/10. FIX01 supersedes this coverage gate below. Small/Int64.MinValue
reaches 34.98%; Small/8675309 reaches 34.905%, both after twelve alternatives.
The same failures occur in the approved prototype. They are not published or
repaired artificially; at that historical delivery, technical acceptance was blocked
pending explicit follow-up. FIX01 and the later formal acceptance supersede that
historical status without changing these original failed measurements.
All 28 published worlds pass independent canonical connectivity, coastline,
component cap, enclosed-ocean, immutable history and deterministic rebuild checks.

The [single roadmap](roadmap.md) and [retained integration evidence](../../../../output/archipelagos-compression-c3/report.md)
distinguish geographic design approval, implementation, executed checks, historical
coverage failures and native evidence. The original report retains its delivery-time
scope; the current roadmap records subsequent acceptance and C4 separately.

### FIX01 residual recovery contract

v0.0.65 adds private ArchipelagosResidualGrowth.cs after twelve failed original
alternatives. It retains the best immutable source, reconstructs transient
connectivity, rejects pre-existing enclosed oceans and evaluates connected coast
extensions using the existing deformed step costs. Each ocean cell is considered
once at most. Existing caps/unions and ArchipelagosOceanTopology validate each
whole proposal; growth stops at ceil(.35*CellCount). No public API/profile value,
codec, seed consumption or publication authority changes. Failure returns no
candidate and discards all private progress.

All thirty reference worlds now pass; both failed Small cases gain exactly four
and nineteen cells. All 28 prior successful hashes remain unchanged. The new
28-case test fixture was copied from v0.0.64, not regenerated from FIX01 output.
Landmass 25/25 passes, including controlled cap/hole/exhaustion/atomicity fixtures.
The sole roadmap and existing report record hashes, costs and six before/after
CPU snapshots. The owner subsequently accepts C3/FIX01 in the C4 authorization
after the favorable independent verdict without blockers. No geographic
recalibration or closure of earlier observations occurs.

## Consolidated extension boundary (WG-02-C4)

The existing implementation already satisfies the approved extension model;
no source, profile, binary layout, project reference or permanent test changes
are necessary. Each generator has its own profile and private growth/recovery
decisions. None invokes another generator or depends on its profile. Shared
labeling, periodic-noise entries and the existing continental growth helpers
are reusable mechanics, not a second generator, selector or orchestrator.
Do not extract more shared code solely because growth loops look similar:
their geographic policies and deterministic draw/iteration orders differ.

| Boundary | Existing responsibility | Future extension point |
| --- | --- | --- |
| WorldType in definitions | Stable Pangea=0, Continents=1, Archipelagos=2, RealEarth=3 identities; WorldGenerationSettings rejects unknown values | Use the approved identity; any new enum member requires separate approval, preserving existing numbers. |
| LandmassLayer.Execute | Validate matching Grid and complete tectonic dynamics, then dispatch with the explicit WorldType switch | Add only the authorized real generator branch; retain explicit unsupported/unimplemented failures. |
| Each generator/profile | Consume HexGridData, TectonicData and CORE's DeterministicStageRandom; build and geographically validate a private candidate | Independent implementation and approved profile; no fallback to another world type. |
| LandmassData / LayerData<int> | Canonical components and immutable schema-1 candidate/view, independent of geography style | Reuse the existing codec and topology; do not encode generator-specific state in downstream contracts. |
| WorldGenerationOrchestrator | Stage ordering, deterministic stream, failure handling, atomic publication, progress, retry and suffix rebuild | Register the existing LandmassLayer; do not add a per-world-type orchestrator. |
| LaboratorySession.IsImplemented | Presentation capability guard for the three available WorldTypes; test-injected executors remain test-owned | Enable the new real capability explicitly after implementation; do not execute to probe availability. |
| LandmassVisualGeometry / inspection | Read the same validated LandmassData for land/ocean, components and coasts | Reuse these views without generator-specific branches or regeneration. |

The engine's three-branch dispatch and Laboratory's three-type guard are short,
explicit checks with different responsibilities. Keeping both avoids exposing
a UI capability registry from the engine or allowing Laboratory to choose an
algorithm. The existing dispatch/capability regressions cover every WorldType;
future support requires updating these two sites together. A dynamic registry,
factory, interface hierarchy or shared public capability API would add machinery
without removing a demonstrated defect, so C4 deliberately introduces none.

The common generator signature remains:

```csharp
LayerData<int> Generate(HexGridData grid, TectonicData tectonics, DeterministicStageRandom random)
```

Only LandmassLayer wraps a valid candidate in LayerExecutionResult.Success;
only CORE publishes it. Bounded generator exceptions or explicit unavailable
results mark the active stage Failed without exposing scratch masks or altering
completed prerequisites. RealEarth remains recognized but unimplemented, never
a silent alias for Pangea, Continents or Archipelagos. Unknown values are rejected
when constructing settings; the layer also retains its defensive default failure.

A future later stage reads GenerationStage.Landmasses through its existing
GenerationLayerInputs, then obtains LandmassData.FromLayerData(buffer, grid).
It queries canonical CellIds/components, IsLand/IsOcean/IsCoastal and aggregate
counts/coverage without inspecting WorldType or referring to generator classes.
This describes the unchanged contract; no Elevation or other later layer is
implemented by C4. The engine's only project reference is definitions; production
has no compile or runtime dependency on tests/ or output/. Test projects use real production
implementations, and synthetic fixtures remain test-only.

### Adding an independently approved generator

1. Define and obtain approval for its geographic profile and invariants. Use an
   existing approved WorldType or obtain separate approval for a new identity.
2. Add an independent generator/profile in the appropriate lowercase directory.
   Introduce shared mechanics only where an actual reusable need is demonstrated.
3. Consume accepted Grid and complete Tectonics from LandmassLayer's existing
   inputs. Derive randomness only from the supplied stage stream; do not modify
   another generator's calls, iteration order, parameters or recovery behavior.
4. Build a complete private candidate using LandmassData.CreateCandidate and
   the accepted Grid topology. Validate geographic rules before returning the
   immutable LayerData<int>; never publish partial or substitute geography.
5. Add its explicit WorldType branch to LandmassLayer. Keep CORE as sole owner
   of lifecycle/publication; leave unsupported selectors explicitly unavailable.
6. Enable its real capability in LaboratorySession.IsImplemented and reuse the
   existing three views/inspection, camera and manual stage advancement.
7. Extend headless checks for dispatch/capability agreement, unknown/unimplemented
   rejection, deterministic output, canonical land/ocean connectivity, approved
   coverage, atomic failure/retry/rebuild and immutable source/results. Preserve
   all accepted generators' reference hashes without regenerating fixtures.
8. Obtain owner visual approval, independent audit and formal owner acceptance;
   record each separately in the single roadmap. Implementation is not acceptance.

### Open observations and cleanup boundary

MINOR-03 (Pangea fallback), MINOR-04 (Continents profile), MINOR-05 and all
previous informative observations remain for WG-02-D. The owner's exact
MINOR-05 wording and provenance are recorded in the roadmap; C4 does not add
global ocean validation or reinterpret existing incremental topology checks.
Passing sampled references does not prove absence of a defect on every seed.

After WG-02-D audit, validation and formal owner acceptance, remove output/,
experimental projects, phase-specific tests, diagnostic tools, captures,
metrics, buffers, temporary results and regenerable products as instructed by
the owner, first identifying indispensable dependencies of other phases.
That final cleanup is not executed in C4. Frozen profiles, current algorithms,
recovery paths and shared schema remain unchanged; no WG-02-D or WG-03 begins.

## WG-02-D final technical verification

The subsequent D authorization accepts all of C, including C4 at
cb0584f7d6624f629dc08cf0dd23dfa581a421ad. The current delivery preserves every
production generator/profile, recovery path, Grid/Tectonics/CORE contract and
binary layout. RealEarth remains unavailable. No new geographic criterion,
calibration, aesthetic selection or speculative optimization is introduced.

The existing headless project adds optional final-validation/observation modes
with a predetermined shared seed list, actual CORE execution, independent public-
neighbor topology checks and isolated observations of existing production methods.
Generation timings exclude all diagnostic work. The
[final verification report](../../../../tests/worldgen/landmass/validation/readme.md)
records the 900 additional worlds, 94 approved reference hashes, failures,
performance scope, observation recommendations and exact future cleanup inventory.
It is evidence for this single roadmap, not another roadmap or formal acceptance.

Pending observations are evaluated rather than silently closed. Any proposed
production guard or policy change still needs Architect/owner authorization.
No final cleanup is performed before favorable independent audit and formal
owner acceptance of WG-02-D, and no WG-03 work or branch merge begins.
