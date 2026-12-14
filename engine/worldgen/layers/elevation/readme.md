# Layer 03: Elevation

**Status:** WG-03-00/A formally accepted; WG-03-B1 geometric analysis delivered
for review. Production elevation generation remains unavailable.
**Branch:** world-elevation. **Delivery:** v0.0.73.
**Base:** v0.0.72 / af985495e8b40af047b8365884007c4c4bfff486.

Elevation preserves Landmass geography: ocean is exactly 0 and land is 1-99.
There is no bathymetry, negative height or independent meter field. Pangea,
Continents and Archipelagos share one future engine; RealEarth stays unavailable.
Future geographic calculations use double, followed by separately approved
quantization. No Continental Base, tectonic relief, mantle adjustment or terrain
noise is implemented here. No geographic coefficients/profile are frozen.

## Files and authority

| File | Current responsibility |
| --- | --- |
| ElevationData.cs | Checked immutable byte candidate/view, metadata and canonical CellId queries. |
| ElevationLayer.cs | Validate actual prior results, then return an explicit unavailable failure without candidate/random consumption. |
| ElevationGenerator.cs | Define stable independent process streams only; there is no Generate terrain method. |
| generation/ContinentalGeometry.cs | Internal multiorigin coastal distances and immutable statistics over existing Landmass components; no elevation assignment. |
| game/laboratory/ElevationVisualGeometry.cs | Fixed-scale colors and selected-cell text from validated immutable data; not registered in the live selector. |
| tests/worldgen/elevation/ | Headless production-contract tests; synthetic heights and fault executors are test-only. |

No ElevationProfile or empty generation classes/directories are created: they
have no approved numerical responsibility yet. Future private contributions
are Continental Base, Tectonic Relief, Mantle Adjustment and Terrain Detail,
not additional CORE stages. Existing CORE remains the sole lifecycle authority.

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
review, independent audit and formal acceptance. B1 alone is authorized; stop
after its delivery. B2/B3 and later stages require explicit authorization.

## Continental geometry: WG-03-B1

`ContinentalGeometry` is internal to the Engine's Elevation generation namespace.
It is working data for B2, not a CORE publication, new stage or binary schema.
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
index 0 is CoastalCellCount. The privately owned histogram has a read-only
wrapper; no backing arrays are exposed. Null inputs throw ArgumentNullException,
dimension mismatches/coastless components ArgumentException and invalid cell or
component IDs ArgumentOutOfRangeException. The existing Elevation check assembly
alone receives an additional named friend grant through the Engine project, so
tests exercise the actual internal type without exposing it publicly or changing
CORE source/behavior. Tests do not use that grant to mutate context state.

### Required tectonic authority in WG-03-C

Major mountain belts must be primarily associated with convergent plate joins.
Their location, orientation, intensity and extent must use actual Boundary,
Compression and Influence results. Tectonic activity is the principal authority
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
