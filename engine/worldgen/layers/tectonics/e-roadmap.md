# WG-01: Tectonics roadmap and delivery gates

This consolidates the historical four increments A-D and the separately
authorized E1-E5 extension. It changes no acceptance, algorithm or numerical
decision. Branch: world-tectonics; no merge or later-stage work is authorized
by documentation cleanup.

## Current status and authority

| Increment | Recorded status and scope |
| --- | --- |
| A / B | Formally owner-accepted, as communicated in the C authorization; frozen fourteen-plate R revision 2. |
| C + FIX01 | Formally accepted at v0.0.40; approved M revision 1 and always-visible Laboratory Grid. |
| D / D-FIX01 | D delivered at v0.0.41 and audited favorably with observations according to the owner's FIX01 request. Follow-up does not establish formal D/Layer 01 closure. |
| E1 | v0.0.43 design baseline accepted in the E2-CAL01 authorization. Historical reuse and integrated contracts are preserved. |
| E2 | CAL01 acceptance with observations communicated by the owner; HISTORICAL Influence selected for FINAL. Later E3 authorization designates R/M/Influence frozen inputs. |
| E3 | Model A CAL01/CAL02 comparisons retained; FINAL delivers historical BALANCED R0/A0, followed by FIX01 verification. E4-01 authorization explicitly treats all four profiles as frozen. Earlier candidate/pending statements retain their historical meaning. |
| E4-01 | Implemented at v0.0.50: one atomic schema-2/features-31 result and schema-1 reading. E1 MINOR-01 implemented; included in the owner's formal E4 closure with observations. |
| E4-02 | Implemented at v0.0.51: eight published-data Laboratory views and stage-specific diagnostics for E4-01 MINOR-01; included in the owner's formal E4 closure with observations. |
| E4-03 | Manual validation: **7/7 PASS**, declared by the project owner. This is owner-reported manual evidence, not independently executed technical checks. |
| WG-01-E4 | Formally closed with observations by the project owner, as communicated in the WG-CLEAN-01-FIX01 authorization. No new independent audit verdict or technical execution is asserted. |
| E5 | Comprehensive verification remains pending and requires separate authorization. |
| GATE-01 | Partially open: N01 owner-declared PASS; N02-N17 PENDING. No native/DPI/GPU or final Layer 01 closure. |

[Audit register](audit-fix01.md) retains the original findings and evidence
limitations. INFO-02/MEM-01 remain OPEN; PERF-01 has developer measurements but
its comprehensive assessment remains for E5. OBS-01 crust classification remains
downstream. Historical OBS-04 disabled-propagation statements describe A-D;
E2/E4 explicitly authorized frozen Influence, not optional public controls.

The historical Grid reference is v0.0.35,
503b3ec41a89b9f54cb47dede9f92506123b6a23, described as formally closed in the
original tectonic roadmap. Grid's own retained roadmap still records D pending
and E not started. This discrepancy is preserved for owner reconciliation;
CLEAN-01 neither alters Grid decisions D01-D11 nor invents acceptance.

## Implemented contracts and next gates

R partition → M motion/boundaries → Influence → Mantle executes inside one
TectonicPlatesLayer.Execute call. Validation and one immutable candidate precede
CORE publication; no additional stage or coordinator exists. Schema-1 features
1/7 remain readable; normal output is schema 2/features 31. See
[contracts](e-contracts.md) and [technical guide](readme.md).

[Laboratory E4-02](../../../../game/laboratory/e4-02.md) reads actual published
values, with always-visible Grid, shared camera/selection and unavailable
INICIAR. Offscreen evidence does not close native input/DPI/resource gates.
No active WorldState, saves or downstream geography is implemented.

The owner reports E4-03 manual validation **7/7 PASS** and formally closes E4
with observations. Earlier delivery-time pending/unauthorized statements in the
historical reports retain their original scope and are superseded for current
E4 status by this declaration. Owner manual validation, developer automated/
offscreen evidence and independent technical verification remain distinct.
The declaration does not close INFO-02/MEM-01, E5, GATE-01 or Layer 01, and does
not independently establish physical GPU reclamation or resolve the historical
native checklist.

E5 must consolidate correctness, compatibility, integrated memory/performance
and native evidence, submit independent audit findings and obtain explicit
owner acceptance. Hardware-specific timings are evidence, not universal
thresholds. No remaining gate is silently passed; closure and branch integration
need separate authorization.

## Compatibility matrix

| Protected baseline | Required evidence in later increments |
| --- | --- |
| R partition revision 2 | Same 14 owners/seeds/costs, connected regions, complete original B vectors and all 75 archived R cases. |
| M motion revision 1 | Same directions/speeds/thresholds, boundaries/classes and all 75 M cases; preserve fifteen complete M buffers. |
| Existing random policy | Exactly three original input draws; new mantle domain separated without shifting those draws; new stream vectors reviewed separately. |
| Legacy schema 1 | Ownership-only 1 and motion/boundary 7 remain readable; original thirty complete vector files retained unchanged. |
| New integrated schema | Explicit schema 2, full feature set, checked offsets and new vectors; legacy prefix projections compare all R/M words without pretending the complete new buffer is byte-identical. |
| Grid / WG-CORE | No algorithm/API change, same Grid IDs/topology/dimensions and existing BFS comparisons; same atomic lifecycle, progress and exclusivity tests. |
| Laboratory/menu | One window, unchanged navigation/camera/selection/always-visible Grid and unavailable INICIAR; no active world or saves. |
| Downstream layers | Read-only forward inputs only; no landmasses, height, crust, landforms or reverse dependencies implemented here. |
| Historical audit | Preserve D/FIX01 evidence and GATE-01: N01 owner-declared PASS, N02-N17 PENDING; E start does not resolve them. |

## Planned executable test matrix

These were **future requirements at E1**. The consolidated experiment record's actual executed subset
is identified in the test documentation; the matrix itself is a requirement, not a claim of execution.
Fixtures use approved real Grid sizes and controlled sparse source fields;
do not add tiny production MapSize values merely to simplify an oracle.

| ID | Check / independent oracle | Increment |
| --- | --- | --- |
| E-T01 | Endpoint source max from stored M components; coexisting channels, shared endpoints, zero-source fields and no crust/plate barrier. | E2 |
| E-T02 | All-source Gaussian reference with independent Grid BFS; exact float operation policy, final shell/cutoff and strongest-farther-source case. | E2 |
| E-T03 | Source permutations yield same complete field; seam routes/polar clipping, nearest-boundary distances independent of amplitude. | E2 |
| E-T04 | Invalid/nonfinite profile inputs, arithmetic overflow, radius metadata, exact distance and corruption rejection; no fake partial features. | E2/E4 |
| E-T05 | Model-A potential and paired flux reference, periodic noise, broad/regional scales, polar boundaries, ideal bounds and derived rounding budgets. | E3 |
| E-T06 | Controlled divergent/convergent forcing and intraplate anomalies; zero/noise-only cases; deterministic isolated stream and no M feedback. | E3 |
| E-T07 | One real CORE publication or none: failure injected at each module and codec, retry, rebuild, stable historical views and concurrent/reentrant rejection. | E4 |
| E-T08 | Exact layout/length/features/revisions, malicious offsets, NaN/infinity, reserved words and malformed rows; no mutable references escape. | E4 |
| E-T09 | R/M full legacy projection, all original vectors and archived cases, unchanged accepted Grid/CORE contracts. | E2-E5 |
| E-T10 | Repeated Small/Medium/Large runs and world types; raw elapsed/allocation/retained-memory evidence, warmup/batches/runtime/hardware; isolate operations and harness cost. | E2-E5 |
| E-T11 | Switch every LAB view without generation, preserve CellId/camera, visible Grid, correct units/legends, legacy absent-feature handling and unavailable INICIAR. | E4/E5 |
| E-T12 | Native input/DPI/resize/minimize/restore/close and GPU buffers across all sizes; distinguish offscreen evidence from owner/native confirmation. | E4/E5 |


## Historical A-D increments

Historical record consolidated from [the baseline document](https://github.com/fgabo404/Evolve/blob/b0efc80612ab327764549b09277e9b8784d2bbde/engine/worldgen/layers/tectonics/roadmap.md). Its delivery dates, measurements and pending decisions describe that increment, not new CLEAN-01 execution or acceptance. Later authorizations are recorded in the current roadmap.

### Delivery increments (four total)

#### WG-01-A — Contracts and historical adaptation design

- Specify compact immutable tectonic data, exact published `LayerData<T>` representation, plate records and stage inputs without changing WG-CORE.
- Review the legacy tectonic algorithm and identify reusable formulas, topology adaptations, deterministic stream boundaries and memory risks.
- Specify 14-plate invariants, interfaces, parameter constraints, test oracles and implementation boundaries before writing production logic. Historical numeric values remain unapproved calibration proposals.

**Documentary delivery:** [readme.md](readme.md) records historical source review,
deterministic weighted growth, 14-seed connectivity guarantees, motion formulas,
parameter decisions, stress-propagation risks and planned tests T01–T12.
[contracts.md](contracts.md) defines one LayerData<uint> word buffer with a
checked schema and immutable typed view, proposed public/internal signatures,
future file layout and calculated memory bounds. No CORE extension, C# source,
test project or algorithm is implemented. Baseline v0.0.36 at
cdb00c3a6689d1e06fb25012b336b9a6a2da744d; delivery v0.0.37.

**Gate A:** the owner identifies the WG-01-A design as approved in the B request.
The referenced audit observations remain tracked; no new audit verdict is invented.
Source/history/contract, link/scope review and git diff --check are A evidence;
no builds or automated/GUI tests executed for documentation-only changes.

#### WG-01-B — Fourteen-plate partition and CORE integration

- Implement farthest-candidate seeds, varied growth profiles, periodic domain-warped multiscale noise and competitive connected growth on real `HexGridData`.
- Ensure 14 nonempty connected regions, full unique cell assignment, deterministic replay, legal seam/pole neighbors and varied region sizes.
- Publish ownership-only schema features through the existing stage executor and orchestrator; exercise failure, retry, prerequisites and invalidation without creating a second generator. Resolve the numeric partition profile and fixed compatibility vectors before B publication; no motion or fake boundary data.

**Gate B:** exhaustive correctness/integration checks, independent audit and owner acceptance.

**B delivery:** schema-1 Ownership result and independent headless checks
implemented. R selected explicitly by the owner after CAL01; exact cost words
and constants frozen as tectonic-partition-r-v2 (revision 2), with 15 complete
production buffers and equivalence checks against all 75 archived R cases.
10/10 tectonic groups, Grid/LAB/menu regressions and Release builds passed.
[calibration.md](calibration.md) retains P0/CAL01 evidence and final measurements.
OBS-03 numeric calibration closed; OBS-01/02/04 remain deferred as documented.
No increment acceptance, C/D development or merge is implied.

#### WG-01-C — Motions, boundaries and Laboratory display

- Assign deterministic per-plate directions and speeds; detect unique inter-plate edges and classify relative convergence, divergence, transform, mixed and quiet interactions.
- Determine and validate useful distance/stress influence fields; resolve units, speed/threshold calibration and measure propagation expense before adopting the legacy implementation. Optional influence output remains unavailable unless its semantics and cost are accepted; boundary kinematics alone must not masquerade as computed fields.
- Add a Laboratory view of the **real published** 14-plate map, boundaries, motion and selected-cell information without changing the normal `INICIAR` behavior.
- Preserve current LAB Grid display and accepted rendering contracts; native GPU/DPI caveats remain recorded.

**Gate C:** tectonic physics/geometry and LAB regression checks, visual review, independent audit and owner acceptance.

**C delivery:** the owner selected exactly M and the policy in
[motion-calibration.md](motion-calibration.md). Motion revision 1, schema 1,
flags 7; Influence disabled. [Consolidated C evidence](../../../../tests/worldgen/tectonics/validation/wg01d/readme.md#historical-c-delivery) records real motion,
complete unique interfaces, immutable publication, Laboratory display, fifteen
new complete M vectors, preservation of all fifteen B buffers, exact agreement
with 75 M cases, 15/15 tectonic groups and regressions. OBS-02 numerical policy
closed for delivery. C + FIX01 were subsequently formally accepted at v0.0.40.
The later D authorization is verification-only; no broader fixes or merge is implied.

#### WG-01-D — Full verification and final closure

- Verify all three sizes, deterministic seeds, 14 connected regions, boundary pairs, interactions, CORE lifecycle and LAB behavior.
- Benchmark generation, queries, allocations, stress propagation and large-map rendering as evidence, with no invented pass/fail thresholds.
- Independently audit the complete layer, reconcile observations and present WG-01 for formal owner closure.

**Gate D:** favorable independent audit and **explicit owner acceptance**. Branch integration requires a separate authorization.

**D evidence:** [Consolidated D evidence](../../../../tests/worldgen/tectonics/validation/wg01d/readme.md#historical-d-verification) maps all requirements to
executed checks, frozen vectors, CPU/query/memory and real offscreen GL metrics.
Tectonics 16/16, Laboratory 19/19, menu 16/16, complete Grid regressions and
Release builds pass. No production algorithm/profile/LAB change was made.
No blocking functional defect was found in the executed scope. The subsequent
favorable audit with observations is recorded in [audit-fix01.md](audit-fix01.md).
N01 is PASS by owner declaration; N02–N17 remain PENDING for native confirmation.
No formal D acceptance or Layer 01 closure is claimed. Influence remains absent
and unbenchmarked, pending a future decision.

### Governance

**Separate authorized E1 extension:** the owner requested documentation for
integrated dynamics at baseline v0.0.42. The [five-increment E roadmap](e-roadmap.md)
preserves the four historical increments above. E1 and E2-CAL01 were delivered;
the separately authorized [E2-FINAL](../../../../tests/worldgen/tectonics/experiments/readme.md#influence-final) is submitted for review.
Subsequent [E3-CAL01](../../../../tests/worldgen/tectonics/experiments/readme.md#mantle-cal01) authorizes private Model A calibration
only; E3-FINAL and E4/E5 remain unauthorized. Frozen R/M/Influence and normal publication remain unchanged;
this extension does not close GATE-01 or accept D/Layer 01.

- Architect specifies; Dev implements only an authorized increment; independent Auditor reviews; owner accepts.
- Every authorized repository-changing commit increments root `VERSION`, and reports an English commit message plus its full SHA.
- A/B and the FIX01 baseline are accepted; R and M are frozen. D is explicitly authorized for verification, documentation and tests only. No changes to accepted production behavior, Grid, WG-CORE, State, Saves, other layers or normal creation are authorized; functional defects require separate owner authorization.
- Keep the Grid audit observations and `world-grid` history intact; do not delete or retire its roadmap.
- `world-tectonics` is a working branch based on the accepted Grid commit because `world-grid` has not been integrated into `world`. This does not authorize synchronization or merging.

**Layer responsibility:** [readme.md](readme.md)
**Data/API contract:** [contracts.md](contracts.md)
**General roadmap:** [World Generation Roadmap](../../roadmap.md)


## E1 documentary delivery

Historical record consolidated from [the baseline document](https://github.com/fgabo404/Evolve/blob/b0efc80612ab327764549b09277e9b8784d2bbde/engine/worldgen/layers/tectonics/e1-validation.md). Its delivery dates, measurements and pending decisions describe that increment, not new CLEAN-01 execution or acceptance. Later authorizations are recorded in the current roadmap.

### Scope and baseline

Authorized branch: world-tectonics. Initial HEAD:
`0e98ae43e3bca53f2104a87f7ca6f754d7fa0645`, VERSION v0.0.42, clean tree.
Delivery VERSION: v0.0.43. E1 is architecture/documentation only; no production,
executable tests, vectors or active numeric parameters are changed. No builds,
headless suites or GUI sessions were executed for E1. Prior D/FIX01 runtime
evidence remains historical evidence, not a new E1 result.

The [history review](e-architecture.md#historical-source-review) pins the legacy snapshot and actual
six source paths. Its whole-tree textual mantle search returned no matches
(expected Git grep exit 1); no historical mantle implementation was identified
in that snapshot. The [architecture](e-architecture.md) therefore labels both
mantle alternatives as new proposals.

### Documentary checks

- Initial branch, full baseline SHA, VERSION and clean-tree preconditions were
  inspected before edits.
- Local Markdown destinations in all eight affected Markdown documents were
  resolved against disk: **45 local targets, zero missing**. The new package
  uses file links, not unverified
  section-fragment links.
- Seed-zero B counts were read directly from header word 11 of each existing
  Small/Medium/Large motion vector: 1,870 / 2,818 / 3,944. No vectors were
  generated or modified. These counts support the analytical tables only.
- Payload arithmetic was checked: 624+33N+20B; seed-zero totals 698,024 /
  1,541,984 / 2,719,504 bytes. Conservative all-edge bounds are 1,852,624 /
  4,173,624 / 7,424,624 bytes. Gaussian visit bounds were checked from the
  documented integer-shell formula. These are calculations, not timings.
- Review separates current schema 1/features 7 from proposed schema 2/features
  31, retains R/M vectors and three root RNG draws, and gives all five E
  increments scope/deliverables/invariants/tests/acceptance/dependencies/risks.
- Scope inventory and whitespace are checked with Git, including the staged
  new files: **nine authorized files**, with no deletions/renames. Final
  commit/publication SHA is obtained from Git, not embedded
  recursively in the documents belonging to that commit.

### Remaining approval and evidence

E1 delivery is not independent Auditor approval. Schema 2, model A and all new
numeric/seed policies remain proposals for express owner acceptance. E2-E5
tests are planned, not implemented or passed. Gaussian full-field validation
cost and mantle floating-point budgets need later executable evidence.
GATE-01 remains partially open: N01 owner-declared PASS; N02-N17 PENDING.
No native/DPI/GPU or final Layer 01 acceptance claim is made. Stop after E1;
no E2, Layer 02 or merge is authorized by this delivery.
