# Layer 03: Elevation

**Status:** WG-03-00/A/B1 formally accepted; WG-03-B2 regional base delivered
for review. Complete production Elevation remains unavailable.
**Branch:** world-elevation. **Delivery:** v0.0.74.
**Base:** v0.0.73 / fb6473ca8f3ab3723eaeedd02f5ed97206f073f6.

Elevation preserves Landmass geography: ocean is exactly 0 and land is 1-99.
There is no bathymetry, negative height or independent meter field. Pangea,
Continents and Archipelagos share one future engine; RealEarth stays unavailable.
Regional Continental Base uses double without final quantization. Tectonic
Relief, Mantle Adjustment and Terrain Detail are not implemented. B2 coefficients
are provisional for B3 evaluation; no geographic profile is frozen.

## Files and authority

| File | Current responsibility |
| --- | --- |
| ElevationData.cs | Checked immutable byte candidate/view, metadata and canonical CellId queries. |
| ElevationLayer.cs | Validate actual prior results, then return an explicit unavailable failure without candidate/random consumption. |
| ElevationGenerator.cs | Define stable independent process streams only; there is no Generate terrain method. |
| generation/ContinentalGeometry.cs | Internal multiorigin coastal distances and immutable statistics over existing Landmass components; no elevation assignment. |
| ElevationProfile.cs | Immutable provisional coefficients for the three implemented WorldTypes. |
| generation/ContinentalBase.cs | Shared private regional base; reuses geometry and pure periodic noise, drawing only from ELVBASE1. |
| game/laboratory/ElevationVisualGeometry.cs | Fixed-scale colors and selected-cell text from validated immutable data; not registered in the live selector. |
| tests/worldgen/elevation/ | Headless production-contract tests; synthetic heights and fault executors are test-only. |

Continental Base, Tectonic Relief, Mantle Adjustment and Terrain Detail are private
contributions, not additional CORE stages. Empty future classes are not created.
Existing CORE remains the sole lifecycle authority.

## Binary contract: schema 1

One LayerData<byte> owned by GenerationStage.Elevation contains six uint32
little-endian header fields and one byte per canonical Grid CellId, without
padding, reserved gaps or trailing bytes. Enum values retain Definitions identities.

| Byte offset | Width | Meaning / exact validation |
| --- | ---: | --- |
| 0 | 4 | Magic 0x56454C45; bytes 45 4C 45 56 (ASCII ELEV). |
| 4 | 4 | SchemaVersion = 1. |
| 8 | 4 | GenerationRevision = 1. |
| 12 | 4 | Existing MapSize; must match immutable request and Grid preset. |
| 16 | 4 | Exact CellCount from Grid. |
| 20 | 4 | Existing WorldType; exact request match, only Pangea/Continents/Archipelagos. |
| 24 + CellId | 1 | Elevation 0-99; zero iff the checked Landmass view says ocean. |

Exact lengths: Small 20,024; Medium 45,024; Large 80,024 bytes. No duplicate
coordinates, component IDs, coast masks, physical heights or terrain categories
are stored. Header identity is independent of root VERSION/assembly metadata.
Schema 1 defines representation; revision 1 identifies this initial generation
contract. It does not claim a calibrated algorithm or frozen geographic outputs.
The first complete generator must explicitly review its generation revision;
intentional later numerical-policy changes require revision/compatibility review.
Unknown schemas/revisions are rejected, never silently reinterpreted. RealEarth
needs separately authorized support; finite values alone do not enable it.

## Immutable API and validation

```csharp
LayerData<byte> ElevationData.CreateCandidate(GenerationRequest request,
    HexGridData grid, LandmassData landmass, IEnumerable<byte> elevations)
ElevationData ElevationData.FromLayerData(LayerData data,
    GenerationRequest request, HexGridData grid, LandmassData landmass)
byte GetElevation(int cellId)
bool IsLand(int cellId)
bool IsOcean(int cellId)
```

Metadata properties SchemaVersion, GenerationRevision, Size, CellCount and
WorldType are get-only. Creation checks exact input enumeration length, header,
range and every land/ocean identity before LayerData makes its defensive copy.
The checked view retains that immutable buffer without copying the world or
retaining another mask. Indexing returns values, never mutable references.
Canonical zero/nonzero identity permits IsLand/IsOcean without duplicate storage.

Null arguments throw ArgumentNullException; malformed ownership/storage/header,
unsupported revision/type, incompatible request/Grid/Landmass, wrong counts or
land/ocean heights throw ArgumentException. Invalid CellIds throw
ArgumentOutOfRangeException. Bounds/header length are checked before decoding.
A negative signed storage representation is rejected by the byte type check;
bytes 100-255 are invalid. Cache checked views; validation is O(N), access O(1).

The current upstream schemas contain no seed/WorldType provenance in Landmass.
The reader checks dimensions, supplied land/ocean identity and request metadata;
it does not claim cryptographic proof that arbitrary externally supplied inputs
share a seed. Normal execution obtains the preceding publications from one CORE
context, rather than pairing arbitrary external views.

## Productive prerequisites and lifecycle

ElevationLayer accepts only GenerationLayerInputs for Elevation. Grid must be
one matching HexGridDescriptor. TectonicData.FromLayerData must accept the actual
buffer and expose regions, motion, boundaries, Influence and Mantle; valid but
insufficient historical schema-1 ownership/M data is explicitly rejected.
The existing checked reader validates frozen profiles; no replacement formulas
or regenerated tectonic result are added. LandmassData.FromLayerData validates
the actual canonical components/topology against the same Grid.

Diagnostics identify the failing prerequisite. Complete valid inputs still
return unavailable, with no flat/random/provisional candidate and no random draw.
The production Laboratory continues to register only Grid/Tectonics/Landmass.
No new option, execution capability, renderer, window or synthetic geography is
enabled. Public candidate construction is a data contract, not a production
execution path or permission to bypass CORE. Test executors alone exercise
successful Elevation publication until full generation is authorized.

CORE alone enforces ordering, exclusive operations, progress, atomic publication,
retry and suffix invalidation. Tests validate their use through the real
orchestrator, including stable historical snapshots after reconstruction.
CORE, Grid, Tectonics, Landmass, their profiles and reference fixtures are unchanged.

## Deterministic process domains

ElevationGenerator.CreateProcessRandom(request, process) constructs the existing
DeterministicStageRandom with initial state:

```text
DeriveSeed(request.Seed, GenerationStage.Elevation) XOR processDomain
```

| Process | uint64 domain | Little-endian ASCII |
| --- | --- | --- |
| ContinentalBase | 0x3145534142564C45 | ELVBASE1 |
| TectonicRelief | 0x3154434554564C45 | ELVTECT1 |
| MantleAdjustment | 0x31544E414D564C45 | ELVMANT1 |
| TerrainDetail | 0x314C544544564C45 | ELVDETL1 |

Each call returns a fresh independently owned stream. Consuming one never
advances another; stream creation order and other-stage consumption are irrelevant.
No ambient RNG, process hash or order-dependent parent draws are used. Domain
identity is stable, not a geographic parameter. Size/type do not alter domain
state for a fixed seed. This is deterministic stream isolation, not a claim of
cryptographic randomness. Unknown process identities are rejected. No other
stage/domain or CORE PRNG arithmetic changes.

## Laboratory foundation and verification

ElevationVisualGeometry exposes a fixed legend 0-99, blue ocean and a continuous
land gradient from existing green at 1 to white at 99; it never rescales by the
world maximum. Inspection uses real data values and zero/nonzero land identity.
It owns no mesh, camera or generation. Synthetic tests exercise every height,
all sizes, canonical selection and existing camera/picker across repeated images.
Live selector/color-buffer wiring is deferred until a real complete result is
available in an authorized increment; no new native/GPU visual claim is made.

The headless Elevation runner reports A01-A13 individually. It covers immutable
ownership, full height range, ocean/land constraints, exhaustive row-major IDs,
malformed headers/types/lengths, metadata mismatch, complete prerequisites,
upstream preservation, atomic failure/exception/invalid-candidate retry, rebuilds,
live independent streams, synthetic presentation and production unavailability.
It builds real upstream Pangea worlds for integration; test-only heights do not
pretend to be approved terrain. Existing Laboratory regressions additionally
verify that all stages after Landmass remain unavailable in the normal session.
A14 is the separate Grid/Tectonics/Laboratory/menu/Mantle regression set; A15 is
Debug/Release solution compilation. See [tests](../../../../tests/readme.md).

```powershell
dotnet restore .\Evolve.sln --force
dotnet build .\Evolve.sln --configuration Debug --no-restore
dotnet build .\Evolve.sln --configuration Release --no-restore
dotnet run --project .\tests\worldgen\elevation\Evolve.WorldGeneration.Elevation.Checks.csproj --configuration Release --no-build --no-restore
```

[Roadmap and review gates](roadmap.md) distinguish implementation, architecture
review, independent audit and formal acceptance. B1 is accepted; B2 alone is
authorized for this delivery. B3 and later stages require explicit authorization.

## Continental geometry: WG-03-B1

`ContinentalGeometry` is internal to the Engine's Elevation generation namespace.
It is working data reused by B2, not a CORE publication, new stage or binary schema.
`Calculate(HexGridData grid, LandmassData landmass)` requires matching immutable
dimensions, and returns a privately owned distance array and component summaries.
It does not retain inputs, duplicate coordinates/labels, alter Landmass, assign
heights or consume any random stream (including ELVBASE1).

All terrestrial cells adjacent to actual ocean are simultaneous BFS sources with
distance 0. Propagation uses `Grid.TryGetNeighbor` over six directions and only
enters unvisited land of the same canonical LandmassId. Missing polar neighbors
are ignored; east/west seam neighbors are real edges. Ocean is always -1.
After traversal, an unreached land cell rejects the entire calculation with an
ArgumentException identifying its coastless LandmassId; distances are never
invented. All-ocean input is valid with zero components; all-land input rejects.

One source scan, one BFS and linear statistic passes cost O(N + E), with O(N)
working/retained memory. A scratch int queue holds at most the land-cell count;
each land cell enters once. Summaries use long distance sums and double means
and shares. Histogram lengths sum to at most the land-cell count. No per-cell
object, separate coast mask, adjacency cache, normalized distance array or
context-retained diagnostic buffer is created.

| Internal query | Contract |
| --- | --- |
| CellCount, Rows, ComponentCount | Get-only dimensions and canonical land-component count. |
| GetCoastalDistance(CellId) | Exact minimum terrestrial hex steps to its own component's coastal land; ocean -1. |
| GetRelativeCoastalDistance(CellId) | Land distance / grid.Rows; ocean -1. Resolution-relative, not kilometers. No normalization by component maximum. |
| GetComponent(LandmassId) | Existing 1-based canonical land ID; no relabeling or new continent/island classification. |
| Component | Get-only LandmassId, CellCount, MapShare, LandShare, CoastalCellCount, MaximumCoastalDistance, MeanCoastalDistance and DistanceFrequencies. |

Shares are fractions in [0,1], with denominators all map cells and all land cells
respectively. Histogram index is exact distance and its value is cell count;
index 0 is CoastalCellCount. Component clones the supplied histogram before
wrapping it as read-only; neither callers nor retained input aliases can change
it (B1 MINOR-01 correction in B2). No backing arrays are exposed. Null inputs throw ArgumentNullException,
dimension mismatches/coastless components ArgumentException and invalid cell or
component IDs ArgumentOutOfRangeException. The existing Elevation check assembly
alone receives an additional named friend grant through the Engine project, so
tests exercise the actual internal type without exposing it publicly or changing
CORE source/behavior. Tests do not use that grant to mutate context state.

### Required tectonic authority in WG-03-C

Major mountain belts must be primarily associated with convergent plate joins.
Their location, orientation, intensity and extent must use actual Boundary,
Compression, Influence and Distance results. Tectonic activity is the principal authority
for major cordilleras; coastal distance is not a substitute mountain-placement
rule. This is a requirement for C, not implementation or authorization in B1.

### B1 reproducible verification and diagnostics

The existing runner retains A01-A13 and adds B1-01 through B1-11 individually,
plus one shared B1-12/13/14 matrix group (25 executable groups total). Controlled
single-cell, narrow, irregular, separated, polar, seam, all-ocean and coastless
fixtures use an independently coded odd-column offset graph. Per-cell reference
searches check controlled distances; independent priority-queue Dijkstra checks
every cell of all 27 real Pangea/Continents/Archipelagos worlds (three sizes,
seeds 0, 1, -1). Statistics, exact replay, prior buffer identities/hashes and
production unavailability are checked; no new fixture or reference export occurs.
B1-15 is the separate existing regression/build commands in
[tests/readme.md](../../../../tests/readme.md#run-all-surviving-suites).

```powershell
dotnet build .\Evolve.sln --configuration Debug --no-restore
dotnet build .\Evolve.sln --configuration Release --no-restore
dotnet run --project .\tests\worldgen\elevation\Evolve.WorldGeneration.Elevation.Checks.csproj --configuration Release --no-build --no-restore -- --diagnostics .\output\elevation-b1
```

The optional flag creates ignored worlds.csv and 27 SVG coastal-distance maps
from the same production geometry. Per-cell tooltips show canonical IDs, exact
steps and relative distances. Colors only illustrate depth; they are not heights,
terrain calibration, a live Laboratory view or visual acceptance evidence.
CSV includes complete-distance SHA-256 and upstream publication digests. The
Grid digest encodes its single size descriptor as UTF-8; integer payload digests
encode their complete native bytes on this little-endian host. Diagnostic and
oracle work is outside the measured interval. No flag means no diagnostic files.

Each world reports one warm geometry call's wall time and thread-managed allocated
bytes, after a controlled geometry warm-up. This is indicative evidence, not a
benchmark threshold, peak process/GPU memory or exclusive-host measurement;
other regression processes ran concurrently. Distance storage alone is 4N bytes
(80,000 / 180,000 / 320,000). The scratch queue and small summaries account for
additional allocations. See the roadmap for actual results and limitations.

## Regional Continental Base: WG-03-B2

`ContinentalBase.Create(request, grid, landmass)` is an internal working-data
factory. It checks request size/type, computes ContinentalGeometry from that
exact Landmass view, selects the immutable ElevationProfile by existing WorldType
and draws exactly two words from the existing ELVBASE1 factory. They seed the
primary and secondary fields. No other stream is consumed; component count,
size and iteration order do not change the two-word seed policy. RealEarth
throws NotSupportedException. Null/dimension/coastless input errors retain B1's
checked behavior. No complete candidate is produced or published by this factory.

For terrestrial CellId c in component k:

```text
d = exact coastal distance(c) / grid.Rows
a = sqrt(component(k).MapShare)
C = -CoastalAmplitude * exp(-d / CoastalDecayScale)
G = ComponentAmplitude * (2*a / (a + ComponentScale) - 1)
R = PrimaryAmplitude * primary(u,v) + SecondaryAmplitude * secondary(u,v)
B(c) = clamp(InitialLevel + C + G + R, 1, 40)
B(ocean) = 0
u = (column + 2/3) / Columns
v = (row + 0.5*(column & 1) + 0.5) / (Rows + 0.5)
```

u/v are double-precision analytical Grid center coordinates divided by the
actual cylindrical period/map height; half-column vertical shifts are retained.
X is normalized modulo one world, while Y stays bounded and open at its poles.
They are geometric resolution coordinates, not kilometers. Both fields directly
reuse unchanged PeriodicTectonicNoise.Sample(u,v,1,1,frequency,seed), including
its three octaves with amplitudes 1, 1/2, 1/4 (divided by 1.75) and cubic smooth
interpolation. No copied lattice implementation or per-cell random noise exists.

C is negative, smooth and bounded, relaxing toward zero inland. G is one bounded
area-based offset per component and contains no second coast-distance term.
Its MapShare denominator is the entire map, rather than the largest component
or the component's own maximum depth. R remains position-dependent at identical
coastal distances, allowing low interiors and elevated coastal regions. There
is no per-world extrema normalization, terrain classification, or distance-only
central mound rule. Ocean identity and component labels remain Landmass-owned.

### Provisional profiles and units

| Coefficient | Pangea | Continents | Archipelagos | Meaning |
| --- | ---: | ---: | ---: | --- |
| InitialLevel | 18 | 17 | 14 | Initial normalized terrestrial level. |
| CoastalAmplitude | 3 | 4.5 | 6 | Maximum coastal reduction in base-height units. |
| CoastalDecayScale | 0.035 | 0.030 | 0.020 | E-folding distance / Grid.Rows. |
| ComponentAmplitude | 3 | 3 | 2 | Bound on the signed area conditioning offset. |
| ComponentScale | 0.18 | 0.12 | 0.04 | sqrt(MapShare) at which that offset crosses zero. |
| PrimaryFrequency | 2 | 3 | 5 | Initial lattice cycles per normalized map dimension. |
| SecondaryFrequency | 5 | 8 | 12 | Initial lattice cycles for the smaller regional field. |
| PrimaryAmplitude | 18 | 17 | 15 | Primary field weight in base-height units. |
| SecondaryAmplitude | 7 | 7 | 6 | Smaller regional-field weight in base-height units. |

Pangea starts with wider fields and weaker coast conditioning for broad interior
lows/highs. Continents uses intermediate scales and component-area conditioning;
spatial fields distinguish even equally sized masses. Archipelagos uses compact
regions and stronger relative coast conditioning, with a smaller component
offset. All types share the algorithm and provisional interval [1,40]. That
interval leaves numerical headroom for later contributions and imposes no
island-size cap on future tectonic relief. The intervals in the B2 design are
conceptual references, not final landform classes or rigid location quotas.

Clamping is continuous but can produce flat lower/upper shelves. Counts at both
bounds are reported; B3 must assess their morphology rather than silently tune
them in this delivery. These coefficients and their geography are not frozen.
No tectonic force, Mantle adjustment, erosion or Terrain Detail is applied.

### Internal API, memory and verification

The result exposes get-only Geometry, Profile and CellCount, GetBaseHeight(CellId),
GetRegionalFields(CellId), and SampleRegionalFields(u,v) for continuous diagnostic
probes. Heights are private doubles; ocean returns exactly zero. Accessors return
values, never arrays or writable views. Invalid cell/coordinate queries reject.
The factory retains one height array and the existing geometric distance/statistic
object, not copies of upstream publications. Normalized field values are pure
samples recomputed through the same method for diagnostics, avoiding two extra
retained world arrays. No diagnostic buffer is stored in GenerationContext.
Runtime is O(N + E) with fixed six-octave regional sampling per land cell and
O(N) memory. The N doubles plus N integer distances alone occupy 12N bytes;
summaries/histograms add small retained storage and BFS scratch adds allocations.

The existing check project retains all A/B1 groups and adds B2-01 through B2-12
and a shared B2-13/14 real matrix group: 38 executable groups total. B2-01
retains/mutates the constructor's original histogram array; B2-03 checks the
exact first two domain words against the unchanged noise primitive. Controlled
cases verify seam values/derivatives, open poles, exact replay, source ownership,
profile differences, shared normalized sampling across all sizes, finite bounds,
and low interiors below coastal highs. The 27 actual upstream worlds cover all
three WorldTypes/sizes and seeds 0,1,-1, with full double replay and preserved
publication identities/hashes. B2-15 is the permanent regression/build command set.

```powershell
dotnet build .\Evolve.sln --configuration Debug --no-restore
dotnet build .\Evolve.sln --configuration Release --no-restore
dotnet run --project .\tests\worldgen\elevation\Evolve.WorldGeneration.Elevation.Checks.csproj --configuration Release --no-build --no-restore -- --regional-diagnostics .\output\elevation-b2
Start-Process .\output\elevation-b2\index.html
```

The optional B2 flag exports 108 compact CPU PNGs and one relative-link gallery:
coastal distance, primary field, secondary field and base for every world. It
uses existing Grid centers/presentation corners, with fixed scales of 0–0.5
relative coastal distance, -1–1 for each signed field and ocean 0/land 1–40 for
base. No observed maximum/minimum controls the colors. These are diagnostics,
not GPU captures, live Laboratory views, final Elevation or permanent fixtures.

worlds.csv records minima/maxima, population SD, linearly interpolated P05/P25/
P50/P75/P95, Pearson coastal correlation (blank when undefined), both clamp counts,
undirected neighbor/seam differences for all cells and land-only pairs, field
neighbor differences, time, allocated bytes and SHA-256 of all four complete
arrays plus the three prior publications. components.csv records statistics for
each canonical land ID; histograms.csv has unit bins [1,2) through [39,40) and
the endpoint bin {40}. Hashes use exact native bytes on the little-endian host;
the Grid descriptor digest uses its enum name encoded in UTF-8. Diagnostics and
replay are excluded from the timed Create interval, which includes geometry.
Warm-up/timing and memory limits remain ARCH-04's informative observation;
they are not peak memory or definitive performance budgets. See the roadmap
for actual measurements, saturation and observations awaiting B3 evaluation.
