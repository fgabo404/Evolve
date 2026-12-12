# WG-01: Tectonics roadmap and delivery gates

This consolidates the historical four increments A-D and the separately
authorized E1-E5 extension. It changes no acceptance, algorithm or numerical
decision. Branch: world-tectonics; no merge or later-stage work is authorized
by documentation cleanup.

## Current status and authority

**Formal closure:** the project owner explicitly accepts WG-01, E5 and GATE-01
after the independent Auditor's definitive favorable verdict, communicated in
the WG-02-A authorization. INFO-02 is closed. MEM-01 and PERF-01 are closed with
the documented measurement limits. This is the authoritative current closure;
earlier pending statements below retain their historical delivery scope.

N01-N15 retain their owner-declared manual PASS provenance. N16/N17 retain the
actual programmatic storage, GL-deletion and process-exit evidence; closure does
not fabricate additional native N17 runs or physical driver-memory reclamation.
No Auditor report identifier, signature or missing manual metadata is invented.
The existing audit ZIP remains an unchanged historical evidence package.
This documentary closure preserves v0.0.56; the separately authorized WG-02-A
implementation will increment to v0.0.57 on world-landmass, created from this
closure without merging other branches.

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
| E5 | Formally closed by the owner following the definitive favorable independent audit; executed and reused evidence below retained. |
| GATE-01 | Formally closed by the owner following the definitive favorable independent audit; N01-N15 owner-declared PASS and N16/N17 technical evidence/limits retain their distinct provenance. |
| WG-01 | Formally accepted and closed by the owner; no branch merge implied. |
| INFO-02 | Closed following final independent audit and owner acceptance. |
| MEM-01 / PERF-01 | Closed with documented limits: no exact between-checkpoint managed peak, physical GPU release or hardware-independent performance guarantee inferred. |

[Audit register](audit-fix01.md) retains the original findings and evidence
limitations and their historical dispositions. INFO-02 is now closed; MEM-01
and PERF-01 are closed with the limits retained above. OBS-01 crust classification remains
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

E5 consolidates correctness, compatibility and integrated memory/performance
evidence in the historical record below. The owner now records the definitive
favorable audit and formal acceptance. Hardware-specific timings remain
evidence, not universal thresholds. Branch integration still needs separate
authorization; this closure authorizes no merge or geographic generator.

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
| Historical audit | Preserve original D/FIX01 evidence and historical pending states; the later owner declaration establishes current N01-N15 PASS. N16/N17 and formal gate closure remain subject to review. |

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


## E5 verification record — 2026-12-02

**Authorized baseline:** `world-tectonics`, `v0.0.56`,
`dd0f54908c79319043a5913b173342b3351687e8`.
The owner expressly authorized E5 execution and this roadmap update, with no
code/profile changes, version increment, branch merge or WG-02-A implementation.
This is developer evidence for architectural review and independent audit,
not formal acceptance of E5, GATE-01 or Layer 01.

### Evidence reused from CLEAN-06

CLEAN-06 ran at `abfdf62a83d613e099046812c05c1f0df2135889` / `v0.0.56`.
The intervening WG-02 registration changes only Markdown; production code,
checks, profiles and reference data are unchanged. Sufficient checks were not
repeated solely for this documentary E5 update.

| Check | Executed CLEAN-06 evidence reused |
| --- | --- |
| Correctness | Tectonics 38/38, Laboratory 24/24, menu 16/16; complete Grid V01-V06 including 1,160,000 geometry BFS and 1,160,000 Grid API BFS comparisons. |
| Builds | All eight solution projects built in Debug and Release with zero warnings/errors; Game informational version v0.0.56 in both. |
| References | All 75 buffers and five manifests verified; four numerical profile sources match the historical normalized source lock. No regeneration. |
| Binary audit | Framework-only auditor passed 15/15 complete Mantle files, 60 logical/input bindings, 2,900,000 float words, 29 source fingerprints and malformed-stream/channel self-tests. |
| Graphics | 46 newly rendered v0.0.56 PNGs matched the pre-CLEAN04 baseline byte for byte, including Small/Medium/Large, all eight fields, selection, navigation, session recreation, zoom and compact/scale-2 scenes. GPU buffer inventories matched. |
| Documentation | 58 Markdown files, 360 local links and 40 anchor references passed at CLEAN-06. The later WG-02 registration separately passed 59 files, 362 links and 40 anchors. |

Local CLEAN-06 evidence remains outside the repository:

- Mantle: `C:/Users/fgabo/AppData/Local/Temp/Evolve-CLEAN06-Mantle-7907e96e5af84c54930f4f1a751a60ee/`
  (`environment.json`, `buffers.csv`, `bindings.csv`).
- Graphics: `C:/Users/fgabo/AppData/Local/Temp/Evolve-CLEAN06-Visual-fc57ce6266884e62a808238a2f70f91d/`
  (`comparison.csv`, `scenes/`, copied existing capture runner).
- The original local baseline/report was `output/wg-clean04-before-extended/`
  and `output/wg-clean04-visual-comparison.json`, baseline
  `81b0ed859b06bdee6fb1d820c8190d0e7996a233` / v0.0.54.

Temporary files are local evidence, not guaranteed artifacts of a fresh clone.
The [permanent audit procedure](../../../../tests/worldgen/tectonics/audit/readme.md),
[existing capture template](../../../../tests/laboratory/validation/e4-02/readme.md)
and [measurement runner instructions](../../../../tests/worldgen/tectonics/readme.md#benchmark-and-calibration-reproduction)
provide reproduction entry points. Independent audit still requires access to
the actual complete binaries/images; summaries do not replace their inspection.

### New integrated performance and memory execution

The existing `--integrated-performance` runner completed with exit code 0.
Evidence directory:
`C:/Users/fgabo/AppData/Local/Temp/Evolve-E5-Integrated-102e465deda84f48a112ad7305793fae/`.
It contains `environment.json`, 96 `timings.csv` rows, 24 `summary.csv` rows,
`memory-summary.csv` and twelve complete memory JSON traces/logs.

Environment: .NET SDK 10.0.402 / runtime 10.0.13, Windows 10.0.26300, x64,
Intel64 Family 6 Model 154 Stepping 3 (GenuineIntel), 16 logical processors;
Stopwatch frequency 10,000,000 Hz. Tiering disabled only in the measurement
process environment and restored afterward. Runs were serial after CLEAN-06;
no dedicated-machine or hardware-independent claim is made.

Method: all three sizes and seeds 0, -1, Int64.MinValue, Int64.MaxValue;
Pangea timing/memory inputs, with all-world-type correctness reused from
CLEAN-06. Each case has one warmup and three measured batches. Normal
IntegratedStage includes CORE invocation, R/M/Influence/Mantle, checked encoding
and the immutable copy. CheckedReader separately validates the published result,
including full field recomputation. Grid preparation, delegates, hashing and
row recording are outside timing/allocation counters. All measured complete
outputs matched their schema-2 reference hash. Existing runner code was not changed.

Seed-0 results, milliseconds and allocated bytes per operation:

| Size | Stage min / median / max ms | Reader min / median / max ms | Stage allocated B | Reader allocated B |
| --- | --- | --- | ---: | ---: |
| Small | 94.2841 / 94.7929 / 95.2539 | 32.9976 / 33.0020 / 33.7329 | 6,690,968 | 2,051,344 |
| Medium | 256.6492 / 258.8426 / 260.2719 | 98.2927 / 98.7886 / 102.0906 | 14,682,640 | 4,546,880 |
| Large | 561.4967 / 566.0375 / 566.2335 | 223.9517 / 228.2846 / 251.9664 | 25,180,144 | 8,030,968 |

Across the four seeds, stage medians ranged 94.2770..94.7929 ms (Small),
258.8426..267.9791 ms (Medium), and 542.0176..566.0375 ms (Large).
The checked-reader cost is additional to the stage when a consumer creates its
typed view; cache that immutable view rather than validate on every cell/frame.
No algorithm shortcut, responsiveness threshold or performance acceptance is inferred.

Memory runs used twelve fresh child processes, each with 22 forced-GC boundary
observations, including the real packed-source/defensive-copy overlap. They are
separate from timing runs. Seed-0 measurements:

| Size | Payload B | Baseline live B | Maximum observed live delta B | OS process high-water B |
| --- | ---: | ---: | ---: | ---: |
| Small | 698,024 | 271,208 | 2,041,816 | 36,904,960 |
| Medium | 1,541,984 | 274,288 | 4,526,664 | 39,743,488 |
| Large | 2,719,504 | 271,208 | 8,004,776 | 45,199,360 |

All seed-0 maximum observed live readings occurred at ImmutableCopy. Across
four seeds, live deltas ranged 2,036,632..2,041,816 B (Small),
4,526,664..4,531,944 B (Medium), and 7,993,544..8,004,776 B (Large).
These are observed simultaneous managed-live checkpoints, not an exact global
between-checkpoint peak. Frozen-builder scratch may peak between observations;
forced GC/probes affect memory behavior. OS high-water includes runtime, JIT,
code and probe overhead and is not pure managed memory. Neither allocation
totals nor these samples prove GPU-memory reclamation or leak absence.

Reproduce only the pending measurement, using a new external report directory:

```powershell
$report = Join-Path $env:TEMP ('Evolve-E5-Integrated-' + [guid]::NewGuid())
$savedTiering = $env:DOTNET_TieredCompilation
try {
    $env:DOTNET_TieredCompilation = '0'
    dotnet run --project .\tests\worldgen\tectonics\Evolve.WorldGeneration.Tectonics.Checks.csproj --configuration Release --no-build --no-restore -- --integrated-performance $report
    if ($LASTEXITCODE) { throw 'Integrated measurement failed.' }
} finally {
    $env:DOTNET_TieredCompilation = $savedTiering
}
```

### Observation disposition and Landmass contract review

| Item | E5 developer result | Remaining requirement |
| --- | --- | --- |
| E5 | Automated/binary/graphics evidence consolidated; integrated measurements executed. Verification remains partial. | Native matrix, independent audit and explicit owner acceptance; no formal closure. |
| INFO-02 | Complete binaries/hashes/decoding and 46 complete images are available from CLEAN-06; prior limited connector reading is not treated as a failed generation. | Independent Auditor must actually obtain/read the full artifacts and confirm its observation. Remains OPEN; developer execution does not remove the Auditor's access limitation. |
| MEM-01 | Twelve real simultaneous/process traces now recorded for this baseline, without changing builders or adding probes. | Exact between-checkpoint managed peak remains unproven. Independent review/owner must decide whether existing evidence suffices or authorize further profiling. Remains OPEN. |
| PERF-01 | Complete integrated stage and checked-reader timing/allocation samples measured across twelve cases; all hashes match. | Independent assessment and owner acceptance; no preapproved budget or universal threshold exists. |
| GATE-01 | N01-N15 now formally owner-declared PASS; complementary CLEAN-06 and E5 evidence retained. N16/N17 diagnostic results are recorded below. | Remaining native close/physical driver-memory limits and final audit/express owner closure. |

Static production-contract review confirms that a future Landmass executor can
use the existing GenerationLayerInputs at GenerationStage.Landmasses: it exposes
only earlier completed Grid and Tectonics buffers, immutable request metadata
and the existing deterministic stage stream. HexGridDescriptor.ToGridData
reconstructs the accepted Grid; TectonicData.FromLayerData validates the
published LayerData<uint> and exposes immutable ownership, motion, boundaries,
Influence and Mantle through typed accessors. Existing schema-1 absence checks
remain relevant; complete current production data is schema 2/features 31.
No WG-CORE or Tectonics API change is required to read these inputs. This is a
contract review, not an executed Landmass generator or approval of its future
output model. The orchestrator remains solely responsible for prerequisites,
execution, publication, failures, rebuilding and invalidation. WG-02-A stays gated.

### GATE-01 native disposition

The [N01-N17 procedure](../../../../tests/worldgen/tectonics/validation/wg01d/native-validation.md)
defines the actions; its older pending statuses remain historical. In the later
request "GATE-01: Last technical verifications", the owner formally declares
N02-N15 PASS in addition to N01. Record N01-N15 as owner-declared manual PASS,
not independently reproduced technical verification. These actions were not
repeated. No additional per-row monitor/date/capture metadata was supplied;
do not invent it or substitute developer screenshots as owner evidence.

This session exposes no `node_repl` tool required by the installed Windows
Computer Use skill (`node_repl` + `@oai/sky`); no native close-button clicks or
WM_CLOSE dispatch were automated. Isolated programmatic diagnostics below use
the actual EvolveWindow/OpenTK lifecycle, not native-input simulation. They
neither modify production code nor change the owner's already accepted rows.

| ID | Native status | Evidence available / responsible person's pending action |
| --- | --- | --- |
| N01 | PASS — owner declaration | Existing Pangea/Small/0 manual session declaration; no new native claim. |
| N02 | PASS — owner declaration | Manual Grid then Tectonics, one stage per action; not rerun. |
| N03 | PASS — owner declaration | Native N/G, repeated/held-key behavior; not rerun. |
| N04 | PASS — owner declaration | Visible fourteen-region/three-size inspection; not rerun. |
| N05 | PASS — owner declaration | Native B/V, view changes and persistent Grid; not rerun. |
| N06 | PASS — owner declaration | Interior/seam/polar selection and sidebar values; not rerun. |
| N07 | PASS — owner declaration | Wheel/right-drag/arrows/F and alignment; not rerun. |
| N08 | PASS — owner declaration | View changes and menu/LAB return without regeneration; not rerun. |
| N09 | PASS — owner declaration | Unavailable INICIAR before/after LAB; not rerun. |
| N10 | PASS — owner declaration | Resolution/control alignment checklist; no unprovided exact monitor metadata inferred. |
| N11 | PASS — owner declaration | DPI/monitor checklist; no unprovided physical setup or per-scale capture inferred. |
| N12 | PASS — owner declaration | Maximize/restore/resize with pending input; not rerun. |
| N13 | PASS — owner declaration | Minimize/restore Large; not rerun. |
| N14 | PASS — owner declaration | Focus loss during presses/dragging; not rerun. |
| N15 | PASS — owner declaration | Normal owner window/driver execution; not independently rerun. |
| N16 | PARTIAL — technical diagnostic | Current Large-to-Small logical buffer policy measured below. Retained dormant allocations are explicit; physical driver reclamation remains unverified. |
| N17 | PARTIAL — technical diagnostic | Four isolated real EvolveWindow programmatic exits returned normally, with logical GL deletion and process termination verified. Native click/WM_CLOSE dispatch and physical GPU reclamation remain unverified. |

### N16/N17 targeted technical diagnostics — 2026-12-02

Only this roadmap is changed in the repository. A diagnostic source/project
outside the repository references the existing Release DLLs (v0.0.56), uses
reflection to access internal renderer handles, and runs the actual EvolveWindow
with its normal OpenTK Run/OnUnload lifecycle in isolated hidden processes.
It performs no native-input automation and adds no production hooks. The
existing user game process (PID 26644 when observed) was left running untouched.
The temporary diagnostic build completed with zero warnings/errors after setup
corrections; production source/projects and compiled game were not changed.

Evidence root:
`C:/Users/fgabo/AppData/Local/Temp/Evolve-GATE01-1796251197692/`.
It includes `GateResourceCheckEntryPoint.cs`, `GateResourceChecks.csproj`, the
diagnostic executable, `reports/storage.json`, and `verified-lifecycle/` containing four
JSON reports, stdout/stderr logs and `process-exits.csv`. These are local
diagnostic artifacts, not guaranteed files in a fresh clone.

**N16: storage.** A real Large/seed-0 Grid and integrated Tectonics result were
rendered in MantleFlow to populate all relevant buffers. GL.GetBufferParameter
reported these logical buffer-store sizes in bytes:

| State | Grid lines | Plate fill | Boundaries | Arrows | Selection | Field colors |
| --- | ---: | ---: | ---: | ---: | ---: | ---: |
| Large flow | 7,680,000 | 11,520,000 | 63,184 | 46,464 | 0 | 5,760,000 |
| Clear session | 7,680,000 | 11,520,000 | 63,184 | 46,464 | 0 | 5,760,000 |
| Small Grid only | 1,920,000 | 11,520,000 | 63,184 | 46,464 | 0 | 5,760,000 |
| Small plates | 1,920,000 | 2,880,000 | 29,984 | 672 | 0 | 5,760,000 |
| Small flow | 1,920,000 | 2,880,000 | 29,984 | 38,400 | 0 | 1,440,000 |

ClearSession suppresses drawing (Grid vertexCount is zero) while retaining
allocated stores. Small Grid replaces only its line store; inactive tectonic
stores remain allocated with boundary/arrow draw counts zero. Small Tectonics
replaces geometry; the dormant Large color store remains until Small's colored
field is selected. That transition then replaces the color store. This is an
observed retention/replacement policy, not immediate deallocation or proof of
a leak. The selection buffer was unused in this targeted scenario. No algorithm
or buffer policy was changed to obtain different measurements.

**N17: lifecycle.** Four distinct diagnostic child processes hosted the actual
EvolveWindow. Two invoked the existing SALIR activation method programmatically
from menu/LAB; two called GameWindow.Close from menu/LAB. The LAB cases generated
Small Grid/Tectonics solely to populate owned GPU resources. Each Run returned,
the actual production OnUnload executed, renderer ownership fields were cleared,
and its stored GL handles were reset. Seven buffers (six Grid/field/overlay
stores plus the pixel renderer), six vertex arrays and one program were checked.

The shader was still current when deletion was requested: GL delete status
confirmed the pending deletion. Diagnostic UseProgram(0), BindVertexArray(0),
BindBuffer(0) and Finish released diagnostic/current bindings, after which
GL.IsBuffer/IsVertexArray/IsProgram rejected all saved names, with no GL error.
This proves deletion of logical GL objects under those diagnostic conditions;
it does not claim that the driver physically reclaimed the bytes immediately.

| Path | Diagnostic PID | Exit code | Process absent after wait | Native input |
| --- | ---: | ---: | --- | --- |
| Menu SALIR activation | 30304 | 0 | Yes | Not executed |
| LAB SALIR activation | 32744 | 0 | Yes | Not executed |
| Menu Close() | 25872 | 0 | Yes | Not executed |
| LAB Close() | 17504 | 0 | Yes | Not executed |

These processes execute production window code inside a diagnostic host; they
are not a claim that the user's existing Evolve.Game.exe was closed or that a
native title-bar close/WM_CLOSE was delivered. The storage diagnostic also
completed its own normal unload/exit successfully. No Kill was needed for these
successful checks.

**Physical memory limit.** nvidia-smi is available and identifies NVIDIA RTX
3050 Laptop / driver 592.00, 4,096 MiB total. Its per-process used_gpu_memory
returns N/A on this environment, including Evolve. RenderDoc/Nsight diagnostic
commands were not found on PATH. Windows wpr.exe is present, but GPUView/WPA/
xperf were not found on PATH and the standard Windows Performance Toolkit
directory is absent. Recorder availability alone does not provide an analyzed
per-process memory trace. Global used/free memory includes the desktop,
other applications and the user's existing game, so it cannot establish this
diagnostic's retained/freed bytes. No physical release, exact GPU peak or leak
absence is inferred from global counters, logical deletion or process exit.

To reproduce the existing temporary diagnostic without rebuilding production:

```powershell
$diagnostic = 'C:/Users/fgabo/AppData/Local/Temp/Evolve-GATE01-1796251197692'
$report = Join-Path $env:TEMP ('Evolve-GATE01-rerun-' + [guid]::NewGuid())
foreach ($mode in @('storage', 'menu-exit', 'lab-exit', 'menu-close', 'lab-close')) {
    dotnet "$diagnostic/bin/Release/net10.0/GateResourceChecks.dll" $mode $report
    if ($LASTEXITCODE) { throw "Diagnostic failed: $mode" }
}
```

For the remaining native N17 dispatch, launch the normal built game, record its
specific PID, close via SALIR and via the title-bar control separately from menu
and LAB, and record exit/timeout/diagnostics without terminating unrelated game
processes. If a profiling tool is available, capture Large-flow, clear, Small
Grid, Small plates, Small flow and native exit; inspect BufferData/DeleteBuffer/
DeleteVertexArray/DeleteProgram, process termination and per-process dedicated/
shared GPU accounting with the tool/driver's caching semantics documented.
Use a tool capable of per-process graphics memory/resource tracing, such as an
appropriately configured graphics debugger or [GPUView/ETW](https://learn.microsoft.com/en-us/windows-hardware/drivers/display/using-gpuview); availability and
scope must be verified before interpreting counters. A buffer list alone does
not establish physical controller-memory release.

No repetition of owner-approved N01-N15 is requested. Submit the consolidated
E5/INFO-02/MEM-01/PERF-01 and N16/N17 results for final independent audit. Exact
managed peak remains unproven as recorded above; physical GPU accounting/native
close dispatch remain limited. E5 and GATE-01 are not formally closed, VERSION
remains v0.0.56, and WG-02-A remains unauthorized until their explicit closure.

### Final audit evidence package and pending manual N17

The owner requests transport of the existing evidence for final independent
audit. The historical local `output/Evolve-E5-GATE01-audit.zip` contained the updated source snapshot,
all 75 original buffers/five manifests, frozen-profile and authorized source
locks, twelve complete E5 memory traces, timing/environment CSV/JSON, CLEAN-06
binary audit reports, baseline/current 46-scene graphics evidence, and N16/N17
diagnostic sources/results. No reference is regenerated and no already-approved
test is rerun to create the package. Historical logs inside the source snapshot
retain their original dates/scope; they are not new E5 executions.

The archive's README/index and SHA256SUMS identify payload paths, sizes and
SHA-256 values. The complete ZIP hash is delivered externally to avoid a
self-referential archive checksum. The package includes an explicit record of
which CLEAN-06 console results were not retained as standalone raw logs; a
later summary must not masquerade as a contemporaneous transcript. Package
integrity verification reads/hashes archive contents; it is not a rerun of the
numerical, graphics or lifecycle tests. The ZIP remains ignored local output,
not a Git artifact or a commit of this roadmap update.

The retained CLEAN-06 graphics Game DLL and the later N16/N17 Game DLL both
report v0.0.56 but have different physical SHA-256 values. Both executed copies
are retained under their respective evidence paths; version equality is not
treated as executable byte identity. No reason for the binary difference is
asserted without a reproducible build comparison. Numerical reference identity
and each execution's own measured results remain separately evidenced.

The package provides portable project references for the existing diagnostic
source, commands to build/run from the source snapshot, checksum verification,
and `tools/Complete-N17.ps1` with `N17-MANUAL.md`. The script launches the normal
game; it does not send input, terminate an unrelated process, mark this roadmap
PASS or establish physical GPU reclamation. All four manual scenarios are still
PENDING execution and evidence:

| Manual N17 case | Required action | Required record |
| --- | --- | --- |
| Menu SALIR | Launch normally and activate SALIR from the main menu. | Exact PID, normal process termination, exit code, action confirmation and logs. |
| Menu X | Launch normally and close using the native title-bar X. | Same records; do not substitute GameWindow.Close() or a forced kill. |
| LAB return, menu SALIR | Open Laboratory, create/generate a real session, return to the menu and activate SALIR. | Same records, including the actual LAB/menu path. |
| LAB X | Open Laboratory with a real generated session and close directly using the native X. | Same records, including active LAB at close. |

The responsible person records tester/date, build SHA/version, actual GPU/driver,
resolution/DPI and observations/screenshots. A timeout/nonzero exit is recorded
as failure or incomplete evidence, never silently forced into PASS. Zero exit
and process disappearance establish only those process facts; GL logical
deletion remains separately supported by the programmatic diagnostics, while
physical driver-memory release remains unverified. Final native N17 evidence,
independent audit and explicit owner acceptance remain outstanding. INFO-02,
MEM-01/PERF-01 dispositions above are unchanged. E5/GATE-01 are not formally
closed, VERSION is unchanged, and WG-02-A is not started.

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

The local output material mentioned in historical records was retired by the
owner-authorized WG-02 cleanup. Those paths are historical provenance, not
current build or audit dependencies. Frozen buffers, manifests, source locks
and the standalone Mantle auditor remain available in the repository.
