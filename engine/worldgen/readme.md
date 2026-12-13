# World generation engine

The headless .NET 10 engine references only definitions. WG-CORE owns the fixed
eight-stage pipeline: Grid, Tectonics, Landmasses, Elevation, Landforms, Hydrology,
Climate and Biomes. Grid, Tectonics and three Landmass generators are implemented
and accepted. Later stages and RealEarth remain unavailable; no fake geography
or complete playable world is produced.

## Behavioral architecture

WorldGenerationOrchestrator is the sole execution/publication authority.
CreateGeneration establishes immutable request metadata and Pending stages.
RunNext advances the next eligible stage; RunUntil/RunAll reuse the same ordered
path, enforce prerequisites and stop at failure. Completed stages never rerun
implicitly. A failed candidate publishes nothing and leaves prior results intact;
retry resumes the failed stage. Running/reentrant/concurrent operations on the
same context are rejected, including across separate orchestrator instances.

GenerationContext is a controlled temporary draft, distinct from active game
state and saves. GenerationProgress reads its single state source, not a copied
progress table. Each stage exclusively owns one immutable unmanaged LayerData
result with defensive copying. Consumers receive only preceding completed data;
private scratch and public arbitrary context mutation are forbidden. Different
contexts may progress independently; inspection is not active game promotion.

CORE uses versioned deterministic per-stage streams. RebuildFrom invalidates the
requested stage and the complete downstream suffix; earlier results stay stable.
Reexecution uses the same defined streams/order. Equivalent request, algorithm
versions and numeric environment are necessary for reference compatibility;
cross-runtime floating-point identity is not presumed.

FinalizeWorld requires all eight Completed stages and valid owned results.
It rejects Pending/Running/Failed/Invalidated/inconsistent contexts or an active
operation. WorldGenerationResult holds immutable request/version metadata and
the eight original buffers; later rebuilds cannot alter historical snapshots.
No extra world copy, UI, save format or WorldState assignment is introduced.

Laboratory lives in the existing EvolveWindow and calls RunNext only on explicit
manual advancement. It may inspect earlier completed views without generating.
There is no second generation/navigation authority. Cancellation/asynchronous
execution, checkpoint persistence and future layer schemas require separate
approval; they are not implied by this behavioral contract.

## Structure and verification

- [core-contracts.md](core-contracts.md): exact C# signatures, ownership, random
  policy, lifecycle/rebuild/finalization and historical acceptance.
- [roadmap.md](roadmap.md): the single current generation roadmap and closures.
- [Grid](layers/grid/readme.md), [Tectonics](layers/tectonics/readme.md),
  [Landmass](layers/landmass/readme.md): permanent layer contracts and limits.
- [Tests](../../tests/readme.md): surviving executable regressions and auditor.

Build with `dotnet build .\Evolve.sln --configuration Release` from the root.
The original 69-check CORE runner was retired after acceptance; do not report it
as currently runnable. Grid/Tectonics retain real CORE integration regressions.
CORE's accepted historical baseline is ced15fc478363b2a8803db9fc8be8331d88d6a14.
