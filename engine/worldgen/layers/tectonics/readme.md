# Layer 01: Tectonics

WG-01, E5 and GATE-01 are formally owner-closed following the definitive favorable
independent audit. Closure was published at f6d5168db0a2179adb2c82d484cef3d1b1b80cba.
R, M, Influence and Mantle are frozen. Grid and WorldType do not change their
accepted semantics; equivalent types share the same size/seed tectonic fields.

## Execution and ownership

TectonicPlatesLayer.Execute consumes the earlier published Grid and the existing
CORE deterministic stage stream. It computes R partition, M motion/boundaries,
Influence and Mantle sequentially in private builders, validates complete content
and returns one immutable candidate. CORE alone publishes or records failure,
retry/rebuild/invalidation/progress. No partial schema-2 dynamics is published.
There is no second orchestrator, UI dependency, crust classification, elevation,
landmass mutation or active state/save integration.

TectonicData validates once and provides read-only typed access to actual fields.
Historical absent features throw instead of returning artificial zeros. Cache
the validated view; do not rerun generation/validation per accessor or frame.
Landmass requires all five real sections; legacy readability does not mean
legacy data satisfies that downstream prerequisite.

- [contracts.md](contracts.md): supported schemas, offsets, identities, immutable
  readers, validation and errors.
- [profiles.md](profiles.md): exact approved R/M/Influence/Mantle numerical policy.
- [Permanent checks](../../../../tests/worldgen/tectonics/readme.md): 38 groups,
  frozen buffers/fixtures, retained modes and reproducible commands.
- [Laboratory](../../../../game/laboratory/readme.md): presentation and native limits.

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

## Accepted audit dispositions and limits

INFO-02 is closed following the definitive independent audit and owner acceptance.
MEM-01 and PERF-01 are closed with documented limits, not an exact global
between-checkpoint managed peak or hardware-independent timing guarantee.
N01-N15 remain owner-declared manual PASS, distinct from developer checks.
N16/N17 retain programmatic storage/GL-deletion/process-exit evidence, not invented
native close-button runs or physical driver-memory reclamation. Their procedure,
measurements and remaining profiling limits are consolidated in Laboratory.
E4-03 manual 7/7 PASS was declared by the owner, not independently rerun here.
Crust classification remains outside this layer. Historical disabled optional
Influence statements were superseded by the explicit E2/E4 frozen integration;
there is no public experimental propagation toggle.

## Historical integrated measurement scope

E5 used Release .NET 10.0.13 / Windows 10.0.26200 / x64, 16 logical processors,
Intel64 Family 6 Model 154 Stepping 3, 10 MHz Stopwatch. One warmup and three
serial batches per size/seed (0,-1,Int64.MinValue,Int64.MaxValue); tiering disabled
only for measurement. Stage timing includes CORE, all four profiles, checked
encoding and immutable copy; reader timing is additional. Preparation, hashes,
reporting and forced GC are excluded. Twelve fresh memory children use 22
forced-GC checkpoints, including source/copy overlap. These historical numbers
are not new cleanup benchmarks or universal performance thresholds.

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

Physical payload bounds and isolated builder scratch are documented in contracts.
Historical calibration, source-reuse rationale and full measurement/audit records
remain available in Git at 4f37e702e06c166e9474c1d76060719fbc81644f. Current sources,
locks, five manifests and all 75 buffers remain the executable authorities.
