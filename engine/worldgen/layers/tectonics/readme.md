# Layer 01: Tectonic Plates

Tectonics consumes completed immutable Grid data and the generation request.
It returns one immutable candidate; WG-CORE owns publication, progress,
failure/retry, reconstruction and exclusivity. No UI, State, Saves or later-layer
dependency is introduced. World type does not alter tectonic geometry/fields.

## Current implementation

TectonicPlatesLayer executes R partition, M motions/boundaries, endpoint source
maxima, boundary distances, frozen Influence and Model-A/R0/A0 Mantle. All
private components complete and validate before a single Success result.
Failed attempts expose no partial data and preserve previously published Grid
and historical snapshots.

TectonicData reads schema 1/features 1 or 7 and normal schema 2/features 31.
It retains immutable LayerData<uint> plus HexGridData, exposes readonly typed
ownership/motion/boundary/Influence/Mantle values and rejects malformed layouts.
No mutable array escapes; per-cell access does not regenerate or validate the
whole world. Cache the checked view. See [schema 1](contracts.md) and
[implemented schema 2](e-contracts.md) for exact offsets, feature restrictions,
exceptions, arithmetic and source-identity limitations.

## Frozen numerical authorities

| Component | Authoritative document |
| --- | --- |
| R: tectonic-partition-r-v2, revision 2; fourteen connected regions | [Exact constants, compatibility and P0/CAL01 comparison](calibration.md) |
| M: tectonic-motion-m-v1, revision 1 | [Exact speed/classification and rounding policy](motion-calibration.md) |
| Influence: tectonic-influence-historical-v1, revision 1 | [Radius, inclusive cutoff, operation order and units](influence-profile.md) |
| Mantle: tectonic-mantle-balanced-historical-v1, revision 1 | [Model A/R0/A0, seeds, budgets and complete references](e3-final.md) |

E4-01's owner authorization treats these four inputs as frozen. Older candidate
or inactive-publication statements in the retained records describe their
original deliveries; no new calibration or acceptance is implied here.
The three original stage draws remain fixed; Mantle uses its separate domain.
Never silently refresh numerical vectors or dependency locks to hide a change.

## Production source responsibilities

| Files / group | Responsibility |
| --- | --- |
| TectonicPlatesLayer, TectonicData and codec | Execute one private transaction, validate/pack the complete result and expose immutable typed views. |
| TectonicGenerationProfile, generation/TectonicPartitionGenerator | Frozen R constants, seed placement and connected competitive regional growth. |
| generation/PeriodicTectonicNoise | Existing periodic multiscale sampler reused unchanged by Mantle. |
| motion/ and boundaries/ | Frozen M directions/speeds, canonical interfaces, periodic normals and stored kinematic components. |
| influence/TectonicInfluenceParameters and profile | Finite-positive stored parameters, checked reach and frozen HISTORICAL policy. |
| influence/TectonicInfluenceSources | Owned endpoint channel maxima and boundary membership, including quiet endpoints. |
| influence/TectonicBoundaryDistances | Independent nearest-boundary uint distances over real Grid topology. |
| influence/TectonicInfluenceFields | Shared bounded traversal, float kernel/products and complete validation; no mutable output escapes. |
| mantle/MantleCalibrationParameters and MantleHistoricalProfile | Validated internal parameters and exact selected model/operator/sampling/numeric identity. |
| mantle/MantleNoiseFields | Two private double signals, adapting physical Grid centers to the existing sampler with isolated seeds. |
| mantle/MantlePotentialField | Owned canonical float potential from frozen Influence and signals. |
| mantle/MantleConvectionField | Canonical paired-edge double accumulation, final float channels and derived conservation diagnostics. |

Helpers consume immutable Grid/values rather than GenerationContext mutators.
Controlled factories support independent tests, not another geographic generator.
Private measurements do not create user stages or another progress source.

## Status, evidence and pending work

A/B and C+FIX01 are owner-accepted. D was audited favorably with observations;
formal D/Layer 01 closure is not asserted. WG-01-E4 is formally closed with
observations by the owner, who declares E4-03 manual validation **7/7 PASS**.
This owner declaration is distinct from independent technical checks.
[The consolidated roadmap](e-roadmap.md) retains historical gates and current
authority. E5 and GATE-01 remain pending.

- [Headless tests and integrated memory/performance](../../../../tests/worldgen/tectonics/readme.md).
- [Experimental matrices, measurements and limits](../../../../tests/worldgen/tectonics/experiments/readme.md).
- [Historical C/D verification and graphics measurements](../../../../tests/worldgen/tectonics/validation/wg01d/readme.md).
- [Independent Mantle binary audit](../../../../tests/worldgen/tectonics/audit/readme.md).
- [Audit/native observation register](audit-fix01.md).
- [Current Laboratory controls and eight tectonic views](../../../../game/laboratory/readme.md).

Measurements retain their actual environment, samples, allocation/retention
definitions and raw data. No universal performance budget, exact between-probe
managed peak, geophysical realism or cross-platform bit identity is claimed.
INFO-02/MEM-01 remain open; PERF-01 awaits E5 assessment. Native input/DPI,
driver lifecycle and owner visual verification remain separate from offscreen
developer evidence. INICIAR remains unavailable; no other geography is generated.

## Historical A design and adaptation rationale

The following original technical sections retain historical proposal wording.
Their exact modern numerical resolutions are the frozen authorities above;
they are not instructions to restore old defaults or create a second topology.

## 2. Historical review and adaptation

Inspected `worldgeneration` at
`ef35e9f8865b02081c8f532a298a314e01091a8d`.
The requested conceptual GEvolve.Engine/World/Tectonics directory is stored
there as GEvolve.Engine/World/worldgenerationold/Tectonics/. No old classes
are copied or imported.

| Historical source | Actual behavior and recoverable idea | Required adaptation / exclusion |
| --- | --- | --- |
| TectonicPlateGenerator.cs | 16 seeds, 160 farthest candidates, shuffled growth costs, six periodic fields, warp and priority-queue growth | 14 distinct seeds, reserve seeds before competition, stable total queue order, reviewed 14-profile calibration; discard legacy RNG and fixed-16 assumptions. |
| PlateBoundaryMap.cs | Canonical unlike-owner edges using first ID < second ID; multi-source boundary-distance BFS | Accepted Grid neighbors, immutable word sections; remove LandmassState, escaped bool/ushort arrays and unproven ushort distance bound. |
| PlateMotionGenerator.cs | Separate historical random stream; uniform direction and speed interval | Stable local stream from CORE, finite value records; do not inherit old settings/state dependencies or default speeds as approved physics. |
| TectonicMotionGenerator.cs | Seam-aware normal, relative velocity, five classes, maximum Gaussian envelope, interior anchor | Retain projection/sign semantics and optional anchor; remove hardcoded 16 validation and unconditional per-boundary-source stress BFS. |
| LandmassGeneration/Shared/PeriodicNoise.cs | X-periodic value lattice, cubic interpolation, three octaves, amplitude halving; open Y | Specify fixed integer hash widths/overflow, 64-bit seed adaptation and periodic warp; no dependency on LandmassGeneration. |
| LandmassGeneration/Shared/HexTopology.cs | Cached six-neighbor array and counts | Use HexGridData queries; no duplicate adjacency cache or legacy HexGrid graph. |
| Definitions/WorldGeneration/Configuration/TectonicMotionSettings.cs; State/World/TectonicMotionState.cs | Clockwise map direction, cm/year, threshold categories, mutable field arrays | Preserve explicit diagnostic units; remove State/JSON/mutable publication dependencies and unreviewed defaults. |

Historical motion fields are explicitly kinematic diagnostics, not pascals,
forces, uplift or a spherical plate-rotation model. Source review does not
establish physical realism or claim execution of historical tests.

## 3. Determinism and profile ownership

Use only the existing DeterministicStageRandom (splitmix64-stage-v1).
Proposed local stream rule: consume exactly three inputs.Random.NextUInt64
values in partition/noise/motion order; construct one local instance per value.
Reserve all three draws in B before C exists, so C cannot change the partition's
random sequence. Version the call order and domains under the layer revision.
No CORE extension, System.Random, seed truncation to int, process hash or clock.

Bounded integer n > 0: reject ulong draws below (-n mod 2^64) mod n, then
reduce modulo n, using explicit unchecked unsigned arithmetic.
Uniform u in [0,1): upper 53 bits times 2^-53. Noise hash widths, overflow and
domain separation need fixed B vectors; no legacy implicit hash behavior.

Iterate ascending CellId/PlateId and canonical HexDirection. Priority keys
compare (accumulatedCost, plateId, cellId, enqueueSequence) lexicographically,
not PriorityQueue stability. Require finite positive step costs; reject
non-finite accumulated costs and checked sequence overflow.

Keep tunables in an internal validated algorithm profile; do not extend
WorldGenerationSettings or invent another enum/catalog. Changing numeric
profiles changes the algorithm revision. Ignore Request.WorldType deliberately.
Reproducibility is for equal inputs, revisions and supported numeric/runtime
policy; cross-runtime/platform floating-point equivalence needs D evidence.

## 4. WG-01-B partition algorithm

1. Select the first seed from the partition stream. For each later ID sample
   unused cells, maximize minimum Grid.GetDistance to existing origins, and
   resolve equal scores by smaller CellId. If a sample finds no unused cell,
   scan unused CellIds with the same score/order. No arbitrary separation floor.
2. Reserve all 14 distinct origins as owned before enqueueing their neighbors.
   This guarantees nonempty plates, including slow profiles.
3. Assign positive varied growth costs, deterministically shuffled across IDs.
   A candidate 16-to-14 adaptation interpolates legacy sorted log costs at
   positions k*15/13 for k=0..13, then exponentiates. This retains the old range
   without simply discarding small-plate profiles; B calibration remains pending.
4. Compute broad/medium/fine pairs of periodic multiscale fields on x/C, y/R,
   with per-plate pair rotations and periodic domain warp. Noise stays periodic
   in X and open in Y; sample outside Y when warped, never wrap/clamp polar
   topology. Warp(x+C,y)=warp(x,y) preserves the composed period.
5. A private owner buffer starts at sentinel 255. The queue holds candidates
   reached from owned neighbors. Pop in total order, skip already-owned cells,
   claim and expand only through real Grid neighbors. Add the plate cost times
   a bounded strictly positive resistance derived from its rotated fields.
6. Validate all invariants before packing/publishing. No post-growth relabeling
   that disconnects regions, erases seeds or silently retries for aesthetics.

Connectivity follows by induction: each claimed cell has an already-owned
neighbor of the same plate. Connected finite Grid and finite positive costs
allow full coverage. This is competitive connected growth, not a proof of
globally optimal independent per-plate Dijkstra regions.

Periodic seam tests compare fields at x and x+C, including warped/negative
coordinates; columns 0 and C-1 are distinct neighboring samples, not identical
samples. Geography/adjacency still comes exclusively from Grid.

Nonempty regions alone imply unequal counts here because none of 20,000,
45,000 or 80,000 is divisible by 14. That does not demonstrate useful diversity:
B must report sorted area fractions/spread across sizes and representative
seeds. No unapproved minimum-area fraction, fixed quota or hidden retry loop.
Inadequate diversity requires explicit profile review.

Expected partition cost is O(14^2*K) seed distance queries plus O(N) field
evaluation for a fixed band count and O(E log E) competitive frontier work.
Fallback seed scans add O(14^2*N) only when candidate sampling cannot supply an
unused cell. Boundary collection is O(E), with O(B log B) canonical sorting.

## 5. WG-01-C boundaries and motion

Enumerate all real unlike-owner neighboring pairs with firstCellId <
secondCellId, then sort lexicographically. Emit each once. Derive PlateIds from
ownership; do not store another cell-owner table or add seam/polar cells.

Direction is finite in [0,360), 0 degrees east/+X and 90 south/+Y, clockwise
in map coordinates. Speed is finite and nonnegative in proposed cm/year;
zero-speed direction canonicalizes to zero. No physical cell length, spherical
rotation, timeline or approved empirical speed interval is implied.

Compute the unit normal n from first cell to its neighbor using accepted
flat-top centers and the nearest periodic X image; keep Y bounded. Use double
precision normalization, never longitude differences or floating-point neighbor
search. Set tangent t=(-n.Y,n.X), dv=velocity(secondPlate)-velocity(firstPlate).

- signedNormal=dv dot n; negative means closing, positive opening.
- signedTangent=dv dot t.
- convergence=max(0,-signedNormal), divergence=max(0,signedNormal),
  shear=abs(signedTangent).

Project in double, store finite float components and canonicalize signed zero.
Classify using those stored values and stored thresholds, not a different
precision computation hidden from consumers. With axial=abs(signedNormal),
shear as above, max=max(axial,shear), min=min(axial,shear), A>=0, 0<M<=1:

1. Quiet if max<=A.
2. Mixed if min>=A and min>=M*max.
3. Otherwise Transform if shear>axial.
4. Otherwise Convergent if signedNormal<0, else Divergent.

This precedence defines equality. Reversing endpoints reverses dv, n and t
together, leaving projections/class invariant and swapping endpoint identities.
Preserve components for Layer 02/03; a category alone loses useful information.
No subduction polarity, final crust type, sea level or uplift is assigned here.


## 8. Planned independent validation matrix

This is the original A validation matrix. The applicable B subset is now
executed in tests/worldgen/tectonics/ as detailed in section 10 and the test
readme; C/D entries remain planned. Tests call production code and use only
test-local downstream executors. Keep accepted Grid and LAB/menu regressions.

| ID / gate | Invariant | Independent oracle / adversarial evidence |
| --- | --- | --- |
| T01 / B | N owners in 0..13; all 14 present; seed retained | Exhaustive histogram/sum and seed fixtures; reject sentinel, missing/duplicate seed or wrong count. |
| T02 / B | One connected component per plate | Flood-fill by test-owned odd-column Offset adjacency/wrap, not growth logic; reached counts equal owner histogram on all sizes. |
| T03 / B | Seam/pole topology, Grid unchanged | Independent seam/polar fixtures; retain original descriptor/reference and compare all IDs/neighbors/geographic values; Grid regression suite. |
| T04 / B,D | Determinism and continent-type independence | Signed/extreme/zero seeds, all sizes/types; canonical word equality across fresh contexts, retry, RunNext/Until/All and rebuild. Variation across seeds is evidence, not a universal no-collision rule. |
| T05 / B | Weighted competition, profiles, periodic fields | Hand-worked equal-priority frontier; RNG/hash vectors; x versus x+C including warped/negative samples; distinct origins; report area distributions with justified numeric tolerances. |
| T06 / B,C | Safe schema and immutable data | Invalid stage/type/version/flags/lengths/offset arithmetic/padding/owners/nonfinite values; mutate source before/after LayerData copy; no mutable refs escape; view remains stable after rebuild. |
| T07 / C | Exactly all canonical real unlike-owner edges | Independent adjacency set equality; sorted pairs, no duplicates, self/reversed/non-neighbor pairs; seam and both poles. |
| T08 / C | Finite motion, signs and five classifications | Hand-worked aligned/opposed/parallel/identical velocities; seam normal; endpoint reversal; zero speeds and exact threshold/mixed ties. Do not reuse production projector as oracle. |
| T09 / C | Optional distance/influence fields | Independent multi-source distances and small all-source max-Gaussian oracle with unequal amplitudes/cutoffs; source-order independence; reject absent-field queries. |
| T10 / B,C,D | Real CORE lifecycle | No Tectonics before Grid or running partial data; inject validation failures/exceptions/wrong-stage candidates; preserve Grid and retry stream; suffix invalidation, historical snapshots and exclusivity/reentrancy. |
| T11 / D | Memory/performance/dependencies | All presets/seeds; generation/query times, frontier peak, allocation/copies, optional spread scaling; environment/warmup/repeated batches, no invented thresholds; no UI/State/GPU dependencies. |
| T12 / C,D | Real LAB integration/regressions | C authorization only; display completed real data and unavailable channels honestly; preserve Grid/menu, native input/DPI/GPU and retention observations; INICIAR stays unavailable. |

Historically, A executed source/history/contract and document/link/scope review
plus git diff --check only. It created no test project, generator or benchmark
and ran no builds or automated/GUI tests for its documentation-only delivery.
The B execution evidence is separate below. Neither delivery claims independent
acceptance or geological validation from developer checks alone.
