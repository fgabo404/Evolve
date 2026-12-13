# Tectonic binary and reader contracts

Normal production returns one atomic LayerData<uint> for GenerationStage.Tectonics,
schema 2/features 31. Legacy schema 1/features 1 and 7 remain readable. Reserved
legacy flags 15 and experimental partition tags are rejected, never reinterpreted.
WG-CORE ownership/publication and all binary identities remain unchanged.
[Frozen profiles](profiles.md) specify exact values, units and numerical order.

## Legacy schema 1

## 1. Verified CORE compatibility and representation decision

The inspected production LayerData constructor is private protected and
LayerData<T> is sealed with T : unmanaged. Its values are defensively copied;
each stage slot and LayerExecutionResult hold exactly one LayerData. Inputs
expose earlier data only and a fresh isolated DeterministicStageRandom. Context
mutation/operation exclusivity belongs to CORE, not to layer consumers.

| Option | Compatibility / cost | Decision |
| --- | --- | --- |
| Multiple typed LayerData buffers published separately | Context has one stage slot, not a multi-output transaction | Reject; no CORE extension. |
| Managed descriptor containing arrays/lists/LayerData references | Violates unmanaged constraint and risks aliases; an external composite LayerData subclass is also blocked | Reject. |
| Uniform tagged union record per cell/plate/edge | Unmanaged, but all entries pay the largest record stride, tag and padding; type/index validation still needed | Reject for avoidable per-cell waste. |
| Seed/settings-only reconstructible descriptor | Fits unmanaged but hides full regeneration in every consumer, loses direct published ownership, and complicates historical algorithm revisions | Reject as the authoritative result. |
| One packed word buffer plus a typed read-only view | One copied unmanaged buffer, compact ownership, heterogeneous sections decoded by checked schema | Select: LayerData<uint>(Tectonics, words). |

Packing complexity is deliberate and limited to one codec/view, with explicit
schema validation and corruption tests. No unsafe reinterpretation, pointer,
mutable array handle, global result dictionary or independent serialization
framework. This is an in-memory schema, not a Save format or host-endian wire
protocol. Root VERSION remains separate from schema/algorithm revisions.

The builder owns temporary byte/word arrays, validates complete candidate
semantics, then creates LayerData<uint>. CORE copies the words and alone
publishes the candidate. Do not return success until all required fields and
invariants pass. TectonicData retains only the immutable LayerData<uint> and
immutable HexGridData; all accessor results are values, never backing buffers.
No lazy regeneration, per-cell object allocation or full-world copy in readers.

## 2. Word layout, schema 1

All offsets/counts below are **uint word indices**, not byte addresses; a word
is 4 bytes. Use checked long arithmetic for products/range sums, then verify
against buffer.Count before indexing/casting. Reject excessive or overlapping
sections and unknown versions; never allocate based on unvalidated counts.

N is the validated Grid.CellCount. Exactly 14 fixed plate rows follow the
32-word header. Ownership uses one byte per CellId, four cells per word,
least-significant byte first: word=ownerOffset+CellId/4, shift=8*(CellId%4).
Each decoded owner must be 0..13; sentinel 255 is private scratch only.
All approved N are divisible by four; for any future supported nonmultiple,
unused high bytes must be zero (new sizes still require separate authorization).

| Header word | Meaning / canonical constraint |
| ---: | --- |
| 0 | Magic 0x54454354 (numeric schema marker). |
| 1 | Schema version 1. |
| 2 | Feature bits: Ownership=1, Motion=2, Boundaries=4, Influence=8. Supported legacy combinations: 1 (Ownership), 7 (Ownership/Motion/Boundaries). Reserved combination 15 is rejected; complete dynamics uses schema 2/features 31. Unknown combinations/bits rejected. |
| 3 | Existing MapSize numeric value, validated against supplied Grid dimensions. No new size enum. |
| 4 | N, equal to Grid.CellCount. |
| 5 | PlateCount=14. |
| 6 | PlateOffset=32. |
| 7 | PlateStride=8 words. |
| 8 | OwnerOffset=144 (32+14*8). |
| 9 | OwnerWordCount=ceil(N/4). |
| 10 | BoundaryOffset=OwnerOffset+OwnerWordCount, even if boundary count is zero. |
| 11 | BoundaryCount=B, zero without Boundaries. |
| 12 | BoundaryStride=5 words. |
| 13 | Zero in supported legacy schemas; Influence is absent. |
| 14 | Zero in supported legacy schemas. |
| 15 | TotalWordCount=BoundaryOffset+5*B, exactly buffer.Count. No trailing data. |
| 16 | Frozen partition revision 2, tectonic-partition-r-v2. R parameters/hash/draw order are versioned together. Reject P0 revision 1 and CAL01 experiment tags. |
| 17 | Positive motion/classification revision when Motion present; otherwise zero. |
| 18 | Zero in supported legacy schemas. |
| 19 | Activity threshold A as finite nonnegative float bits when Motion present; otherwise zero. |
| 20 | Mixed ratio M as finite float bits, 0<M<=1 when Motion present; otherwise zero. |
| 21 | Zero in supported legacy schemas. |
| 22 | Zero in supported legacy schemas. |
| 23..31 | Reserved zero. |

Revision numbers identify an immutable internal profile and interpretation, not
just an incrementing counter disconnected from settings. R is now approved and
frozen for B; motion and integrated dynamics have their own frozen revisions. Header
revisions/active thresholds make published interpretation explicit. A schema
version change is required if future features cannot obey this exact layout.

### Plate section: 14 rows, ascending implicit PlateId

| Row word | Value |
| ---: | --- |
| 0 | SeedCellId, validated against Grid and matching this owner. |
| 1 | CellCount, positive, exactly matching ownership histogram; all rows sum to N. |
| 2 | Finite positive GrowthCost encoded as float bits; the B profile defines these canonical values. |
| 3,4 | DirectionDegrees double bits, low then high uint word. |
| 5,6 | SpeedCmPerYear double bits, low then high uint word. |
| 7 | Reserved zero. |

Row index is PlateId; do not duplicate it in storage. When Motion is absent,
words 3..6 must be zero and GetMotion rejects the query: zero bits are not a
claim of stationary/Quiet plates. When present, angle is finite in [0,360),
speed finite >=0, zero speed requires zero angle. Decode via BitConverter bit
conversions, not numeric casts; use the same canonical treatment of zero.
Growth uses the stored canonical float costs promoted to double, avoiding
a hidden mismatch between published profile and growth calculations.

### Boundary section: B rows, canonical sorted real inter-plate edges

| Row word | Value |
| ---: | --- |
| 0 | FirstCellId. |
| 1 | SecondCellId; FirstCellId < SecondCellId, both valid actual neighbors with distinct owners. |
| 2 | SignedNormal, finite float bits. |
| 3 | SignedTangent, finite float bits. |
| 4 | TectonicInteractionKind: Quiet=0, Convergent=1, Divergent=2, Transform=3, Mixed=4. |

Pairs are strictly lexicographically ordered. The full set equals exactly all
unlike-owner Grid edges; no omitted interface, duplicate/reverse edge or polar
wrap. Plate IDs, unit normal and convergence/divergence/shear are derived from
the stored owners, Grid geometry and signed components by the typed reader.
The class must equal the ordered formula in profiles.md using stored components,
A and M. Reverse endpoint fixtures must preserve relative-kinematics meaning.
A decoder need not retain another edge set; validate completeness by a canonical
Grid scan or bounded temporary validation scratch, not a persistent duplicate.

### Optional influence section: N rows by CellId

Words: uint DistanceToBoundary, float Compression, float Extension, float Shear
(bit-encoded). All amplitudes finite and nonnegative; distance zero exactly on
a boundary cell. Defined as kinematic influence, not force/stress in pascals.
Radius/cutoff and revision describe the approved propagation semantics.
If not enabled, the entire section is absent and GetInfluence throws.
Boundary-only legacy output is valid with flags 7; flags 15 remain unsupported.
The optional Influence layout was historical design only; schema 2 supplies the real fields.
Final Layer 02/03 algorithms decide how these inputs influence geography.

## 3. Immutable legacy access surface

Namespace: Evolve.Engine.WorldGeneration.Layers.Tectonics.
All records below are readonly value records with get-only fields/properties;
no collection or reference field. The view is managed, but is never the T in
LayerData<T>. No new public context mutator, constructor of stage inputs,
additional orchestrator or changes to CORE/Grid signatures.

| Type | Public members / contract |
| --- | --- |
| TectonicPlatesLayer : IWorldGenerationLayer | GenerationStage Stage => Tectonics; LayerExecutionResult Execute(GenerationLayerInputs inputs). Stateless executor; no public tuning knobs. |
| sealed TectonicData | static TectonicData FromLayerData(LayerData data, HexGridData grid); private constructor; validated immutable view. |
| TectonicData metadata | int CellCount; int PlateCount; MapSize Size; uint SchemaVersion; uint PartitionRevision; uint MotionRevision; uint InfluenceRevision; bool HasMotion; bool HasBoundaries; bool HasInfluence; int BoundaryCount. Get-only, read from validated header. |
| TectonicData queries | byte GetPlateId(int cellId); TectonicPlate GetPlate(byte plateId); PlateMotion GetMotion(byte plateId); TectonicBoundary GetBoundary(int boundaryIndex); TectonicCellInfluence GetInfluence(int cellId). |
| readonly record struct TectonicPlate | byte PlateId; int SeedCellId; int CellCount; float GrowthCost. |
| readonly record struct PlateMotion | double DirectionDegrees; double SpeedCmPerYear; calculated TectonicVector Velocity (get only). |
| readonly record struct TectonicVector | double X; double Y. |
| enum TectonicInteractionKind | Explicit values Quiet=0, Convergent=1, Divergent=2, Transform=3, Mixed=4. |
| readonly record struct TectonicBoundary | int FirstCellId; int SecondCellId; byte FirstPlateId; byte SecondPlateId; TectonicVector Normal; float SignedNormal; float SignedTangent; TectonicInteractionKind Kind; calculated float Convergence, Divergence, Shear. |
| readonly record struct TectonicCellInfluence | uint DistanceToBoundary; float Compression; float Extension; float Shear. |

Consumer path: obtain inputs.GetLayerData(Tectonics) in a later stage (or a
completed context result in LAB), reconstruct the validated Grid from its real
descriptor, then call TectonicData.FromLayerData. Retain/reuse a validated view
rather than repeatedly validating all N cells in a render loop. Owner/plate
queries are O(1); boundary row decode is O(1); one-time full validation is
O(N+E), plus connectivity traversal. No full-world copy is made by the view.

FromLayerData verifies stage=Tectonics, runtime type=LayerData<uint>, supported
schema/revisions/features and exact consistency with Grid. It validates
ownership/connectivity, plate statistics, required features and boundaries/
influences according to the active schema. Unknown algorithm revisions must
reject interpretation rather than silently use another profile. View validation
checks shape/ranges, connectivity, the complete edge set, projected components
and classification, and optional boundary distance using multi-source BFS.
Legacy decoding does not rerun partition randomness or an Influence envelope;
the integrated trust boundary below validates the real full fields.
Correct influence amplitudes depend on the validated builder and independent
T09 oracle; finite nonnegative values alone do not prove that physical/model
semantics are correct. No hidden generation is performed by a data accessor.

Errors: null arguments -> ArgumentNullException; malformed input, wrong
stage/type/schema, nonfinite values or incompatible Grid -> ArgumentException;
invalid CellId/PlateId/boundary index -> ArgumentOutOfRangeException.
For optional queries, validate the supplied index first, then throw
InvalidOperationException when the feature is unavailable. B has zero
BoundaryCount; no valid boundary index exists, so GetBoundary rejects any index.
No mutable partial view escapes on a validation failure.

Execute rejects null/wrong-stage inputs using CORE's existing argument policy.
Malformed/mismatched Grid or invalid generated content returns an English
LayerExecutionResult.Failed diagnostic before success; unexpected ordinary
exceptions are handled as Failed by the real orchestrator. CORE checks stage
identity, not tectonic schema: semantic validation is the layer's responsibility.

Old views remain stable historical observations after RebuildFrom(Tectonics)
or Grid. New context lookups expose no invalidated data. Mutating a private
source array after LayerData construction cannot alter its copied payload.
No reader calls execution, modifies progress or consults a global cache.

## Integrated schema 2

## Word layout

All offsets and counts below are uint-word units. Floats use IEEE-754 binary32
bits, existing doubles retain their low/high words. Preserve the existing
canonical zero rule. Let N be the accepted Grid CellCount and B the exact number
of canonical unlike-owner edges. All products and sums are checked in `long`
before narrowing, indexing or allocating.

| Section | Offset | Words |
| --- | --- | --- |
| Header | 0 | 32 |
| Fourteen plate records | 32 | 14 * 8 = 112 |
| Packed owners | 144 | ceil(N / 4) |
| Existing boundary records | 144 + ceil(N / 4) | 5B |
| Influence | BoundaryOffset + 5B | 4N |
| Mantle | InfluenceOffset + 4N | 4N |
| Dynamics profile | MantleOffset + 4N | 12 |

TotalWordCount = ProfileOffset + 12 exactly; no overlapping sections, gaps or
trailing words. Existing plate, owner and boundary row encodings do not change.
The new per-cell sections use **eight words / 32 bytes per cell**, in addition
to packed ownership and sparse boundary records.

Header words 0..22 retain their existing roles, with these schema-2 values:
1 = schema 2; 2 = features 31; 13 = InfluenceOffset; 14 = InfluenceStride 4;
15 = total words; 16 = R revision 2; 17 = M revision 1; 18 = Influence revision;
21 = effective radius float bits; 22 = cutoff float bits. Words 19/20 retain
the frozen M thresholds. Words 3..12 retain Grid, plate and boundary metadata.

Only schema 2 assigns the following formerly reserved words:

| Header word | Meaning |
| --- | --- |
| 23 | MantleOffset |
| 24 | MantleStride = 4 |
| 25 | Mantle numeric revision |
| 26 | ProfileOffset |
| 27 | ProfileWordCount = 12 |
| 28..31 | Reserved, zero |

Influence and mantle revisions must be positive, explicitly supported and tied
to frozen profiles. Approved Influence and Mantle numeric revisions are both 1; see profiles.md.

## Per-cell values and units

Influence row: `[DistanceToBoundary, Compression, Extension, Shear]`.
Distance is uint graph steps to the nearest endpoint of any boundary; endpoints
have distance zero. It is not the radius of the strongest source. The three
finite nonnegative floats are cm/year-equivalent kinematic diagnostics, not
stress or terrain height. They may coexist and cannot exceed the maximum
source amplitude in their respective channel. Gaussian radius and cutoff are
global metadata; a redundant per-cell reach value is unnecessary.

Mantle row for approved model A:
`[Potential, FlowX, FlowY, SignedVertical]`. All four are finite dimensionless
diagnostics, not cm/year, temperature or pressure. Potential lies in [-1,1].
Flow X points east and Y south in accepted flat-grid coordinates. Positive
SignedVertical means upwelling, negative means downwelling. Accessors derive
`Upwelling = max(0, SignedVertical)`, `Downwelling = max(0, -SignedVertical)`
and vector magnitude without storing duplicate fields. This represents one net
vertical value, not simultaneous subcell upward and downward flows.

Potential is authoritative for reconstructing paired edge fluxes; cached X/Y
and vertical fields provide O(1) downstream queries. Their ideal component
bound is 12 (degree at most six, potential difference at most two). This is a
derived model bound, not a physical cap. The frozen profiles document the exact
evaluation order and outward-rounded error budgets used for stored values and
global residuals. No arbitrary epsilon is approved.

## Integrated twelve-word profile

| Relative word | Encoding and constraint |
| --- | --- |
| 0 | uint MantleModelKind = 1, graph-potential model A |
| 1 | uint broad periodic frequency, positive |
| 2 | uint regional frequency, greater than broad frequency |
| 3 | float boundary-potential weight, nonnegative |
| 4 | float broad-potential weight, nonnegative |
| 5 | float regional-potential weight, nonnegative; sum of weights positive |
| 6 | float positive kinematic reference, cm/year-equivalent |
| 7 | uint mantle seed-policy revision |
| 8 | uint Influence radius-policy revision |
| 9 | float positive radius fraction rho |
| 10 | float positive minimum radius in graph steps |
| 11 | Reserved zero |

All floats must be finite. Header radius must agree with the canonical
float computed from this profile and accepted Grid dimensions. Supported
revisions must identify exact approved parameter values, not arbitrary tuning
accepted merely because it is finite. Model kind 1, seed-policy revision 1 and radius-policy revision 1 are approved;
the exact fixed parameter values are specified in profiles.md. Cutoff is header word 22.
E1 audit MINOR-02 clarification: radius and cutoff must both be finite and
strictly positive. Compute their product and its ceiling with checked
representability before narrowing to an integer, then cap traversal at N-1.
Reject nonfinite products or an unrepresentable integer reach with
OverflowException; reject invalid inputs before allocating a table. No numeric
cutoff interval is approved; historical limits must not become implicit defaults.
Choosing mantle alternative B requires a separate profile/layout review before
implementation; do not add a speculative generic solver parameter section.

## Immutable typed access

Implemented value-only accessors on `TectonicData`:

```text
bool HasInfluence; bool HasMantle;
uint InfluenceRevision; uint MantleRevision;
TectonicCellInfluence GetInfluence(int cellId);
MantleConvectionCell GetMantle(int cellId);
```

`TectonicCellInfluence` is a readonly value containing uint boundary distance
and three floats. `MantleConvectionCell` is a readonly value containing the four
stored floats and derived scalar properties above. A readonly profile value
exposes published revisions/parameters. Existing owner/plate/motion/boundary
accessors retain their contracts. Validate CellId first; an otherwise valid
query for an absent legacy feature throws `InvalidOperationException`.

Retain the immutable LayerData buffer and Grid view; do not escape arrays,
mutable spans, builders or context mutators. Do not regenerate partition,
noise or mantle in accessors. LayerData's existing defensive copy remains the
publication boundary; its constraints and ownership remain unchanged.

## Validation and malformed data

Reject wrong stage/type, unknown schema/features/revisions, request/Grid size
mismatches, invalid section arithmetic, non-exact lengths, nonzero reserved
words and unsupported profile values before using offsets. Preserve all
current R/M ownership, connectivity, count, ordering and projection checks.
Reject NaN/infinity, negative deformation, noncanonical zeros, invalid distances
and mantle values inconsistent with the declared numeric policy.

Recompute nearest-boundary distance through accepted Grid neighbors. Validate
stored mantle fluxes against stored Potential in fixed canonical edge order;
the production validator recomputes this O(N+E) calculation, but
must not rerun partition/noise generation. The separate global circulation
check uses E3's derived error budget. Range checks alone do not prove Gaussian
propagation: E2 tests require an independent all-source reference, exact stored
float comparisons and controlled seam/polar fixtures. The integrated checked decoding boundary performs full-field
Gaussian recomputation against the frozen policy, comparing stored words. This can double propagation work for a new
candidate; include it in benchmarks. Cache the validated immutable view, never
rerun validation per accessor/frame. Any future trusted-builder shortcut needs
an explicit proof/review of which boundary replaces this check; it is not part
of the approved implementation.
Any builder/validation exception fails the candidate before publication, leaving
earlier Grid and historical immutable results intact under existing CORE rules.

## Compatibility and memory

Legacy schema-1 features 1 and 7 remain readable without rewriting buffers;
reserved feature 15 does not become a supported legacy format. Preserve all
fifteen original B and fifteen original M complete vectors. New integrated
buffers necessarily differ in header, length and added sections. Regression
tests must explicitly project their unchanged R/M prefix into canonical legacy
headers/lengths and compare every old word, while keeping new schema-2 goldens
separate. Do not replace P0, R, M or CAL01 historical evidence.

Payload bytes = **624 + 33N + 20B** (accepted sizes have N divisible by four).
The examples below are analytical, not measured E performance:

| Size | N | Seed-0 B | Example bytes | Conservative B <= all Grid edges | Upper payload bytes |
| --- | ---: | ---: | ---: | ---: | ---: |
| Small | 20,000 | 1,870 | 698,024 | 59,600 | 1,852,624 |
| Medium | 45,000 | 2,818 | 1,541,984 | 134,400 | 4,173,624 |
| Large | 80,000 | 3,944 | 2,719,504 | 239,200 | 7,424,624 |

The immutable publication copy can temporarily coexist with its draft payload.
Illustrative reusable Influence scratch: three source floats (12N bytes),
output distance/channels (16N), visited/distance/queue ints (12N): 40N bytes.
Illustrative mantle scratch: four float fields plus three double accumulators:
40N bytes. Each is 3,200,000 bytes at Large, before object overhead, builders,
noise, existing partition queues or the final packed copy. Scheduling/releasing
private buffers can reduce overlap; these are not a measured peak-heap claim.
No per-source N-sized retained arrays or duplicate published caches are needed.
E5 measured live/retained memory, allocations and costs; no invented
acceptance threshold or hardware-independent performance guarantee.
