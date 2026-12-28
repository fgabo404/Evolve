# Layer 03: Elevation

**Status:** 00/A/B/C/D/E formally owner-accepted and closed, including E3/FIX01.
F1/F2 are formally owner-accepted. F3 final validation is implemented with four conditional performance deviations, pending review/acceptance.
**Branch:** world-elevation. **Delivery:** v0.0.90 (F3). Accepted progress: 75%.
**Accepted base:** v0.0.89 / 6604f61ddfa62f0c2064e389baadcc18bce2964e.

Elevation preserves Landmass geography: ocean is exactly 0 and land is 1-99.
There is no bathymetry, negative height or independent meter field. Pangea,
Continents and Archipelagos share the same engine; RealEarth stays unavailable.
Regional Continental Base uses double without final quantization. Tectonic
Relief and Mantle Adjustment are consolidated with selected BALANCED profiles.
Terrain Detail selects exact BALANCED after owner approval in E3. Earlier delivery sections preserve historical evidence and statuses;
the E3 section records the current publication/UI; earlier states are historical.

## Files and authority

| File | Current responsibility |
| --- | --- |
| ElevationData.cs | Checked immutable byte candidate/view, metadata and canonical CellId queries. |
| ElevationLayer.cs | Validate actual prerequisites and return one complete selected Elevation candidate; CORE owns publication. |
| ElevationGenerator.cs | Preserve isolated streams; compose selected B/T/M/D in double, finite-check and quantize once into the existing byte contract. |
| generation/ContinentalGeometry.cs | Internal multiorigin coastal distances and immutable statistics over existing Landmass components; no elevation assignment. |
| ElevationProfile.cs | Owner-selected immutable BALANCED defaults for the three implemented WorldTypes. |
| generation/ContinentalBase.cs | Shared BALANCED base, ELVBASE1 and immutable cohort binding; mathematical coefficients/composition unchanged in C1. |
| generation/TectonicGeometry.cs | New per-channel nearest active-edge guidance for morphology; not a replacement Influence/distance field. |
| generation/TectonicRelief.cs | Shared private signed contribution, provisional type widths and ELVTECT1 morphology. |
| TerrainDetailDiagnostics.cs | Immutable shared-cohort detail diagnostics and small experimental variant readers. |
| generation/TerrainDetail.cs / TerrainDetailProfile.cs | Unchanged adaptive kernel with nine approved amplitude/frequency configurations, automatic BALANCED; alternatives internal to historical checks. |
| game/laboratory/ElevationVisualGeometry.cs / TectonicReliefDisplay.cs / TerrainDetailDisplay.cs | Fixed-scale live diagnostics and real double inspector; no generation authority. |
| tests/worldgen/elevation/ | Headless contracts, independent composition oracle, calibration profiles/metrics/reports; synthetic heights and faults are test-only. |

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
review, independent audit and formal acceptance. B2 is accepted; B3 evaluation
does not authorize selecting productive coefficients, WG-03-C or branch merging.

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

The B2 delivery retained all A/B1 groups and added B2-01 through B2-12
and a shared B2-13/14 real matrix group: 38 executable groups at that delivery. B2-01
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

## B3 independent validation and unselected calibration

The three existing ForWorldType profiles remain byte-for-byte unchanged in
selection and coefficients. One internal CreateExperimental profile factory and
an explicit-profile ContinentalBase.Create overload evaluate test-only candidates
through the same generation path. Normal Create still selects ForWorldType.
GetRawBaseHeight recomputes the same composition used before clamping; it retains
the immutable Landmass reference and small component offsets, avoiding an extra
world-sized raw array. It cannot publish a candidate or change context state.

### Independent composition oracle: MINOR-02

ContinentalBaseOracle does not call productive composition, noise sampling,
geometry calculation or seed generation for expected values. An explicit
odd-column offset graph and priority-queue Dijkstra independently reconstruct
coasts/distances, and a direct scan counts canonical component areas. The oracle
reconstructs the two ELVBASE1 words from the documented CORE arithmetic, then
evaluates lattice hashes, three octaves and cubic interpolation using explicit
four-corner bilinear weights instead of the productive nested Lerps. Analytical
centers are separately derived from the actual period/height.

It checks L0, the negative exponential coastal term, area conditioning factored
as amplitude*(sqrt(area/map)-scale)/(sqrt(area/map)+scale), both regional terms,
raw total and manually bounded final height. Absolute tolerances are 4e-13 per
field and 2e-11 normalized height units, allowing conservative double rounding
from different equivalent factorizations and coordinate arithmetic. They are
far below any morphological interval, not geological acceptance thresholds.
Actual replay additionally compares complete double bits without tolerance.

Controlled mutations omit or reverse terms, alter coefficients/scales and remove
or widen clamping. All 13 term/sign/coefficient/scale controls and lower/upper
clamp controls are detected without editing production source. Synthetic exact
endpoints distinguish raw equality from actual clipping. Extreme signed seeds,
singletons, seams, open poles and invalid profiles are checked separately.
MINOR-01's constructor alias regression remains unchanged and passing.

### Experimental design and metrics

ContinentalBaseCalibrationProfiles fixes BASELINE/BALANCED/REGIONAL before the
real evaluation. BASELINE is the accepted productive profile. BALANCED reduces
secondary variation and coastal reduction, and raises Archipelagos' initial
level to reduce artificial lower shelves. REGIONAL reduces initial frequencies
and secondary amplitude to explore wider connected regional structure. Exact
values, rationales and actual comparisons are recorded in the roadmap and
output protocol; these are not new productive defaults or frozen profiles.

Evaluate the 27 training worlds (seeds 0,1,-1) first; reserve the remaining
63 worlds (2,42,12345,-42,2026,long.MinValue,long.MaxValue). Each world supplies one
immutable Grid/Tectonics/Landmass cohort reused by all three alternatives: 90
worlds and 270 evaluations. No held-out coefficient adjustment occurs. Synthetic
arithmetic tests use extreme seeds for correctness only, not geographic tuning.
protocol.json records candidates, criteria and environment before the first
evaluation and is checked unchanged at checkpoints.

The small b2-baseline-lock.json fixture preserves seven complete field/source
digests for each of B2's 27 cases, with its accepted commit provenance. It is a
cryptographic regression lock explicitly needed to preserve B2, not a frozen
experimental profile or regenerated historical buffer. The project copies it
to its output directory; no dependency on an old local output folder exists.

Saturation uses productive raw values, verified against the oracle: raw<1,
raw>40, and raw==1/40 without clipping are distinct. Report counts, percentages,
components, connected regions/largest region, and exact coastline versus
positive-distance interior occurrences. Actual height remains positive/zero
according to Landmass; negative raw diagnostics are not published bathymetry.

Local relief is max-minus-min within a terrestrial path ball of radius
round(0.02*Rows), respectively 2/3/4 steps. Repeated graph min/max propagation is
exact for this ball in O(radius*edges), checked against independent BFS balls.
Low-relief range<=2 is combined with distance and/or height to form exploratory
coastal/interior/plain/high/plateau indicators; no height-only classification is
treated as Landforms. The lower quarter of a local envelope measures relative
low position, not a drainage basin. Connected low-relief regions describe extent.
Coasts, polar boundaries and small components truncate neighborhood support;
small-island flatness can reflect limited support as well as clamping.

The protocol fixes these indicators before held-out evaluation. In particular,
coastal low-relief uses relative distance<=0.02 and height<=10; interior low-relief
uses relative distance>=0.05 and height<=20; preliminary plateau uses height>=25 and local
range<=2. Comparisons prefer reduced saturation/slope tails while reporting
tradeoffs in interior coverage, component diversity and regional continuity.
A positive coastal-correlation/ascending-band proxy is descriptive and cannot
alone prove or exclude a continental dome. No definitive geographic thresholds,
physical distances, automated aesthetic approval or new Landforms are introduced.

### Reproduction and diagnostic interpretation

```powershell
dotnet run --project .\tests\worldgen\elevation\Evolve.WorldGeneration.Elevation.Checks.csproj --configuration Release -- --calibration-controls
dotnet run --project .\tests\worldgen\elevation\Evolve.WorldGeneration.Elevation.Checks.csproj --configuration Release -- --continental-calibration .\output\elevation-b3
Start-Process .\output\elevation-b3\index.html
```

The first command runs only nine B3 controls and explicitly skips earlier suites
and the matrix. The full command retains all previous checks and runs 48 groups,
including 270 evaluations. Default no-argument execution also runs that complete
check set without exporting diagnostics. B3-15 is the separate regression/build
command set in tests/readme.md, with a new empty Mantle report destination.

One standalone gallery filters type, size, exact seed string and alternative
(or all three side by side). Its 1,080 CPU PNG maps share actual Grid geometry:
base [1,40], difference [-10,10], categorical saturation, and local relief [0,10].
Difference/relief colors saturate outside these fixed display ranges; CSV retains
the true values. No observed world extrema control a palette. Reports include
world/component CSVs, unit height histograms, relative distance bands, neighbor/
seam distributions, P01/P05/P25/P50/P75/P95/P99, raw extrema, morphology indicators,
training/reserved summaries, coefficients and hashes. These ignored outputs are
temporary diagnostics, not final publications, fixtures or native GPU captures.

See the roadmap for actual results, the 1,464-cell investigation, recommendations
and limitations. Productive coefficients, final profile selection, acceptance
of B3/B and WG-03-C all remain subject to separate owner decisions.

## B5 selected Continental Base

The owner formally accepted B3/B4 and selected BALANCED for all three supported
WorldTypes. ElevationProfile owns those coefficients; historical catalog BALANCED
delegates to the same objects. Original BASELINE and REGIONAL remain explicit
historical test references and are not live UI options. B2's tests explicitly
request the original profile; neither historical JSON lock is modified.

| Parameter | Pangea | Continents | Archipelagos |
| --- | ---: | ---: | ---: |
| Initial level | 17 | 17 | 15.5 |
| Coastal amplitude / scale | 2.5 / 0.035 | 3.5 / 0.030 | 4.5 / 0.020 |
| Component amplitude / scale | 2.5 / 0.18 | 2.5 / 0.12 | 1.5 / 0.04 |
| Primary / secondary frequency | 2 / 5 | 3 / 8 | 5 / 12 |
| Primary / secondary amplitude | 16 / 5.5 | 15 / 5 | 13 / 4.5 |

The mathematical ContinentalBase source is unchanged: L0 + C + G + R, ELVBASE1,
exactly two seed words, double, original coastal/component geometry, ocean 0 and
provisional land 1-40. Residual Archipelagos saturation is owner-accepted; no new
recalibration or terrain contribution is authorized. This is not final Elevation.

Laboratory's existing VISTA menu exposes Continental Base after manual Grid,
Tectonics and Landmasses generation. The WorldType chooses the profile automatically.
There is no experimental profile dropdown and no live coast/field/clamp/difference
view. Fixed colors and selected-cell G17 composition/raw/final values remain.
The productive immutable diagnostic overload stores only the selected base, with
no second historical comparison array. Explicit historical comparison helpers
remain available for regression. Game never references the test project.

LaboratoryViewport now owns exactly the camera/layout synchronization used by
EvolveWindow; only changed Grid identity triggers new bounds/fit. Tests exercise
this actual controller and native window routing across view/menu transitions.
The [Laboratory guide](../../../../game/laboratory/readme.md#continental-base-selected-profile-wg-03-b5)
describes controls and native input/DPI limitations.

The full Elevation suite adds exact authorized coefficients and productive random/
independent composition checks. Its B3 matrix checks all 90 productive BALANCED
worlds against unchanged historical base hashes, retaining the other 180 candidate
references and all 189 B2 hashes. No numeric reference is regenerated.

```powershell
dotnet run --project .\tests\worldgen\elevation\Evolve.WorldGeneration.Elevation.Checks.csproj --configuration Release
# Only the 270-case historical matrix and 90 productive comparisons:
dotnet run --project .\tests\worldgen\elevation\Evolve.WorldGeneration.Elevation.Checks.csproj --configuration Release -- --laboratory-equivalence
```

B5 and complete B are formally accepted/closed by the owner in the C1 authorization.
The [roadmap](roadmap.md) preserves B3/B4 history, B5 results and observation details.
The transient Laboratory failure remains an owner-accepted residual limitation without an established cause; its original combined
assertion and available logs remain intact. Performance is indicative pending
WG-03-F, and reserved-set temporal traceability remains limited.

## C1 private tectonic relief

C1 is implemented pending review/audit/acceptance. The owner formally closes B,
accepts MINOR-B3-01 as residual and closes MINOR-B4-01. No interactive Laboratory
view is added; C2 Laboratory/calibration and C3 consolidation remain unauthorized.

### Inputs and new guidance

The factory consumes immutable views from one CORE cohort: GenerationRequest,
HexGridData, complete schema-2 TectonicData, LandmassData and the selected BALANCED
ContinentalBase. Motion is consumed through existing published boundary normal/
tangent projections, not recomputed from velocities. Compression/Extension/Shear
are the published maximum-Gaussian diagnostic cm/year fields, not pressure or
summed forces. DistanceToBoundary is existing graph distance to any inter-plate
boundary, including Quiet edges. These semantics are preserved.

The published format does not identify each Gaussian channel's winning source
or provide crust/subduction sides. TectonicGeometry therefore computes new nearest
active-edge orientation/proximity guides, independently for the three channels.
All non-Quiet edges with a positive matching projection can guide that channel;
Mixed/transpressive edges may guide multiple channels. This does not recalculate
Influence amplitudes, general Boundary Distance, motion or classification.

One canonical private edge snapshot and three (edge index, graph distance) arrays
are built by bounded multi-source BFS with real Grid neighbors. Reach is the
published ceil(Radius * Cutoff); there is no polar wrap. Canonical edge order and
seed/neighbor order make ties deterministic. Nearest geometric source is an
orientation approximation, not a claim to recover the unknown maximum-amplitude
source. Symmetric profiles apply to both sides; no invented subduction metadata.

### Exact provisional model

All heights/contributions are double normalized units, not meters. Define
S(x)=x/(x+8), G(d,w)=exp(-(d/w)^2). The fixed speed scale 8 uses the existing
motion/field diagnostic cm/year units; it is a new provisional height-response
policy, not a physical conversion or a world-maximum normalization.

| Width fraction of Grid.Rows | Pangea | Continents | Archipelagos |
| --- | ---: | ---: | ---: |
| Core | 0.012 | 0.010 | 0.008 |
| Foothills / rift shoulders | 0.030 | 0.025 | 0.018 |
| Regional | 0.055 | 0.045 | 0.035 |

Minimum widths are 0.75 / 1.5 / 2 graph steps. They do not activate for the approved
sizes. No landmass area or island-size height cap is used. All three types share
amplitudes: uplift 42, rift depth 10, shoulder 3, secondary shear 2. These coefficients
are initial C1 values, explicitly provisional until authorized C2 calibration.

ELVTECT1 consumes exactly two words. Reuse unchanged PeriodicTectonicNoise at
frequencies 3 and 11, including its three octaves. Normalize actual Grid centers
by exact period/map height. With n the published normal, tangent t=(-n.Y,n.X),
sample the broad field symmetrically at the center and at +/-0.015*Rows*sqrt(3)
world units along t: b=0.5*N3(center)+0.25*(N3(plus)+N3(minus)). Let r=N11(center).
The symmetric sum is invariant to reversing the normal. X is periodic; Y stays
open, including the small tangent sample footprint beyond a pole.

For each channel's active-edge distance d, use d'=d*(1+0.22*b+0.12*r),
L=1+0.20*b+0.10*r. Use the published any-boundary distance D for
P=G(D, regionalWidth). Let c=S(Compression), e=S(Extension), s=S(Shear):

```text
U = 42 * L * P * (0.65*c*G(d',core)
                 + 0.25*sqrt(c)*G(d',foothills)
                 + 0.10*sqrt(sqrt(c))*G(d',regional))
V = 10 * e * L * G(d',core)
F = 3 * sqrt(e) * (d'/foothills)^2 * exp(1-(d'/foothills)^2)
T = 2 * s * r * G(d',foothills)
RawRelief = U at compression guide + (F-V) at extension guide + T at shear guide
AppliedRelief = 0 for ocean; max(RawRelief, 1-ContinentalBase) for land
H provisional = ContinentalBase + AppliedRelief
```

A missing active guide contributes zero. The three compression weights sum to one;
no source projection is added again on top of its published Influence. Rift and
shear use their own projections exactly once, including overlap. Pure shear
cannot generate a major ridge by itself. If all deformation is zero, procedural
noise produces exactly zero relief. Width/amplitude modulation changes morphology
without moving a mountain to an unrelated region. Cores follow connected active
boundary cells, with broader foothills/regional response and optional rift flanks.

The land floor protects the existing land/ocean mask and the base remains unchanged.
Raw relief is retained for inspection in the same array; applied/combined values
are queried without an additional world copy. There is no upper final clamp,
quantization, per-world rescaling or partial ElevationData publication. Actual
M-field amplitudes and these initial coefficients leave space for later processes;
there is no claim that the final relief composition is calibrated.

### Validation, evidence and limits

TectonicReliefChecks calls the actual production kernel and geometry. Controlled
cases cover zero forcing, exact uplift/rift values, mixed-channel additivity,
weak pure-transform deformation, monotonic compression, scale, connected belts,
seam/open poles, copied sources and periodic/axial noise. The 27 real CORE worlds
cover all types/sizes and seeds 0,1,-1, with exact replay, stream isolation,
BALANCED/upstream hashes, coherent input binding and no partial publication.
Legacy schema-1 dynamics and historical BASELINE composition are rejected.
Existing B checks additionally retain all 90 BALANCED, 270 B3 and 189 B2 references.

Diagnostics use fixed Base 1-40, Compression/Extension 0-16 diagnostic cm/year,
Relief -12..45 and Combined 1-85 scales, never world maxima. Ocean heights are zero;
field images show published deformation over ocean too. Region counts at >=5
uplift / <=-1 depression are descriptive. CSV reports positive/negative/zero counts,
raw/applied extrema, provisional quantiles, region counts/largest sizes, distances,
field correlations, seam/interior differences, floor activation, times/allocations
and hashes. A zero correlation is also the reporting convention for zero variance.
None is an invented morphology acceptance threshold.

The initial geometry can still reveal hexagonal facets and continuous bands near
uniformly moving plate joins. Compact support is limited by frozen Influence;
nearest-source ties can change local orientation at junctions. No geological age,
crust asymmetry, erosion or fine terrain is synthesized. Statistical correlation
and connected-band tests do not establish aesthetic or physical realism. These
limits and provisional parameters are for C2 review, not a claim of final calibration.
C1 creates no Laboratory view or GPU/native-input evidence.

```powershell
dotnet run --project .\tests\worldgen\elevation\Evolve.WorldGeneration.Elevation.Checks.csproj --configuration Release -- --tectonic-relief-controls
dotnet run --project .\tests\worldgen\elevation\Evolve.WorldGeneration.Elevation.Checks.csproj --configuration Release -- --tectonic-relief-diagnostics .\output\elevation-c1
```

The first command runs four controlled groups only. The second runs the full suite
and exports five CPU maps for each real world under ignored output/elevation-c1/.
See the [compact roadmap](roadmap.md) for actual results, acceptance and observations.

### Initial C1 measurements

Three seeds per row; single measured Create after the initial warm-up, under
concurrent regression load on .NET 10.0.13 / Windows x64 (SDK 10.0.402). Exact CPU
identification is in the local gallery environment. Managed bytes cover internal
arrays/scratch, not peak retained memory. No threshold or final calibration follows.

| WorldType / size | Mean ms | Mean allocated bytes | Applied relief range | Max provisional height |
| --- | ---: | ---: | --- | ---: |
| Pangea / Small | 21.193 | 924856 | -5.935 .. 30.829 | 52.377 |
| Pangea / Medium | 39.449 | 1933168 | -6.724 .. 31.016 | 54.610 |
| Pangea / Large | 70.389 | 3296160 | -5.561 .. 30.048 | 52.058 |
| Continents / Small | 23.755 | 924768 | -5.159 .. 29.453 | 51.669 |
| Continents / Medium | 37.603 | 1932992 | -6.038 .. 29.561 | 51.742 |
| Continents / Large | 95.622 | 3296248 | -5.528 .. 29.558 | 48.635 |
| Archipelagos / Small | 23.144 | 924856 | -5.677 .. 30.829 | 52.243 |
| Archipelagos / Medium | 75.165 | 1933168 | -6.146 .. 31.791 | 50.151 |
| Archipelagos / Large | 113.534 | 3296160 | -6.296 .. 31.071 | 49.562 |

Across 27 worlds: 518,315 land-cell occurrences; 345,148 positive, 11,519 negative
and 161,648 zero applied contributions. Raw/applied extrema span -6.723955604 to
31.790937302; combined land heights span 1 to 54.609585885. The land floor acts
on 21 occurrences. Compression/positive-relief Pearson correlations span
0.879249 to 0.963465; Extension/depression correlations span 0.113597 to 0.537405.
Overlap, positive shoulders, shear and the floor prevent a one-to-one sign map.
These descriptive findings do not prove realistic cordilleras or calibrated rifts.

## C2 Laboratory calibration

Historical C2 calibration record. C2 is now owner-accepted and its BALANCED relief
profile is selected in C3; see [current consolidation](#c3-selected-balanced-relief).

C1 is formally accepted with observations. C2 exposes private diagnostics through
TectonicReliefDiagnostics; it never enables the incomplete Elevation CORE executor.
The existing selected Continental Base remains bit-identical BALANCED (1-40).
BASELINE is still the default relief profile. BALANCED/ALPINE below are experimental
relief alternatives, unrelated to changing the selected Continental Base.

| Coefficient | BASELINE | BALANCED | ALPINE |
| --- | ---: | ---: | ---: |
| Uplift / rift / shoulder / shear | 42 / 10 / 3 / 2 | 50 / 12 / 4 / 2 | 62 / 14 / 4 / 2.2 |
| Core / foothill / regional weights | .65 / .25 / .10 | .55 / .30 / .15 | .72 / .20 / .08 |
| Width modulation broad / regional | .22 / .12 | .30 / .20 | .30 / .20 |
| Longitudinal broad / regional | .20 / .10 | .25 / .20 | .30 / .20 |
| Crest variation | 0 | .45 | .65 |
| Core / foothill / regional width multipliers | 1 / 1 / 1 | 1.10 / 1.15 / 1.10 | .90 / 1.10 / .90 |

Multipliers apply to the C1 WorldType-relative widths documented above; minimum
widths .75 / 1.5 / 2 cells remain. The exact double values are serialized in
tests/worldgen/elevation/c2-calibration-protocol.json. All variants share strengths
x/(x+8), published fields, nearest active guides, frequencies 3/11, two ELVTECT1
words, land floor and exact ocean zero. Only the core uplift gains the factor
1 + CrestVariation*(.6*regional + .4*broad). BASELINE uses factor 1 and preserves
C1 bits. No island-size height cap, world maximum normalization or quantization.
BALANCED spreads foothills/regional uplift; ALPINE emphasizes narrower cores.
These are trial intentions, not geological or aesthetic acceptance.

Public immutable diagnostics expose WithVariant, GetHeights and GetSample over
the same request, Base and input references. One baseline and one selected raw
array are retained with shared geometry. Only selected-cell inspection recomputes
individual terms. Profile changes cannot consume a CORE stream, execute an upstream
layer or publish results. Rebuild/configuration changes invalidate private views.

The independent C2 oracle uses a manually constructed offset graph and priority
shortest paths, reconstructs all Gaussian maxima including Quiet-source projections,
implements independent lattice interpolation and separately factors relief arithmetic.
It models the accepted Vector2 float rounding explicitly before double sampling.
The golden C1 lock was extracted from the original C1 CSV before engine changes.
Controlled crossings, oblique boundaries, equal ties, unequal sources and seam
edges are checked in all sizes. Mutations alter actual pipeline seed, channel,
width, guide distance and rift sign; separate composition/floor controls apply.
No production kernel supplies oracle expectations.

Metrics are descriptive: land-height quantiles, signs, floor, >99 counts, a fixed
provisional >=40 connected-region threshold, compression/boundary association,
normal-relative neighbor variation, seam changes, channel sums and timings.
The >=40 diagnostic is not a Landforms classifier. Sources CSV separates each
channel counterfactual from neighboring-normal changes. Weighted provenance is
reconstructed only in tests, with no expensive productive source arrays.

Local evidence uses common relief +/-60, difference +/-30 and provisional 0-99
colors. Numeric values above 99 remain unchanged; only the display saturates.
Native alignment overlays thin actual boundaries: orange convergent, cyan divergent,
yellow transform, violet mixed, gray quiet. Existing Grid and selection remain.
The [roadmap](https://github.com/fgabo404/Evolve/blob/6aa1616b4b470728e7386464f25ffac2e5eaa5fe/engine/worldgen/layers/elevation/roadmap.md#c2-implementation-and-review-boundary) provides commands,
actual execution results and observation dispositions. No final profile is selected.

### C2 measured comparison

The 27 training cohorts (81 evaluations) preceded registration at
2026-12-17T21:01:57.6435916Z; the reserved run began at 21:02:00.5546145Z.
Its 63 cohorts add 189 evaluations, with unchanged candidate coefficients.
Each cohort shares actual upstream publications. These are developer records,
not an independent authentication of first exposure to the reserved seeds.

| Metric, 90 worlds per profile | BASELINE | BALANCED | ALPINE |
| --- | ---: | ---: | ---: |
| Provisional land range | 1..56.488 | 1..67.856 | 1..81.690 |
| Unweighted mean of world land means | 19.897 | 21.501 | 20.946 |
| Floor-affected land-cell occurrences | 108 | 177 | 376 |
| Values >99 | 0 | 0 | 0 |
| Connected >=40 cells, all worlds | 32,887 | 86,796 | 91,645 |
| Connected >=40 components, all worlds | 1,416 | 1,940 | 2,159 |
| Largest >=40 region in one world | 767 | 2,452 | 2,257 |
| Mean world longitudinal neighbor delta | 1.595 | 1.933 | 2.214 |
| Mean world transverse neighbor delta | 2.209 | 2.695 | 3.085 |
| Recomposition elapsed range, ms | 11.772..182.767 | 12.241..142.555 | 12.953..273.169 |
| Current-thread managed bytes | 160,136..640,424 | 160,136..648,224 | 160,136..640,424 |

Counts are cell occurrences across overlapping seeded worlds, not unique global
cells. Region size and count are joint evidence; more fragments do not prove better
mountains. Normal-relative deltas use absolute dot-product .7071 as a diagnostic
split. Largest seam deltas are 18.773 / 25.355 / 40.275 respectively; real tectonic
transitions can occur at the seam, so equality of seam neighbors is not required.
Canonical periodic IDs, shared fields and noise periodicity are checked separately.

Recomposition times exclude the initial BASELINE/guide construction, upstream CORE,
independent oracle, inspection, metrics and PNG encoding. One measured call follows
initial baseline work; this is not a repeated, isolated benchmark. Native/regression
CPU contention and tiered JIT affect timings and small allocation outliers.
Environment: Windows 10.0.26300 x64 (Intel Core i7-12650H, 16 logical processors), .NET 10.0.13 / SDK 10.0.402; full CPU/environment
is recorded beside the local evidence. No peak retained/GPU memory claim is made.

MINOR-C1-01: nearest versus weighted dominant edge differs on 352,160/1,129,660
active land compression occurrences (31.17%), 330,222/1,094,165 extension (30.18%)
and 466,538/1,196,852 shear (38.98%). No active field lacks a nearest guide in this
matrix. On differing edge identities, the per-channel weighted-guide counterfactual changes raw relief by at most
20.679 / 7.840 / .288 units. This can be significant locally; dominant provenance
is not automatically a superior relief model because Influence already contains
its Gaussian attenuation. The test-only alternative isolates guide identity and
distance without altering amplitude/noise seeds. Production keeps C1's proximity
approximation and no costly provenance reconstruction; morphology and any local
replacement remain explicit architectural review topics. This is an evaluated
limitation, not a claim that source identity is exact or the observation accepted.

MINOR-C1-02: isolate only one channel's normal at a neighboring guide transition,
keeping the cell, fields, guide distance, seed and widths fixed. Maximum raw changes
are .037699 compression, .008350 extension and .000405 shear in BASELINE. Controlled
crossings/obliques/ties/unequal strengths/seam tests cover three resolutions and
3,510 orientation-transition incidences. Axial reversal is exact. These measurements
do not justify productive smoothing here and do not prove every possible junction
artifact absent. MINOR-C1-03 is technically addressed by the independent graph,
noise/term/composition oracle and 5/5 pipeline plus 5/5 composition fault classes;
independent audit still decides its closure.

Preliminary recommendation: BALANCED is the gentler transition candidate, with
broader connected elevated regions and less extreme gradient than ALPINE. ALPINE
is useful for the requested stronger cores. This is not final visual selection;
That was the C2 recommendation; the owner subsequently selected BALANCED in C3.

## C3 selected BALANCED relief

The owner accepts C2 and selects its exact BALANCED relief for Pangea, Continents
and Archipelagos. The C2 protocol was verified against accepted source before
changing productive selection; the original training CSV digest also matched.
Before that change, c2-relief-lock.json froze all 270 C2 raw/applied/provisional
hash triplets, including 90 BALANCED cohorts. Their CSV provenance is recorded,
without regenerating references from the newly selected implementation.

SelectedForWorldType selects ForVariant(type, Balanced); ForWorldType retains
historical C1 widths independently. The unchanged coefficient table above remains
authoritative: amplitudes 50/12/4/2, weights .55/.30/.15, width modulation .30/.20,
longitudinal .25/.20, crest .45, and width multipliers 1.10/1.15/1.10. Original
minimum widths, published fields, two ELVTECT1 words, double arithmetic, land floor
and exact ocean zero are unchanged. Continental Base remains the separate selected
BALANCED model; no height cap is imposed by island size.

Public TectonicReliefDiagnostics.Create now constructs one selected BALANCED result.
There is no retained or calculated BASELINE in normal Laboratory. GetSample retains
all actual terms but removes the obsolete delta; GetHeights returns applied/provisional
values only. Internal variant selection exists solely for historical headless regression.
BASELINE and ALPINE stay locked independently of productive selection. No partial
Elevation is published and no downstream contribution is implemented.

MINOR-C1-02 and MINOR-C1-03 are formally closed per owner C3 authorization and the
independent opinion; their controlled orientation tests, independent graph/noise/
terms/composition oracle and deliberate mutation checks remain. MINOR-C1-01 uses
independent BALANCED counterfactuals at every active land target in all 90 cohorts,
including equal boundary identities with different dominant-source distances.
Sources CSV separates edge/distance mismatch, raw signed/absolute quantiles and
RMS, seam columns and neighboring-normal-transition targets. The combined applied
counterfactual supplies per-LandmassId counts and connected affected regions.
The >1-unit difference and >=40-height regions are descriptive diagnostics, not
acceptance thresholds or a definitive Landforms classification. Junction diagnostics
mean transitions between axial normals of neighboring compression guides, including
curved boundaries; they are not assertions of physical multi-plate triple junctions.

A weighted guide is a counterfactual, not ground truth: the unchanged published
amplitude already includes Gaussian attenuation. No source reconstruction enters
the productive engine, and no coefficient or morphology is changed to fit the
counterfactual. Test-only maps compare selected/weighted height on 0-99 and their
applied difference on +/-30. Remaining numeric/visual evidence follows after execution.

### C3 BALANCED residual evaluation

All 90 productive worlds match the frozen C2 raw/applied/provisional hashes bit
for bit. All 270 historical C2 profile triplets are checked, including the 90
BASELINE and ALPINE references. The original C1 lock and 189 B2 / 270 B3 references
are unchanged. Across 1,736,235 land-cell occurrences, selected height spans
1..67.8559546612; the land floor acts on 177 occurrences and none exceeds 99.

| Channel | Active land targets | Different edge | Different distance | Raw max abs delta | Pooled raw RMS | Per-world abs p95 range | Per-world abs p99 range |
| --- | ---: | ---: | ---: | ---: | ---: | --- | --- |
| Compression | 1,129,660 | 352,160 | 142,947 | 26.061019 | 1.550436 | .013487..6.360513 | 3.548373..14.755854 |
| Extension | 1,094,165 | 330,222 | 142,178 | 9.976022 | .651849 | .000717..2.833099 | 1.679500..6.025172 |
| Shear | 1,196,852 | 466,538 | 138,606 | .264748 | .008469 | .000059.. .031252 | .016067.. .085719 |

Quantile ranges are minima/maxima of the 90 separate world quantiles, not global
quantiles. RMS pools squared effects weighted by active-target count. Edge and
distance discrepancy counts overlap; they must not be added as distinct targets.
Different-edge frequencies are 31.17%, 30.18%, 38.98% respectively. The per-channel
counterfactual holds every other channel, field, seed, Base and coefficient fixed;
it measures raw contribution. The combined counterfactual changes all three guide
sources/distances simultaneously, composes the same Base and applies the same floor.
It does not alter published Influence or any geographic classification.

Combined applied differences >1 affect 145,595 land-cell occurrences (8.3857%),
in 20,148 connected affected regions, across 663 of 1,345 Landmass components.
Largest connected affected regions are 355 cells in Pangea, 223 in Continents and
237 in Archipelagos. By WorldType: 37,156/611,665, 38,787/610,188 and 69,652/514,382
land-cell occurrences exceed that descriptive difference. The worst combined
applied difference is 23.186282 units, at a neighboring-guide orientation transition.
216,872 land targets are marked as such transitions; these include curves and do
not necessarily denote geological triple junctions.

At the two seam columns, channel edge-or-distance mismatch counts are 1,491 / 2,079 /
2,508. Maximum selected versus weighted land-neighbor seam deltas are 17.854790 /
17.880913 for Pangea, 21.154565 / 21.195522 for Continents, and 25.354924 / 25.431532
for Archipelagos. These are real adjacent-cell contrasts, not equality requirements.
The unchanged independent graph/noise and periodic-source tests check cylindrical
identity separately. Neither poles nor source propagation acquire vertical wrap.

Using the descriptive provisional >=40 regions, the counterfactual reduces elevated
cells from 86,796 to 79,063 while increasing components from 1,940 to 2,865. The
unweighted mean of the 90 land-neighbor mean contrasts rises from 1.639774 to
1.657196. Nine representative selected/weighted/difference maps show changes along
existing bands and junctions, rather than a demonstrated cure of an artificial
seam or a consistently better connected range system. More components are not
proof of better morphology. Pointwise changes can be significant, so source identity
must continue to be described as approximate. No new defect was established that
justifies altering the owner-selected BALANCED profile.

Proposed MINOR-C1-01 resolution: preserve nearest active guides, expose the measured
residual as a documented model limitation, and submit the quantitative/visual
comparison for independent review. Do not claim exact Influence provenance,
physical geological realism or automatic observation closure. Do not add costly
weighted-source reconstruction or retune BALANCED. MINOR-C1-02/03 remain formally
closed with all permanent controls intact.

Selected fresh-geometry Create measured 18.5080..248.9864 ms and 918,104..3,311,168 managed
bytes. It includes guidance/output construction over an existing Base, excluding
upstream generation, oracle/counterfactual analysis, inspection, PNGs and peak
retained memory. Timings were taken once per cohort under concurrent regression/
native load, after preceding cohort initialization; not an isolated benchmark or
an F performance budget. C2 recomposition reused existing geometry, so its timings
are not directly comparable. Environment: .NET 10.0.13 / SDK 10.0.402, Windows
10.0.26300 x64, Intel Core i7-12650H (16 logical processors).

Local output/elevation-c3/ contains worlds.csv (90 rows), sources.csv (270 rows),
landmass-components.csv (1,345 rows), summary.json, environment.json, 27 fixed-scale
counterfactual PNGs, native Laboratory captures and one index.html. CPU maps and
native captures are explicitly distinguished; none of the images is tracked.
The [compact roadmap](roadmap.md) records final suite/build results and reproduction.


## D1 Mantle Adjustment

The owner formally accepts C3, closes WG-03-C, and accepts MINOR-C1-01 as a
residual limitation. MINOR-C1-02 and MINOR-C1-03 remain closed. D1 was formally accepted with observations in the D2 authorization.

MantleAdjustment reads the same immutable schema-2 TectonicData and exact
request, Grid and Landmass references bound to the selected Tectonic Relief.
It computes a value-type sample on demand and stores no per-cell buffer. CORE
still owns publication and invalidation. The contract encodes SignedVertical
as a finite dimensionless float with an ideal bound of 12 (six edges times a
potential difference of at most two). The codec permits an outward-rounded
float endpoint of BitIncrement(12). D1 widens to double and uses the fixed
transform s = clamp(SignedVertical / 12, -1, 1). The clamp handles only that
outward rounding within valid input. Potential and horizontal flow are not terms.

| WorldType | Subsidence amplitude | Uplift amplitude |
| --- | ---: | ---: |
| Pangea | 8 | 12 |
| Continents | 7 | 10 |
| Archipelagos | 5 | 8 |

For land, previous = B + T follows the exact C3 composition. Raw adjustment
is amplitude times s, using the subsidence amplitude for negative s. Applied
adjustment is max(raw, 1 - previous), and provisional height is previous + applied.
Ocean raw, applied and height are exactly zero. These are initial BALANCED
parameters. D1 uses zero PRNG words and leaves ELVMANT1 reserved. Values retain
double precision, including provisional heights above 99. There is no added noise
or spatial filtering. Existing periodic geography and open poles come directly
from the input fields. Laboratory retains B + T; the first live Mantle view
belongs to D2. Elevation publication remains unavailable.

The 27-world matrix uses all three types and sizes and seeds 0, 1, -1. The
independent scalar oracle checks every cell and repeat evaluation, with controls
for wrong sign, amplitude, profile, floor and ocean behavior. Existing C3 checks
continue to verify the earlier numerical references and publication identities.
The optional export writes per-world CSV statistics, connected sign regions,
seam and neighbor deltas, height/relief comparisons and six fixed-scale CPU maps
per world (signed field, raw, applied, previous, provisional and difference).
Signed field statistics cover all cells; adjustment and height distributions
cover land. On maps the ocean is blue, signed scales are fixed at +/-12 and heights
use 0-99. See the [roadmap](roadmap.md#d1-validation) for commands and results.


## D2 Mantle calibration

The engine's existing SignedVertical transform and land floor remain. The shared
response computes base = s * amplitude, scaled = base * gain, and raw = scaled
clamped to the world's signed amplitude limits. The floor then produces applied
and provisional height. Gains are BASELINE 1, BALANCED 8 and DYNAMIC 16. The
down/up amplitudes and raw limits remain 8/12 for Pangea, 7/10 for Continents and
5/8 for Archipelagos. The actual variants use only those immutable profiles.
Validation also rejects non-finite, negative and out-of-envelope amplitudes and
unsupported gains. No random stream is opened. Heights remain double.

The D1 lock records the exact float SignedVertical array and double normalized,
previous, raw, applied and provisional arrays, plus the Grid descriptor identity
and hashes of packed Tectonics and Landmass. It was captured using the accepted
D1 engine before the kernel change. The D2 matrix checks all nine digests per
world, using little-endian array bytes for scalar fields. Candidate responses
are separately checked with the scalar oracle. Both test phases reuse every
publication in a cohort. The full suite additionally verifies historical relief
and Base references and unavailable Elevation publication.

Exports include signed fields, adjustment stages, fixed-scale maps and prior/new
height distributions. Connected diagnostics use cylindrical adjacency and open
poles. The high-region threshold is height 40; near/far boundary bands are at
most 2 and at least 8 cells from a real boundary. These are descriptive
thresholds. Integer retention compares rounding the two heights independently to
nearest integer, with midpoint ties away from zero. The ratio of mean absolute
integer changes to mean absolute applied adjustment is an aggregate indicator
and can exceed one due to rounding. The floor sensitivity uses truncation toward
the smaller integer on both heights. No integer value enters production.

Laboratory continues to use the shared Base and Relief. It creates small
immutable Mantle readers on demand for coloring or inspecting a cell. See the
[roadmap](roadmap.md#d2-validation) for the phase commands and evidence.

### D2 measured comparison

The training split passed 81/81 and the reserved split 189/189. All 90 BASELINE
cohorts match D1 bit for bit. The decision to retain gains 1/8/16 was registered
at 2026-12-25T00:37:45.3064780+00:00, after training showed distinct contrasts and no amplitude
clipping. Training metrics SHA-256: 1F404E048F2A7C30D0089E79E1856D74EBF038E2251CD1F6D700A33D5EA63823.
The experimental gains were unchanged during reserved evaluation.

| Profile | Applied range | Mean absolute adjustment | Hypothetical integer change | Raw limit cells | Land floor cells | Height >=40 cells / regions |
| --- | --- | ---: | ---: | ---: | ---: | ---: |
| BASELINE | -0.595 to 0.835 | 0.0327 | 2.68% | 0 | 24 | 86768 / 1921 |
| BALANCED | -4.758 to 6.679 | 0.2619 | 19.82% | 0 | 37 | 86537 / 1843 |
| DYNAMIC | -8.000 to 12.000 | 0.5238 | 31.91% | 9 | 41 | 86734 / 1905 |

The 90 cohorts have 1,736,235 land-cell occurrences per profile. The B+T
reference has 86,796 cells at height >=40 across 1,940 connected regions.
The largest such region has 2,452 cells in the reference, 2,453 in BASELINE,
2,442 in BALANCED and 2,480 in DYNAMIC. On land with published compression
>=4, average tectonic relief is 22.240 and mean absolute Mantle adjustment is
0.039 / 0.313 / 0.626. Sharp local effects remain possible. The mean
land-neighbor height contrast goes from 1.640 without Mantle to 1.634 / 1.647 /
1.754. No sample exceeds 99. The data support continued tectonic prominence
on the sampled compression bands without proving geological realism.

Mean absolute applied differences across land neighbors are .039 / .312 / .624,
across seam neighbors .035 / .279 / .558 and in the three rows nearest either
pole .025 / .202 / .404. Near-boundary adjustment means are .049 / .395 / .790
versus .005 / .041 / .082 far from boundaries. Shares at one unit or above are
0% / 3.75% / 13.94%; at two units 0% / .43% / 3.75%; at five units 0% / .002% /
.159%. Largest one-unit connected regions have 0 / 130 / 1,072 cells.

| Profile | Size | Mean absolute applied | Mean p05 / p95 | Share abs(applied) >=1 | Integer change |
| --- | --- | ---: | ---: | ---: | ---: |
| BASELINE | Small | 0.0485 | -0.108 / 0.162 | 0.00% | 4.80% |
| BASELINE | Medium | 0.0293 | -0.068 / 0.102 | 0.00% | 2.93% |
| BASELINE | Large | 0.0204 | -0.050 / 0.076 | 0.00% | 2.01% |
| BALANCED | Small | 0.3880 | -0.861 / 1.296 | 11.37% | 32.18% |
| BALANCED | Medium | 0.2345 | -0.544 / 0.818 | 4.14% | 21.72% |
| BALANCED | Large | 0.1632 | -0.402 / 0.605 | 1.64% | 15.66% |
| DYNAMIC | Small | 0.7759 | -1.722 / 2.592 | 26.84% | 46.20% |
| DYNAMIC | Medium | 0.4691 | -1.088 / 1.635 | 15.29% | 34.81% |
| DYNAMIC | Large | 0.3264 | -0.804 / 1.211 | 9.96% | 26.71% |

Mean per-world magnitudes, quantiles and affected area decrease as resolution
increases across this cohort. These are comparisons of separately generated
worlds using equal seed labels. They do not isolate a causal resolution effect.
No compensation or normalization by resolution is added.

Hypothetical nearest-integer change counts (up/down) are 27,978/18,571,
199,294/144,751 and 305,339/248,631. The largest connected retained changes are
11, 1,769 and 5,703 cells. Mean absolute integer changes are .0327 / .2618 /
.5235 units, about 99.8% / 100.0% / 100.0% of the corresponding average
absolute adjustment. This ratio describes aggregate magnitude. The changed-cell
shares with floor instead of nearest are 2.68% / 19.81% / 31.90%.

For initial owner review, assess BALANCED in Pangea and Archipelagos because it
shows distinct adjustment with smaller changes in local contrast. Compare
BALANCED and DYNAMIC in Continents, especially Large where BALANCED is more
subtle. In Continents the profiles change integer heights in 17.31% and 27.78%
of land, respectively. Archipelagos warrant care with DYNAMIC (38.92% integer
changes), and Pangea holds the most extreme observed applied effects. These
are review suggestions. Final selection is reserved for the owner.

Sampling took 0.2259 to 19.4912 ms per cohort/profile, excluding upstream work,
the destination array, oracle, metrics and exports. Current-thread allocation
was 88 to 24,712 bytes, including first-use overhead. Single measurements ran
under concurrent load. There are no peak-memory or final performance claims.

Local evidence includes all 270 world/profile rows, 2,160 field-distribution
rows, result stratification by type and size, 162 fixed-scale CPU maps for
representative seed 0, and separate native OpenGL captures. The local outputs
and phase registration record are under output/elevation-d2. The fixed scales
are +/-1 for the original field, +/-12 for contributions/differences and 0-99
for height. The hypothetical integer-delta maps use +/-12. Physical DPI,
manual input and owner visual acceptance remain separate from programmatic
window-route verification.


## D3 selected Mantle adjustment

The owner selects exact D2 BALANCED for all supported types. Gain is 8 and
amplitudes remain 8/12, 7/10 and 5/8. The shared response, fixed divisor, limits,
double composition, ocean zero and zero PRNG consumption are the D2 formula.
The normal factory chooses BALANCED. Historical profiles are accessible only in
internal regression paths. Laboratory retains all six views with B+T+M in
Provisional Elevation, while Tectonic Alignment retains B+T. Obsolete comparison
and profile controls are removed. The immutable reader computes cells on demand.

The D3 little-endian reference lock includes original input, normalized field,
B+T, base/scaled/raw/applied contributions and final provisional heights for
all 90 worlds and all three historical variants. Earlier native-byte locks
are preserved. The [roadmap](roadmap.md#d3-consolidation-and-observations)
records capture provenance, validation and the open camera observation.

## E1 Adaptive Multiscale Terrain Detail

E1 adds internal TerrainDetail and TerrainDetailProfile under generation/.
The owner accepts D3, closes D and accepts MINOR-B3-01 again as a residual
limitation with unknown cause and mandatory reopening on recurrence. Accepted
progress is 5/8 (62.5%). E1 coefficients remain provisional until E2 selection.
No public Terrain Detail factory, Laboratory view, selector or ElevationData
publication is introduced; Provisional Elevation still displays B+T+M.

### Provisional profiles and spatial units

| Type | Regional / intermediate / local amplitudes | Fundamental frequencies | Fundamental wavelengths, Small (Grid radius units) |
| --- | --- | --- | --- |
| Pangea | 5 / 3 / 1 | 2 / 4 / 8 | 150 / 75 / 37.5 |
| Continents | 4.5 / 3.5 / 1.5 | 2 / 5 / 9 | 150 / 60 / 33.333333 |
| Archipelagos | 3.5 / 4 / 1.5 | 3 / 6 / 10 | 100 / 50 / 30 |

Let W=FlatHexGeometry.PeriodWidth(Columns)=1.5*Columns. Approved Grid centers
are the existing float Vector2 values, widened to double; all subsequent
coordinates, noise, responses and composition use double. Normalize both axes
by W: u=X/W, v=Y/W. This preserves isotropic wavelengths rather than stretching
noise to a normalized rectangular aspect. X is reduced modulo one; Y stays open.
Frequency f means f fundamental cycles per horizontal period; wavelength is
W/f radius units. Medium wavelengths are Small times 1.5, Large times 2.
These are geometric units, not physical kilometers. Frequencies do not depend
on observed world distributions, component areas or height statistics.

Reuse PeriodicTectonicNoise.Sample unchanged. Each scale has three cubic
interpolated lattice octaves f/2f/4f with weights 1, 1/2, 1/4 divided by 1.75.
Each field lies in [-1,1]. Independent seeds and distinct fundamentals provide
three scales; their octave bands overlap rather than forming an orthogonal
spectral decomposition. The shortest supported wavelength is 7.5 radius units
(Archipelagos Small), more than four nearest-center spacings of sqrt(3). Thus
no octave is single-cell white noise or above the sampling Nyquist limit.
Regional structure is widest in Pangea; Archipelagos uses shorter wavelengths
and a larger relative intermediate amplitude. No per-resolution compensation
is inferred from the prior observed resolution sensitivity.

### Domains, cohort and storage

TerrainDetail obtains the existing ELVDETL1 stream and consumes exactly three
NextUInt64 words in Regional, Intermediate, Local order. Only those three seeds
are retained. No random stream survives construction or is used when sampling.
Earlier domains and original publications are never advanced or mutated.
Construction checks exact request/Grid/Tectonics/Landmass identity through the
existing selected Relief check, exact Base instance and exact selected Mantle
Relief reference (gain 8). Two internal identity predicates expose no mutators
and change no previous contribution values. RealEarth is unavailable.

There are no new production world-sized arrays or preparation buffers. The
reader retains immutable prior readers, ContinentalGeometry and its small
profile/seed tuple. Each sample reads Hprev=B+T+M on demand. Land roughness
uses up to six valid terrestrial neighbors, ignores ocean height zero and
missing polar neighbors, and samples no Terrain Detail output. Scaled RMS of
neighbor-minus-center differences avoids intermediate square overflow. Isolated
land cells have roughness zero. Full sampling may reevaluate prior heights up
to eight times (center composition plus center/neighbors for RMS). Performance
reports distinguish this from exclusive noise/adaptation cost. Nothing changes
CORE execution, ownership, progress, invalidation or atomic publication.

### Continuous response and composition

S(x,a,b)=t*t*(3-2*t), t=clamp((x-a)/(b-a),0,1). Define
h=S(Hprev,8,40), r=S(RMS,.25,4), t=1-12/(12+abs(T_applied)),
c=.35+.65*S(coastalDistance,0,.025*Rows). Coastal distance is the existing
ContinentalGeometry terrestrial graph distance, with coastal land at zero.
The 8/40, .25/4, 12 and 2.5%-Rows widths are provisional continuous response
scales, not Landforms categories or physical slope/elevation thresholds.

Regional factor=.20+.35*h+.25*r+.20*t.
Intermediate factor=.10+.15*h+.50*r+.25*t.
Local factor=.05+.05*h+.65*r+.25*t.

Effective amplitude per scale = nominal amplitude * that factor * c. All
factors are continuous and bounded by one. A smooth high plateau has regional
factor .55 and local factor .10 without tectonic forcing, whereas a rough
mountain approaches one for each. Height alone therefore cannot force maximum
local irregularity. Coastal moderation has a nonzero .35 floor and applies
only to the new contribution: it cannot remove B/T/M mountains on coasts or
small islands and imposes no mountain-height cap based on component area.

Dregional=Nregional*AregionalEffective; likewise intermediate and local.
Draw=Dregional+Dintermediate+Dlocal. Dapplied=max(Draw,1-Hprev).
Hprovisional=Hprev+Dapplied. Ocean contributions and height are exactly zero;
ocean field diagnostics are skipped (zero, with coast sentinel -1). The sum
of nominal amplitudes bounds both absolute raw and applied detail: 9, 9.5, 9
for Pangea/Continents/Archipelagos respectively. Each individual contribution
is bounded by its effective amplitude. There is no world normalization, extra
noise, smoothing, erosion, productive rounding or final upper height clamp.
Heights above 99 are counted; only diagnostic display palettes saturate.

Nearest-boundary guide normals were evaluated as an orientation source. They
have discrete ownership changes, not a continuous orientation field. E1 uses
coherent isotropic fields and tectonic amplitude adaptation; smooth oriented
secondary ridges would require a separately validated interpolation policy.
No new orientation infrastructure, boundary calculation or frozen geometry
change is introduced. Explicit ridge-direction refinement is an E2 limitation.

### Verification and reproduction

TerrainDetailOracle independently selects coefficients/frequencies, derives
three SplitMix words, reuses the preexisting test-only bilinear lattice oracle,
computes land-only neighbor RMS and reconstructs every response/composition
term. It never calls the productive adaptation or noise method. Scalar
comparisons use a 3e-11 tolerance for differently factored floating expressions;
same-code replay and reverse-order sampling require exact record equality.
Checks cover synthetic plains, plateaus, mountains, slopes, depressions,
coasts, singletons, narrow strips, seam-connected components and polar caps.
Deliberate scale/frequency/amplitude/omission/sign/adaptation/roughness/period
and floor faults must be exposed; incompatible input references are rejected.

The real cohort is 27 worlds: three types, all three sizes and seeds 0/1/-1,
1,305,000 cells. Each world uses the same three immutable prior publications
for all comparisons and verifies their identity and content afterwards. B/T/M
values, context progress and absence of any Elevation publication are checked.

```powershell
dotnet build .\Evolve.sln -c Release
dotnet run --project .\tests\worldgen\elevation\Evolve.WorldGeneration.Elevation.Checks.csproj -c Release --no-build -- --terrain-detail .\output\elevation-e1-replay
# E1-only iteration; this excludes historical regression suites:
dotnet run --project .\tests\worldgen\elevation\Evolve.WorldGeneration.Elevation.Checks.csproj -c Release --no-build -- --terrain-detail-only .\output\elevation-e1-focused
```

Output contains nine fixed-scale CPU maps per world (243 total), one HTML
gallery, per-world/distribution/context/performance CSVs and local aggregate,
inventory and reproduction evidence. scales.csv records cross-field correlation
and neighbor contrast; contexts.csv records before/after mean and maximum
contrast as well as RMS by diagnostic context. These are CPU diagnostics, not native
Laboratory captures. Blue ocean differs from neutral land. Scales are fixed
across types/sizes/seeds: heights 0-99, regional +/-5, intermediate +/-4, local
+/-1.5, roughness 0-10, morphology/coast 0-1, applied detail +/-9.5. Raw CSVs
retain unsaturated doubles. Context and region thresholds are descriptive
only: they introduce no production terrain classification.

Benchmarks prepare delegates, coordinates and checksums outside measured loops.
They warm up to 4,096 calls then record three complete batches for creation,
three noise primitives, previous BTM, roughness including previous-height
reevaluation, pure adaptation with prepared land inputs and full sampling.
Per-thread allocation counters exclude logging and harness delegate creation.
Diagnostic coordinate/post-roughness preparation is separately timed; no
production preparation array exists. Samples, reference arrays, maps and
component traversals are disposable test-only scratch, excluded from normal
reader memory. Calls include delegate overhead; they are warm measurements
in an initially concurrent run and a final focused run after the other suites
finished. Neither run isolates OS activity, CPU affinity or JIT tier evolution;
these are not cold-start timings or final budgets.
Final performance and classification policies remain in F.


## E2 Terrain Detail calibration and Laboratory

Historical delivery record; owner acceptance and the selected E3 integration below supersede pending-selection statements.

The owner formally accepts E1 in the E2 authorization. E2, v0.0.85, is implemented
and awaits architectural review, independent audit, visual selection and owner
acceptance. Accepted main progress remains 62.5%. Baseline remains automatic;
E3 and G have not started. No ElevationData is published and progress remains
owned by CORE, with the first three real stages available.

### Exact configurations and shared execution

| WorldType | Variant | Amplitudes R/I/L | Frequencies R/I/L |
| --- | --- | --- | --- |
| Pangea | Baseline | 5 / 3 / 1 | 2 / 4 / 8 |
| Pangea | Balanced | 4 / 3.5 / 1.5 | 2 / 5 / 9 |
| Pangea | Rugged | 3 / 3.5 / 2.5 | 2 / 6 / 10 |
| Continents | Baseline | 4.5 / 3.5 / 1.5 | 2 / 5 / 9 |
| Continents | Balanced | 3.5 / 4 / 2 | 2 / 6 / 10 |
| Continents | Rugged | 2.5 / 4 / 3 | 3 / 7 / 10 |
| Archipelagos | Baseline | 3.5 / 4 / 1.5 | 3 / 6 / 10 |
| Archipelagos | Balanced | 3 / 4 / 2 | 3 / 7 / 10 |
| Archipelagos | Rugged | 2 / 4 / 3 | 4 / 8 / 10 |

The immutable table changes only amplitudes and fundamental frequencies. Totals
remain 9 / 9.5 / 9 and maximum fundamental frequency 10. ELVDETL1, three original
seeds, cubic adaptation, coastal moderation, land-neighbor RMS, double precision,
land floor 1, ocean 0 and PeriodicTectonicNoise f/2f/4f remain unchanged. The
maximum internal nominal frequency is 40. No world normalization, productive
anisotropy, quantization, upper saturation or resolution compensation is added.

TerrainDetailDiagnostics exposes readonly samples and selected small readers over
the existing cohort. Initial construction derives the original three seed words;
WithVariant shares them and draws no new words. Sampling draws none. Difference
sampling reuses prior height/RMS/coast and any matching-frequency fields. There
is no persistent per-world H_previous/sample cache. Rendering uses the existing
mesh and one color buffer. Old views do not recolor when the experimental detail
profile changes; dependent views and selected-cell text alone are invalidated.

### Preselection lock and registration

The permanent tests/worldgen/elevation/e1-terrain-lock.csv contains 90 original
E1 rows captured from e94b1aacb81c24771ff01ead48725e32351d64a4 before engine
edits. Capture UTC was 2026-12-26T05:53:39.894Z to 05:54:59.175Z, Release.
SHA-256 is e56ea6f4b9bf02173bf9f1562cdff4c639d05f598f10a43a75d538e47578c26c
for the Windows CRLF file and
93e443b0808ab1b159c127862e3f592966afcdfcbda020b5fb849cdfa48cced2 for normalized
LF / Git bytes. Scalar doubles use IEEE754 little-endian 8-byte encoding; signed
identifiers use signed Int64 little-endian, uint payload words are losslessly
zero-extended to that width, seeds use UInt64 little-endian. Row-major order is
explicit. Identity, complete prior publication payloads, Base, raw/applied Relief,
Mantle, H_previous, seeds and all 22 Terrain sample channels are locked.
TerrainDetailReferences is the encoding authority. Existing historical locks are
untouched. The freeze command refuses an existing destination. Temporary capture
instrumentation, its entry point and commands remain in ignored local evidence.
Local file chronology is not independently authenticated temporal evidence.

The matrix is three WorldTypes x three sizes x ten seeds: 0, 1, -1, 2, 42,
12345, -42, 2026 and both Int64 endpoints. Training uses 27 worlds / 81 principal
evaluations, reserved uses 63 / 189. Each world publishes inputs once and shares
those exact references across variants. All 90 Baseline digests match E1.
Registration at 2026-12-26T06:15:05.9314283Z preceded reserved evaluation and the
training-completed gate. The nine configurations were unchanged after registration
and reserved execution. This records developer chronology without proving an
independently blind experiment. Factorials on training add 108 amplitude-only or
frequency-only evaluations; 54 joint cases reuse principal rows, totaling 162
factorial references. No factorial configuration is selectable in Laboratory.

### Matched factorial effects

Mean absolute applied detail on the same nine training worlds per WorldType:

| Type / alternative | Training Baseline | Amplitudes only | Frequencies only | Joint |
| --- | ---: | ---: | ---: | ---: |
| Pangea / Balanced | 0.544376 | 0.497966 | 0.535459 | 0.497717 |
| Pangea / Rugged | 0.544376 | 0.455345 | 0.472002 | 0.390052 |
| Continents / Balanced | 0.469624 | 0.432870 | 0.462450 | 0.428273 |
| Continents / Rugged | 0.469624 | 0.409493 | 0.440004 | 0.358308 |
| Archipelagos / Balanced | 0.499775 | 0.497217 | 0.507819 | 0.500461 |
| Archipelagos / Rugged | 0.499775 | 0.513454 | 0.525137 | 0.498946 |

Effects are non-additive: higher frequency does not imply higher applied magnitude.
Joint rows reuse principal results and never become extra selectable profiles.

### Measured outcomes

| WorldType / variant | Mean absolute D | Floors | High-cell retention | High Jaccard | Nearest integer changed | Mean gradient rotation |
| --- | ---: | ---: | ---: | ---: | ---: | ---: |
| Pangea / Baseline | 0.5044 | 122 | 94.55% | 0.8886 | 43.04% | 1.59 deg |
| Pangea / Balanced | 0.4630 | 116 | 95.21% | 0.8981 | 39.89% | 1.76 deg |
| Pangea / Rugged | 0.3857 | 109 | 95.07% | 0.9031 | 33.84% | 1.89 deg |
| Continents / Baseline | 0.4858 | 10 | 93.15% | 0.8767 | 40.31% | 1.76 deg |
| Continents / Balanced | 0.4450 | 0 | 93.46% | 0.8817 | 37.09% | 1.99 deg |
| Continents / Rugged | 0.3792 | 15 | 94.19% | 0.8912 | 31.95% | 2.21 deg |
| Archipelagos / Baseline | 0.4817 | 59 | 92.26% | 0.8746 | 37.96% | 1.28 deg |
| Archipelagos / Balanced | 0.4850 | 63 | 92.31% | 0.8713 | 38.28% | 1.37 deg |
| Archipelagos / Rugged | 0.4730 | 46 | 93.51% | 0.8819 | 36.79% | 1.51 deg |

Means above weight worlds equally; retention/Jaccard and integer counts aggregate
cell occurrences. All profiles have zero heights above 99 in this cohort, but no
productive upper cap has been introduced. Real high-smooth context (Hprev>=40,
RMS<=.25) contains only 23 unique cells: Pangea 11, Continents 10, Archipelagos 2.
Variants reuse those cells and are not independent samples. This remains too small
for general real-plateau claims. Continuous height/RMS/tectonic/coast strata,
135 equivalent analytic surfaces and 270 prescribed coastal responses complement
it; synthetic plains/plateaus/slopes/ridges/depressions are not geographic worlds.

ARCH-E1-01: raw and adapted scales have measured contrast, cross-correlations,
positive/negative connected regions and variograms at lags 1/2/4/8/16/32. The
first measured lag below correlation 1/e is an interval-scale estimate, censored
beyond 32 when absent. Small/Pangea/Balanced raw observed lengths are about
32/30.4/16 cells (regional has three censored worlds); adapted are 28.44/19.2/12
(one regional censored). Scales differentiate, but overlap substantially and are
not orthogonal bands. Normalized cross-scale spectral-power overlap (sum of
minimum normalized bin powers) spans .3540-.9057 raw and .4675-.9179 modulated.
512-to-1024 convergence overlap is at least .9999986 raw / .9989935 modulated;
maximum total-power change is .0000796% / .30236%, respectively. These quantify
the sampled spectra, not full-field orthogonality or independent alias validation.
On seed-0 representatives, 512/1024 regular X samples over
8 physical Y transects support spectra of continuous noise and amplitude-modulated
fields. The latter interpolates staggered hex amplitudes bilinearly with ocean
mask zero; it is not a rectangular FFT of cell IDs. Interpolation, coastline mask
and adaptive modulation affect its spectrum. Raw 95%-power frequencies commonly
span R 2-4, I 4-7, L 8-10. Tail above the conservative physical hex reference is
at most 0.0001136% for raw noise and 0.08984% for masked modulation in sampled
transects. Finite 1D transects do not prove absolute absence of aliasing or full
2D/polar behavior. Nominal lattice spacing remains E1; effective power is not
identical to the nominal fundamental or its highest internal octave.

ARCH-E1-02: least-squares gradients use physical neighbor deltas and existing
compression-guide normals. Longitudinal/transverse contrast, gradient alignment,
rotation and strict crest proxies complement high-region overlap and fragmentation.
Small average rotations (table) do not guarantee local preservation: CSVs retain
local contrast maxima, crest loss and region splits. The existing isotropic
implementation is sufficient for this comparative delivery; there is no measured
basis here to authorize a new anisotropic generator. Crest proxies are not a
geological cordillera classifier and exactly null gradients are excluded. No threshold for near-zero gradients
is established; INFO-E2-01 reserves that evaluation for F.

ARCH-E1-03/04: controlled periodic-X/open-Y analytic surfaces hold the physical
surface fixed across sizes. Pangea/Balanced ridge RMS falls .411628/.273374/.204703
and effective amplitude sum 2.688222/2.551468/2.502391 from Small to Large. Plain
and plateau RMS remain zero. Prescribed coast distances 0/1 isolate the unchanged
Rows-dependent moderation. Real same-seed labels at different sizes are different
generated worlds, so those differences are not attributed solely to sampling.
No automatic MapSize compensation or Base recalibration is justified here.

INFO-E1-02: coastal, first-strip, interior, low/mountainous coasts and component
strata are retained. Archipelagos land-weighted mean absolute D for Baseline /
Balanced / Rugged is .1468/.1452/.1385 on coastal cells, .6131/.6215/.5866 in the
interior and .1130/.1154/.1019 on components below 100 cells. Moderation visibly
limits small islands; Balanced does not remove it. Preserve the formula for
selection rather than claiming equal detail across component sizes. No coast or
component identity changed. Exact wording for INFO-E1-01/03/04 was requested but
not supplied; they remain pending explicit mapping, not silently closed. INFO-E1-05
is technically addressed by correcting the current general-roadmap D3 paragraph.

Hypothetical nearest-away and floor quantization operate only in tests. Aggregate
integer magnitude is close to the double magnitude, whereas individual capped
retention is only about .59-.70; aggregate conservation is not individual
perceptibility. Histograms, signed changes, lost contributions, connected changed
regions and hypothetical 1-99 bounds are retained. Final quantization remains E3/F.

### Recommendation and performance limits

Recommend Balanced for owner comparison in each type, without automatic selection:
Pangea trades some integer visibility (43.04% to 39.89%) for more intermediate/local
structure and slightly better high-cell retention; Rugged reduces visibility to
33.84%. Continents Balanced improves high overlap with fewer floors (10 to 0 in
this cohort) while preserving more visibility than Rugged (37.09% versus 31.95%).
Archipelagos Balanced retains nearly the same coastal detail and slightly increases
small-component detail/visibility versus Baseline; Rugged has better high-cell
retention but reduces already moderated small-island detail and integer visibility.
These are distinct tradeoffs, not a ranking based on names or contrast alone.
Sparse plateaus, overlapping bands and lack of physical-geology validation limit
confidence; the owner must inspect the fixed-scale maps and native captures.

Release full on-demand sampling includes B/T/M, local RMS and detail. Mean ranges
across types/variants are approximately Small 4.44-8.42 ms, Medium 9.90-11.65 ms,
Large 17.48-20.31 ms per whole grid, with zero measured sampling bytes. Pangea
Baseline Small includes a 23.77 ms batch outlier; no universal budget is inferred.
The construction benchmark intentionally measures the common Baseline factory,
not alternative switching; profile-handler timings are measured separately in
Laboratory. Construction and isolated operation costs, batch variation and checksums are in
performance.csv. Environment: .NET 10.0.13, SDK 10.0.402, Windows 10.0.26300 x64,
Core i7-12650H / 16 logical processors. Warm-up does not guarantee JIT-tier or
scheduler isolation. Variant handlers and actual OpenGL frame times are separately
recorded: 324 native frames range 11.20-343.02 ms, with handler-only timings
.0182-.7689 ms (these exclude the subsequent recolor). Headless variant handlers
allocate 0 bytes for no change and 128 bytes for a new alternative reader.
A full diagnostic recolor can exceed a smooth interactive-frame budget.
No persistent H_previous cache or global performance claim is introduced. F owns
final budgets.

### Reproduction and delivery evidence

From the repository root, use a fresh output directory for registration:

```powershell
dotnet build .\Evolve.sln --configuration Release
dotnet run --project .\tests\worldgen\elevation\Evolve.WorldGeneration.Elevation.Checks.csproj -c Release --no-build
dotnet run --project .\tests\worldgen\elevation\Evolve.WorldGeneration.Elevation.Checks.csproj -c Release --no-build -- --terrain-calibration training .\output\elevation-e2-replay
dotnet run --project .\tests\worldgen\elevation\Evolve.WorldGeneration.Elevation.Checks.csproj -c Release --no-build -- --terrain-calibration reserved .\output\elevation-e2-replay
dotnet run --project .\tests\worldgen\elevation\Evolve.WorldGeneration.Elevation.Checks.csproj -c Release --no-build -- --terrain-analytical .\output\elevation-e2-replay\analytical
dotnet run --project .\tests\laboratory\Evolve.Laboratory.Checks.csproj -c Release --no-build
dotnet run --project .\game\Evolve.Game.csproj -c Release --no-build
```

Developer checks passed: Elevation 65/65, Laboratory 41/41, Tectonics 38/38,
Menu 16/16, Grid V01-V06 including 1,160,000 geometry plus 1,160,000 API BFS
comparisons; fresh Mantle binary audit 15 buffers / 60 bindings / 2,900,000 words /
29 source fingerprints. Debug and Release camera diagnostics each passed 216
sections at zero bytes and bounded origin, including original strict assertions.
MINOR-B3-01 did not recur; accepted residual status and reopen-on-recurrence remain.
Native OpenGL routed 324 views over nine real worlds / three variants, preserving
camera, selection and publication references, and recorded 73 captures. Repeated
old Alignment buffer content matched across switches; this is not driver memory
tracing. CPU maps (270) and native captures are explicitly separated. Physical
input, physical DPI, GPU memory release and owner visual approval remain unclaimed.

MINOR-E1-01 is technically addressed by focused invalid-value, dimension, cohort,
WorldType and variant cases plus independent nine-table checks; independent
confirmation and formal closure remain pending. Initial compile errors (missing
linked display file and an extra color-call argument), an obsolete popup-scroll
test bound and an oracle using Baseline amplitudes for alternative profiles were
corrected. No production coefficients changed after registration. The first
calibration failure held an apphost via crash-dump capture; one build consequently
failed with MSB3027/MSB3021 before verified test-process cleanup and successful
retry. Scoped CLI errors now exit controllably. Original failures and retries are
retained, not reported as passes. Local ignored output/elevation-e2 contains
registration, preselection metadata, raw CSVs/logs, commands, gallery and inventory.


## E3 selected Terrain Detail and complete Elevation

The owner accepts E2, selects exact BALANCED for every supported type, closes
MINOR-E1-01 and approves final quantization. E3 v0.0.86 is implemented pending
architectural review, independent audit and owner acceptance. Accepted progress
remains 62.5%; E is not formally closed and F/G are not authorized.

Selected R/I/L amplitudes and frequencies are Pangea 4/3.5/1.5 and 2/5/9;
Continents 3.5/4/2 and 2/6/10; Archipelagos 3/4/2 and 3/7/10. Adaptation,
coasts, RMS, seeds, periodic noise, octave weights and all prior profiles remain
unchanged. Historical alternatives are internal to regression tools, with no
public reader selection or live comparative state.

### Freeze and exact equivalence

The 270-row e2-terrain-lock.csv was captured before engine changes from accepted
80e3c85b0b4169d1e3494e3c18cb266d895d3df5 in Release, from 2026-12-26T20:59:52.1318539Z
to 2026-12-26T21:02:06.8159857Z. Original file SHA-256 is
9a4ce14472f2c026b20ea5e2c376179a2b2e4ed843891c6bac6c543c84046783; normalized LF / Git bytes SHA-256 is
aa7da5a61d36d23f72603cf86fd3fea942a3b0325a9a05072614b0407ff01423. Its trailing digests follow the exact E1 channel
order, using explicit IEEE754 little-endian doubles, signed Int64 identifiers,
zero-extended uint words and UInt64 seed words. Both earlier locks and the full
prior-publication/coast/seed/sample digests remain unchanged. Local chronology
is not independently authenticated. The retained temporary capture source and
capture-reproduction.ps1 replay the accepted E2 engine in an isolated checkout;
normal checks read references and never replace them.

Automatic BALANCED matches all 90 accepted E2 selected rows bit for bit before
quantization. The explicit historical training/reserved commands separately
verify all 270 variants against the complete pre-E3 lock, the original E1 rows
and independent scalar oracles. A general group-count PASS does not substitute
for those commands (INFO-E2-03).

### Final generation and binary publication

ElevationGenerator.Generate builds the selected Base, Relief, Mantle and Detail
cohort and streams the resulting double provisional heights into the existing
ElevationData.CreateCandidate encoder. It rejects non-finite provisional heights,
returns ocean 0 and rounds clamped land height to the nearest byte with ties away
from zero. No intermediate rounding, global normalization, new permanent double
world buffer, geological recalibration or new publication contract is introduced.
The existing packing buffer and LayerData defensive copy remain transiently
necessary; do not confuse their allocation with retained or maximum memory.

ElevationLayer validates the actual Grid descriptor, complete Tectonics and
Landmass. It returns a complete candidate only; CORE alone handles publication,
progress, atomic failure, retry, reconstruction and downstream invalidation.
The unchanged six-word header plus one byte per cell yields exact lengths
20,024 / 45,024 / 80,024. RealEarth remains unavailable. Prior byte buffers lack
extra request provenance; the existing coherent-CORE-cohort limitation remains.
Normal INICIAR, active State and saves are not implemented by this integration.

The 90-world production matrix checks all 4,350,000 cell occurrences against an
independent Terrain oracle and independent final rounding, exact selected double
locks, byte range/identity, immutable encoding, actual publication and repeated
rebuilding. Separate controlled cases cover half ties, finite extremes, non-finite
inputs, malformed buffers, private-generation failures/exceptions, retry and
unchanged prior publications. Never-executed downstream stages remain Pending
under the existing CORE rebuild policy; published suffixes become Invalidated.

| Type | Worlds | Land cells | Integer detail changes | Detail lost individually | Retained individual magnitude | D floors | Final lower/upper clamps |
| --- | ---: | ---: | ---: | ---: | ---: | ---: | --- |
| Pangea | 30 | 611665 | 244008 (39.8924%) | 367643 | 63.8148% | 116 | 0 / 0 |
| Continents | 30 | 610188 | 226341 (37.0936%) | 383847 | 63.7506% | 0 | 0 / 0 |
| Archipelagos | 30 | 514382 | 196903 (38.2795%) | 317473 | 69.6781% | 63 | 0 / 0 |

Integer detail changes compare Q(Hprev+D) against Q(Hprev), not the fraction of
continuous heights rounded. Lost-detail counts require nonzero D but zero integer
difference. Retained magnitude is sum(min(abs(D),abs(integer difference))) divided
by sum(abs(D)); aggregate magnitude conservation is not individual retention.
The existing D floor is distinct from the final clamp. No final clamp activates
in these 90 worlds. Counts match all 90 original retained E2 bounded-nearest-away
hypothetical rows; no recalibration is applied. Histograms retain every final
height count, and local CPU maps distinguish doubles, final bytes and rounding
error on the same fixed scales.

### Laboratory and measurement scopes

LaboratorySession registers real Elevation as the fourth manual capability.
Its final view reads only validated published ElevationData. The ten accepted
contribution/guide views remain; the experimental selector and Detail Difference
are removed. The inspector distinguishes actual integer height from G17 decimal
B/T/M/D diagnostics. Camera, periodic picking, selection, prior publications and
manual-stage authority are preserved. Rebuilding Elevation clears final-data and
renderer-cache references while retaining valid prior contribution diagnostics.
The existing mesh, palette and color buffer are reused; final colors sample the
published byte directly, not a recomputed provisional height.

worlds.csv measures composition sampling, quantization, candidate encoding/copy,
full ElevationLayer execution and total RunNext separately. The post-candidate
callback-to-return interval includes CORE validation/publication/progress-return
work; it is not an isolated lock-only publication timer. Scratch arrays/oracle/
report work are outside measured loops. Sampling and quantization report zero
managed bytes in measured loops. Full-stage allocations include temporary guide
geometry and validated input readers; they are not retained or peak memory.

Across types, per-size mean full-layer times are Small 86.79-111.63 ms,
Medium 216.99-228.85 ms and Large 474.39-487.50 ms. Mean quantization is
.218-.272 / .634-.919 / 1.305-1.739 ms, respectively. Mean post-candidate CORE
validation/publication/return is .00738-.01333 ms. Full-stage managed allocations
are about 6.11 / 13.53 / 23.85 MB per call. These developer observations ran
concurrently with other regression/calibration/native tasks and include JIT,
scheduling and GC variation; they establish no hardware-independent budget.
Environment: .NET 10.0.13 / SDK 10.0.402, Windows 10.0.26300 x64, i7-12650H,
16 logical processors; native GPU RTX 3050 Laptop / OpenGL 3.3 NVIDIA 592.00.
Native route/frame times are separate from engine timings. No complex optimization
or permanent sample cache is introduced. Final budgets/recolor responsiveness
remain in F (INFO-E2-04).

### Reproduction and observations

From the repository root, after a Release solution build:

```powershell
dotnet run --project .\tests\worldgen\elevation\Evolve.WorldGeneration.Elevation.Checks.csproj -c Release --no-build
dotnet run --project .\tests\worldgen\elevation\Evolve.WorldGeneration.Elevation.Checks.csproj -c Release --no-build -- --elevation-integration .\output\elevation-e3-replay\integration
dotnet run --project .\tests\worldgen\elevation\Evolve.WorldGeneration.Elevation.Checks.csproj -c Release --no-build -- --terrain-calibration training .\output\elevation-e3-replay\history
dotnet run --project .\tests\worldgen\elevation\Evolve.WorldGeneration.Elevation.Checks.csproj -c Release --no-build -- --terrain-calibration reserved .\output\elevation-e3-replay\history
dotnet run --project .\tests\laboratory\Evolve.Laboratory.Checks.csproj -c Release --no-build
dotnet run --project .\game\Evolve.Game.csproj -c Release --no-build
```

Use a new directory for each calibration registration and Mantle binary audit.
The local output/elevation-e3 commands.ps1 includes all regression/build/camera
commands; local evidence contains logs, metrics, gallery, native helper and an
inventory. Large evidence is not committed. Initial build/selector-index/old
capability-test failures are retained alongside corrected runs. In particular,
an initial rebuild assertion incorrectly expected never-run downstream stages to
be Invalidated; it was corrected to the existing CORE Pending policy without any
CORE change. Scope remains E3, without F/G, merges or independent acceptance.

The roadmap records exact owner-provided dispositions: INFO-E1-01/03 addressed
with chronology limitations, INFO-E1-04 retained as an audit limitation, E1-02
coastal evidence retained and E1-05 documentation corrected. ARCH-E1-01/02/04
retain the accepted comparative evidence; ARCH-E1-03 remains a sparse-plateau
residual. INFO-E2-01/02 remain for F (near-zero gradient sensitivity and lack of
exhaustive individual region correspondence). INFO-E2-03 requires the separate
historical executions above. MINOR-B3-01 stays residual accepted, strict assertions
unchanged and reopened on recurrence. No developer execution substitutes for
independent audit or owner acceptance.


## E3-FIX01: final ocean color

ARCH-E3-01 corrects only the final Laboratory Elevation color mapping: published
byte 0 uses explicit Ocean blue, while positive bytes keep the unchanged land
HeightColor transfer function. The original E3 expectation reused HeightColor
for zero and therefore mirrored the rendering defect. An independent RGB oracle
now reproduces that failure on the old branch and checks oceans plus all 99 land
heights after correction. Its synthetic palette fixture stays test-only.

The accepted real Small/Pangea/seed-0 payload retains SHA-256
8529F244EB853925D3016082D2A755849E31FB4992DD5A77E8B8A71D589B5572 before/after
rendering. Native OpenGL checks all 11,754 ocean and 8,246 land cell colors and
records 201,773 visible ocean-blue pixels in a real framebuffer capture. Engine,
profiles, quantization, binary data contracts, geometry and all other views have
no changes. Debug/Release builds and complete Elevation/Laboratory checks are
recorded under ignored output/elevation-e3-fix01, including the expected failing
regression before correction. ARCH-E3-01 is technically addressed pending
independent confirmation/visual review. No E3 acceptance or F/G authorization is
inferred; formal accepted progress remains 62.5%.

## F1 developer validation (v0.0.88)

Implemented in v0.0.88, pending independent review and owner acceptance. E3,
E3-FIX01 and WG-03-E are formally accepted; ARCH-E3-01 is owner-closed. Accepted
progress remains 75%. F2/F3/G are not started. No production source changed. The existing E3 matrix now also compares full frozen
bytes and prerequisite hashes on every ordinary historical execution.

### References and chronology

The unchanged v0.0.87 engine at c9e7b31127e7957f973c9ab5ed0aa6cc3647e1dc
produced 90 complete payloads before VERSION changed. Permanent test fixtures:
- f1-elevation-payloads.br: 707,640 bytes, 4,352,160 decompressed bytes.
- Archive SHA-256: EC485803E17CC40E7F075D750DD14A59FD4F72ADBBAC4754CA9F8A8BA7EB9253.
- f1-elevation-lock.csv: WorldType, MapSize, Seed, intervals, lengths, revision,
  complete payload SHA-256 and the three preceding publication hashes.
- f1-new-seeds.csv: thirty exact signed seeds, disjoint from the historical ten.

Capture occurred 2026-12-27 04:19:34 to 04:21:17 UTC; new seeds were registered
04:21:23 UTC, before matrix execution. This is local developer chronology,
not independently authenticated temporal evidence. Seeds use the first eight
SHA-256 bytes as signed Int64 little-endian of UTF8 EVOLVE/WG-03-F1/new/00 through
/29. No coefficients were adjusted after seeing outputs. Earlier locks remain
unchanged. Prior publication hashes retain the existing explicit LE encoding.

### Numerical results

| Set | Worlds | Cell occurrences | Result |
| --- | ---: | ---: | --- |
| Historical | 90 | 4,350,000 | All complete bytes and prerequisite hashes preserved |
| New | 270 | 13,050,000 | All checks passed |
| Total | 360 | 17,400,000 | No failing world |

The actual ElevationLayer runs under CORE, using real immutable upstream data
replayed by test-only executors. Independent Base, tectonic graph/noise, Mantle
and Terrain oracles reconstruct B+T+M+D. Independent Q uses floor(clamp(H,1,99)+.5),
with oceans explicitly zero. Preregistered absolute tolerance: 3e-8; observed
maximum discrepancy: 4.973799150320701e-14. Every final byte agrees exactly.
Rebuilds preserve prior identities and historical snapshots. No partial/failing
candidate is accepted. All geography identities, finite/range checks, periodic
field samples, seam edge counts and open-polar checks pass.

There are 6,960,932 land and 10,439,068 ocean cell occurrences; land spans 1-76.
Limit activations: Base lower 1,075/upper 0 (independent raw oracle), T floor 610,
M cap 0/floor 119, D floor 348, final lower/upper 0/0.

Counterfactual integer visibility compares Q(after) to Q(before) for each term;
production never quantizes intermediate stages. Individual absolute-contribution
retention: T 97.8433%, M 57.1136%, D 65.4826%. D changes 2,684,476 land bytes;
4,276,417 nonzero contributions have zero integer delta. Final signed mean
rounding error is -0.0001441842; mean absolute error .2498265370; maximum
.499999955745. Aggregate absolute retention is not individual visibility.

### Morphology

Each type/size group contains forty requests. Quantiles pool terrestrial cells;
RMS uses accepted land-only neighbors. All minimum terrestrial heights are 1.

| Type | Size | Mean height | Median | P95 | Mean RMS |
| --- | --- | ---: | ---: | ---: | ---: |
| Pangea | Small | 22.878 | 21 | 42 | 2.014 |
| Pangea | Medium | 22.453 | 21 | 41 | 1.342 |
| Pangea | Large | 22.483 | 21 | 40 | 1.019 |
| Continents | Small | 22.157 | 21 | 40 | 2.029 |
| Continents | Medium | 22.212 | 21 | 40 | 1.423 |
| Continents | Large | 21.912 | 20 | 39 | 1.071 |
| Archipelagos | Small | 21.523 | 19 | 43 | 4.285 |
| Archipelagos | Medium | 21.335 | 19 | 41 | 2.892 |
| Archipelagos | Large | 21.176 | 19 | 40 | 2.188 |

INFO-E2-01: seven cutoffs 0, 1e-12, 1e-8, 1e-5, .001, .01, .1 gate both
nonzero magnitudes, in abstract height units per Grid radius. Previous-to-double
rotation changes 1.5381 degrees/4,550,904 eligible samples to 1.3765/4,440,467
at .1. Double-to-final changes 5.3477/4,355,201 to 5.1085/4,320,227;
relief-to-final changes 9.2866/4,355,196 to 8.9798/4,314,474. Full threshold,
alignment, longitudinal/transverse and eligibility CSVs are retained. No
productive epsilon is selected. Rank-deficient neighborhoods are excluded;
empty populations are not evidence of zero rotation.

INFO-E2-02: every positive overlap creates an edge in a complete correspondence
graph. Previous-to-double high40 regions: 7,584 -> 7,591; 5,224 one-to-one
(1,732 exact), 453 split-before, 470 merged-after, 828 new, 787 vanished.
Double-to-final: 7,591 -> 7,606; 5,757 one-to-one (2,006 exact), 0 splits,
784 merges, 1,065 new, 0 vanished. Rounding adds 25,123 cells to the >=40 mask
by crossing 39.5: it is not morphologically neutral at that threshold. Many-to-many
cases count both split and merge; categories are not a partition. Nonempty links
include sizes and fractions. The local analyzer reconstructs all 2,160 summary
rows independently from links and label counts. Low8, compressed-high40 and
high-smooth correspondences are also exported.

Tectonic continuity uses overlap, gradient alignment, crests and components,
not semantic mountain-chain identities. Relief-to-final high40 retains 356,143
of 370,424 original cells. Across 20,198,023 land edges, mean absolute difference
changes 1.374605 before D to 1.375299 after quantization. Seam/polar edge differences
retain natural geography; periodicity does not imply equal neighboring heights.

ARCH-E1-03: retaining H_previous>=40 and RMS_previous<=.25 finds 23 historical
plus 97 new qualifying occurrences (120 cells, 100 regions, largest 5).
Pangea/Continents/Archipelagos contribute 57/50/13; final RMS .316/.287/.352.
This remains sparse evidence. Final high-smooth has 206 cells, partly from
quantized flatness, and must not replace the historical definition. Coast bands,
components under 100 cells, roughness bands and tectonic signs are reported
separately. Coastal mean absolute D: .176/.155/.147 by type. Heights and ocean
identity remain unchanged by diagnostics.

Strict/weak land-neighbor minima are proxies, not hydrological basins. High40,
low8 and compressed-high masks are not productive Landforms. Earth is only a
conceptual reference for lowlands, coherent high belts, coasts and depressions;
abstract height is not meters and these results do not prove physical realism.
Shared root seeds create correlations. Size differences mix geography and spacing,
not an isolated resolution experiment. No production defect requiring correction
was identified by these checks; no acceptance threshold was invented.

INFO-E3-01 and INFO-E2-01/02 are technically addressed, pending independent review.
ARCH-E1-03 retains sparse-sample limitations. INFO-E2-04 is reserved for F2.
MINOR-B3-01 remains an accepted residual; strict cameras passed 216 sections per
configuration without recurrence and the observation must reopen on recurrence.

### Execution evidence

- Elevation Release 70/70; Laboratory 42/42; Tectonics 38/38; Menu 16/16.
- Grid V01-V06: both independent BFS sets of 1,160,000 comparisons pass; V07 runs.
- Specific E2 training/reserved: all 270 principal evaluations plus 108 factorials.
- Specific E3 integration: 90/90; all old B/C/D/E locks remain intact.
- Fresh Mantle audit: 15 buffers, 60 bindings, 2,900,000 words, 29 source fingerprints.
- Solution Debug and Release: zero warnings/errors; final Release controls include
  many-to-many overlap and both-gradient gating. Strict cameras pass in both builds.
- A final sandboxed build attempt was blocked by external NuGet.Config permissions;
  the authorized rerun passed. No numerical failure was suppressed.

All raw run/failure logs and completion sentinels remain local. output/elevation-f1
contains per-world CSVs, aggregate.json, preregistration, freeze metadata, one
gallery with 108 fixed-scale CPU maps (18 worlds, six fields), this report,
commands.ps1, capture-reproduction.ps1 and SHA-256 inventory. Maps are headless CPU
evidence, not native GUI captures or F2 performance validation. No new GPU/input,
DPI or driver-memory approval is claimed. Full test and matrix commands reproduce
from a clean clone; local analysis/gallery helpers are convenience evidence.

### F1 clean-clone commands

Run from the repository root; use fresh output directories. These checks do not
require the local evidence directory or any graphical context.

```powershell
dotnet build Evolve.sln --configuration Debug
dotnet build Evolve.sln --configuration Release
dotnet run --project tests/worldgen/elevation/Evolve.WorldGeneration.Elevation.Checks.csproj -c Release --no-build
dotnet run --project tests/worldgen/elevation/Evolve.WorldGeneration.Elevation.Checks.csproj -c Release --no-build -- --final-controls
dotnet run --project tests/worldgen/elevation/Evolve.WorldGeneration.Elevation.Checks.csproj -c Release --no-build -- --final-elevation historical output/elevation-f1-replay/historical
dotnet run --project tests/worldgen/elevation/Evolve.WorldGeneration.Elevation.Checks.csproj -c Release --no-build -- --final-elevation new output/elevation-f1-replay/new
dotnet run --project tests/worldgen/elevation/Evolve.WorldGeneration.Elevation.Checks.csproj -c Release --no-build -- --terrain-calibration training output/elevation-f1-replay/history-e2
dotnet run --project tests/worldgen/elevation/Evolve.WorldGeneration.Elevation.Checks.csproj -c Release --no-build -- --terrain-calibration reserved output/elevation-f1-replay/history-e2
dotnet run --project tests/worldgen/elevation/Evolve.WorldGeneration.Elevation.Checks.csproj -c Release --no-build -- --elevation-integration output/elevation-f1-replay/history-e3
git diff --check
```

The capture-only command is `--freeze-elevation <fresh-output-directory>`; it
must run against the accepted source identified in its manifest. Regenerating
references from a later optimized engine is not evidence of historical identity.
The local capture recipe overlays only the test adapter/CLI on an isolated
accepted-source worktree. Raw manifests may differ by transport newlines;
complete decompressed payload digests and intervals are definitive.

## F2 performance and memory (v0.0.89)

The owner accepts F1 and closes INFO-E3-01, INFO-E2-01 and INFO-E2-02. This
supersedes earlier pending statements. F2 is implemented pending independent
review/acceptance; main progress stays 75%, and F3/G have not started.

The [independent archive auditor](../../../../tests/worldgen/elevation/verify-elevation-payloads.cjs)
uses Node/libbrotli and explicit little-endian headers, without the productive
.NET reader/generator. All 90 payloads, intervals, metadata, lengths and SHA-256
pass, including four negative controls. The 707,640-byte archive still decompresses
to 4,352,160 bytes; no reference is regenerated. Exact original F1 consoles are
retained locally with copy/source SHA-256. This supplies reproducible evidence;
it does not claim independent Auditor execution or closure of INFO-F1-01/02.

[ElevationPerformanceChecks](../../../../tests/worldgen/elevation/ElevationPerformanceChecks.cs)
measures 17 phases in nine fresh processes (type/size, seed 0): two warm-ups and
nine repetitions per phase, 1,377 rows. Construction/sampling B/T/M/D, quantization,
encoding/validation/copy, reader validation, generator, layer, actual CORE execution,
rebuild and a prevalidated-candidate CORE envelope are separate. Upstream geography
is excluded. Inputs/checksums are consumed and full historical bytes checked.
P95 is linearly interpolated from nine observations, not a rare-tail guarantee.

| Case | Generator median ms | P95 ms | CORE rebuild median ms | P95 ms |
| --- | ---: | ---: | ---: | ---: |
| Archipelagos-Large | 90.60 | 100.95 | 254.71 | 265.60 |
| Archipelagos-Medium | 46.78 | 50.03 | 127.22 | 150.29 |
| Archipelagos-Small | 22.30 | 23.36 | 50.75 | 65.94 |
| Continents-Large | 72.76 | 80.38 | 235.64 | 252.39 |
| Continents-Medium | 38.98 | 48.79 | 105.47 | 114.36 |
| Continents-Small | 18.95 | 19.73 | 43.01 | 57.39 |
| Pangea-Large | 66.64 | 67.06 | 211.27 | 223.98 |
| Pangea-Medium | 42.88 | 43.68 | 105.40 | 117.27 |
| Pangea-Small | 19.31 | 20.74 | 44.98 | 57.59 |

The real layer includes prerequisite decoding/validation. The isolated CORE
candidate envelope median is .038-.050 ms; it includes rebuild bookkeeping.
Caller-thread allocation is exact and separate from approximate global allocation
including a 2 ms observer. Warm-up/full-GC boundaries, natural GC counts, empty
harness overhead, environment and raw samples are recorded. Sampled peaks are
lower bounds on instantaneous peaks, not ownership measurements. Observed peaks:
managed 59,111,528 bytes; private 84,955,136; working 110,034,944. Maximum observed
managed peak-minus-start is 23,968,552 bytes. All 72 replaced engine snapshots are
collectible; whole-harness full-GC retention deltas range -7,944 to +280 bytes.
Fixed input/readers and test-only scalar arrays already exist at the baseline.
No numerical/earlier-layer production code is optimized.

The [native runner](../../../../tests/laboratory/performance/run-performance.ps1)
builds an isolated helper from checked-in templates under ignored output/. It
uses actual EvolveWindow, all eleven live options (ten diagnostics plus final),
all nine worlds and fixed 1280x720. Before/after each have 6,777 rows; steady
frames have five warm-ups then thirty samples, recolor/upload/interaction nine
samples after two operation warm-ups. Cold views have one sample per case.
Camera is refitted between views; no publication changes during view switching.

INFO-E2-04 is technically evaluated: CPU recolor, GL upload submission, elapsed
GPU queries, explicit completion waits and programmatic controls are separated.
CPU/GPU intervals overlap; generation-time GPU queries can include idle CPU gaps.
Upload queries are not isolated DMA bandwidth. The hidden window uses VSync Off;
forced completion changes pipelining. Physical input, DPI, compositor/default-VSync
latency and physical VRAM release remain outside the evidence.

One localized optimization removes PixelMenuRenderer.End's temporary vertex-array
copy, borrowing the existing list span only during GL.BufferData. Empty batches
retain zero-byte upload behavior. Order/count/float bytes and existing storage are
unchanged; no persistent world/GPU buffer or dependency is added. All 29 paired
native PNGs are byte-identical. The mean of 99 steady allocation medians drops
2,192,240 -> 10,457 bytes/frame (99.523%); after medians span 8,632-12,008 bytes.
Worst per-group steady CPU P95 changes 15.72 -> 13.66 ms, but interactive CPU P95
worsens 16.80 -> 18.79 ms (completion P95 16.88 -> 19.07 ms). Unfavorable samples
remain visible; no universal FPS/latency speedup or statistical significance is
claimed. Recolor allocation remains 1.44-5.76 MB; no world cache/pooling is added.

The long instrumentation scope still observes two old publications, without
accumulation; a separate NoInlining all-view/24-rebuild probe collects 24/24 after
its scope returns. Exact root attribution of those two instrumented references
is not claimed. Both observations are retained. Large-to-Small color storage
shrinks 5,760,000 -> 1,440,000 bytes on the same buffer. Seven buffer names are
confirmed deleted on unload; logical storage/deletion is not physical VRAM proof.
Native row-observed managed maxima are 137,432,408 before and 139,170,280 after:
whole-harness garbage/JIT/GC scheduling differs, so peak-memory reduction is not
established by the allocation improvement.

Proposed budgets for Architect/owner review on this local hardware class, not
approved assertions or hardware-independent SLAs: Large Elevation CORE rebuild
P95 <=350 ms; cold stage/diagnostics/frame <=500 ms; diagnostic response <=100 ms;
upload/completion P95 <=15 ms; serialized steady/interactive P95 <=33.3 ms (30 Hz);
managed sampled increment <=64 MiB over the fixed cohort; steady UI allocation
<=128 KiB/frame; native sampled managed high-water <=256 MiB. Stronger tracing/longer runs are needed for strict memory/tail
budgets. No sample/profile is changed to satisfy a proposed target.

Execution: F1 historical 90/90 + new 270/270 (17,400,000 cells); Elevation 70/70,
Laboratory 42/42, Tectonics 38/38, Menu 16/16; Grid's two 1,160,000 BFS sets and V07;
E2 270 principal +108 factorials; E3 90/90; fresh Mantle audit 15 buffers/60 bindings/
2,900,000 words/29 fingerprints; strict Debug/Release cameras without recurrence.
ARCH-E1-03 and MINOR-B3-01 remain residual; reopen the latter on recurrence.
Environment: .NET 10.0.13/X64, 16 logical processors, Intel64 Family 6 Model 154
Stepping 3, Windows OS string Microsoft Windows 10.0.26300; RTX 3050 Laptop,
OpenGL 3.3/NVIDIA 592.00. No concurrent regression load during timed runs; clocks,
power, affinity/background OS activity were not fixed, and tiered JIT defaults
remain enabled. Do not generalize the short seed-0 benchmark to all hardware/seeds.

From the repository root (Node and .NET 10; fresh destinations):

```powershell
node tests/worldgen/elevation/verify-elevation-payloads.cjs tests/worldgen/elevation output/elevation-f2-audit
dotnet build Evolve.sln -c Release
foreach ($type in @('Pangea','Continents','Archipelagos')) {
    foreach ($size in @('Small','Medium','Large')) {
        dotnet run --project tests/worldgen/elevation/Evolve.WorldGeneration.Elevation.Checks.csproj -c Release --no-build -- --elevation-performance $type $size output/elevation-f2-engine
    }
}
& tests/laboratory/performance/run-performance.ps1 -Destination output/elevation-f2-native
& tests/laboratory/performance/run-performance.ps1 -Destination output/elevation-f2-ownership -RetentionOnly
```

Local output/elevation-f2 retains raw CSV/environment JSON, both native runs,
29 paired captures in one gallery, comparisons, original F1 consoles, ownership
probes, failures/reruns, summary.md, SHA-256 inventory and full commands.ps1.
The optional baseline recipe overlays only diagnostic templates on a detached
8af656bb584b6e4b30bdae9d682bb888a8b63fe7 worktree; production stays historical.
Local tools are convenience evidence; checked-in auditor/CLI/native templates
allow clean-clone reproduction. No independent acceptance is inferred.

## F3 final regression and conditional acceptance (v0.0.90)

The owner formally accepts F2, closes INFO-E2-04, accepts the eight F2 budgets
conditionally and preserves PixelMenuRenderer's existing upload optimization.
This supersedes earlier pending F2 statements. F3/F await independent review and
explicit owner acceptance; progress stays 75%. G is not started.

All full regression commands execute from the verified clean local/remote
6604f61ddfa62f0c2064e389baadcc18bce2964e v0.0.89 base, before tracked changes.
All 257 recorded source/project/reference fingerprints remain exact. F3 changes
only version, documentation and test-only reporting/reproduction tools; no C#
producer, formula, BALANCED coefficient, domain, quantization, earlier layer,
contract, reference or accepted renderer optimization changes.

Functional results: F1 historical 90/90 plus new 270/270 (17,400,000 cell
occurrences), including exact complete payloads, prior references, independent
B+T+M+D and quantization; Elevation 70/70; Laboratory 42/42; Tectonics 38/38;
Menu 16/16; Grid V01-V07 (both 1,160,000 independent BFS sets plus diagnostic
performance execution). B3 270 evaluations preserve B2's 27 locks/189 hashes;
C2/C3 270 evaluations preserve C1 and automatic BALANCED; D1/D2/D3 verify all
90 cohorts/270 variants and the selected automatic gain. Explicit D training/
reserved exports pass 81+189 variants. E training/reserved passes 270 principal
plus 108 factorial checks, with E1/E2 locks intact; E3 real integration passes
90/90. The actual CORE remains authoritative for atomic failure/retry, suffix
invalidation, reconstruction and historical immutable publication checks.

Fresh Node/libbrotli audit verifies all 90 complete payloads, headers, intervals,
lengths/SHA-256 and four negative controls. Fresh Mantle Binary Audit verifies
15 original buffers, 60 bindings, 2,900,000 words and 29 source fingerprints.
Original strict Debug/Release camera assertions pass without MINOR-B3-01
recurrence. Actual OpenGL runs all eleven live options (ten diagnostics and final
Elevation) in nine real worlds; 29 PNGs are byte-identical to accepted F2.
Source integrity and frozen intermediate locks are preserved independently of
final quantization, so compensating term changes cannot hide behind byte equality.

### Accepted conditional budgets: actual F3 observations

A single unchanged F2 protocol cohort measures nine Engine cases (1,377 rows)
and nine native cases/eleven options (6,777 rows), before regression loads.
Recorded hardware/protocol metadata match F2; clocks, power, temperature and
background OS activity are not pinned, and deviation causes are not established.
No performance rerun or calibration replaces unfavorable observations.

| Indicator | Owner-accepted objective | F3 worst observation | Disposition |
| --- | ---: | ---: | --- |
| Large CORE rebuild P95 | 350 ms | 487.03 ms | Deviation retained |
| First Elevation visualization | 500 ms | 571.56 ms | Deviation retained |
| Diagnostic response | 100 ms | 84.97 ms | Within observed objective |
| Upload and completion P95 | 15 ms | 25.32 ms | Deviation retained |
| Frame P95 | 33.3 ms | 41.56 ms | Deviation retained |
| Stable UI caller-thread allocations | 128 KiB | 16.77 KiB | Within observed objective |
| Sampled Engine managed increment | 64 MiB | 22.89 MiB | Within observed objective |
| Sampled graphical managed memory | 256 MiB | 132.75 MiB | Within observed objective |

Four targets deviate and four are within the observed objective. This is not
universal performance approval. Large rebuild's worst witness is Continents/Large
(nine samples); first display is Pangea/Small (one observation). Upload and steady
frame worst groups are Pangea/Medium/view19; frame maximum is 58.72 ms. P95 uses
linear interpolation (nine operation / thirty steady samples). Cold observations
are not tail estimates; shared seed-0 cohorts are correlated.

The [conditional reporter](../../../../tests/worldgen/elevation/evaluate-elevation-budgets.cjs)
validates complete raw protocols and reports every objective/worst witness.
Timing deviations exit successfully as reports; malformed evidence fails. It
adds no rigid CI budget assertions. Diagnostic response uses F2's measured sync
plus first-frame proxy, excluding preceding selection/fit and physical input.
CPU plus subsequent completion wait is a serialized end-to-end interval; GPU
queries overlap and are not added independently. Hidden 1280x720/VSync-Off,
forced completion and programmatic interaction do not establish compositor,
physical input, default-VSync or DPI latency. Engine 2 ms and native row memory
samples are lower bounds, not exact owned/instantaneous peaks or physical VRAM.

### Residual evidence and preparation of G

INFO-F1-01: correct original F1 full consoles are preserved byte-for-byte with
SHA-256/source provenance, including qualifications; no favorable rewrite.
INFO-F1-02: the local standalone audit-ready ZIP packages the 90 payloads,
manifest, Node reader, original consoles and full unfavorable F2 records; fresh
extraction, all package hashes and decoder replay pass. Developer execution of
an independently implemented reader is distinct from independent Auditor
reproduction, which remains pending. Raw local chronology is not independent
timestamp authentication. A normal full Git clone also carries the definitive
fixture and auditor; abbreviated connector blobs are not binary evidence.

INFO-F2-01 retains full unfavorable F2/F3 timings, including all four deviations.
INFO-F2-02 retains the instrumented scope's two historical references and the
separate all-view NoInlining probe: 24/24 old publications collected after scope
exit. Precise GC-root attribution is not claimed. Logical Large-to-Small color
storage replacement and seven deleted OpenGL names do not prove physical VRAM
reclamation. INFO-F2-03 short-sample/cold/correlation/qualification limits remain.
ARCH-E1-03 stays a sparse-plateau residual; MINOR-B3-01 stays accepted residual
and must reopen upon recurrence. No independent Auditor execution is asserted.

Reserved D initially stopped on an omitted replay registration file. The original
failure and reserved-only rerun with the exact accepted historical registration
are retained; no parameters change. A wrapper unit-command quoting failure and
transport console-path lookup correction are recorded with successful checks.
No productive defect is repaired or concealed. Performance deviations are not
retried away. Full logs and completion sentinels remain under output/elevation-f3.

G proposal only: review optional CSV/PNG exporters, obsolete capture CLI portions,
phase instrumentation and repeated documentation chronology while preserving
all twelve active binary/intermediate/protocol/seed references and their
assertion/oracle/reader dependencies. Production Engine diagnostic facades are
live Laboratory dependencies. Budget/native reproduction needs a minimal retained
path before instrumentation retires. Current evidence identifies 785 build-file
candidates (136,740,897 bytes) and 58 duplicate visual copies (15,141,370 bytes)
at its snapshot; these are conditional estimates, not a deletion allowlist.
No file is removed/moved, worktree pruned or roadmap retired. Refresh dependencies,
SDK/project/CLI links and inventory before any separate G authorization.

Clean-clone replay (requires Node, .NET 10 and native OpenGL for GUI checks):

```powershell
& tests/worldgen/elevation/run-final-validation.ps1
# Or inspect/replay individual raw metrics without changing references:
node tests/worldgen/elevation/evaluate-elevation-budgets.cjs --self-test
node tests/worldgen/elevation/evaluate-elevation-budgets.cjs output/elevation-f3/engine output/elevation-f3/native-results output/elevation-f3-budget-replay
```

The runner preserves full command logs and stops on command failures, while
retaining conditional budget deviations as reports. It registers the required
frozen D marker before the historical reserved command. Individual commands
were executed during F3; the assembled runner is syntax/argument-routing checked
rather than claimed as an additional full regression run. Local summary.md,
budgets/, original-consoles/, audit transport, native captures, G inventories,
command logs and SHA-256 inventory document reproducible evidence and limits.
