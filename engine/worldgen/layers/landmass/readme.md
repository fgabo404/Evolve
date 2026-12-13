# Layer 02: Landmass

Pangea, Continents and Archipelagos are formally owner-accepted after favorable
independent audits. WG-02-D and WG-02's technical closure are accepted. The
[general roadmap](../../roadmap.md) records final closure and historical evidence. RealEarth remains unavailable.

## Execution and extension boundary

LandmassLayer implements IWorldGenerationLayer for GenerationStage.Landmasses
(the existing plural identity). It consumes GenerationLayerInputs only: one
Grid descriptor matching request MapSize, and valid tectonic regions, motion,
boundaries, Influence and Mantle. The existing TectonicData reader supports
schema 1 and 2; insufficient historical outputs fail Landmass prerequisites.
Current Tectonics publishes schema 2/features 31.

An explicit existing WorldType switch selects Pangea=0, Continents=1 or
Archipelagos=2. RealEarth=3 returns an unavailable failure, never substitute
geography. Settings reject unknown enum values; the layer retains a defensive
failure branch. The supplied stage random stream is the only source of generator
substream seeds; unavailable branches consume no random words.

Each independent generator/profile uses this common signature:

```csharp
LayerData<int> Generate(HexGridData grid, TectonicData tectonics, DeterministicStageRandom random)
```

Only a complete geographically validated private candidate returns to the layer.
Only LandmassLayer returns LayerExecutionResult.Success; WG-CORE exclusively
owns execution, atomic publication, progress, failures, retries, reconstruction
and downstream invalidation. No simulation, UI, test or local-output dependency
is introduced. No per-type orchestrator, fallback generator or capability registry
is needed. Shared mechanics must not change accepted numerical draw/order rules.

## Immutable data contract

```csharp
LayerData<int> LandmassData.CreateCandidate(HexGridData grid, IEnumerable<int> componentIds)
LandmassData LandmassData.FromLayerData(LayerData data, HexGridData grid)
```

CreateCandidate validates exact length and invariants before the mandatory
LayerData defensive copy. It creates a candidate owned by GenerationStage.Landmasses;
it does not publish. FromLayerData validates owner, element type, header and
actual topology, then retains immutable storage without copying the world.
There are no public constructors, mutable references or mutation APIs.

Queries are GetCellId(HexOffset), IsLand(CellId), IsOcean(CellId),
GetLandmassId(CellId), GetOceanId(CellId) and IsCoastal(CellId). Metadata is Size,
CellCount, SchemaVersion, LandmassCount, OceanCount, LandCellCount,
OceanCellCount and LandCoveragePercentage. Invalid identifiers/coordinates throw
ArgumentOutOfRangeException. Coverage is `100d * LandCellCount / CellCount`,
unrounded and independent of generator policy.

### Binary layout and canonical components

The unchanged schema uses signed Int32 words, little-endian for transport,
without padding. This is a contract, not a save format or a separate serializer.

| Word | Value |
| --- | --- |
| 0 | Magic `0x4C4D4153` |
| 1 | Revision `1` |
| 2 | Existing MapSize numeric identity |
| 3 | Exact Grid CellCount |
| 4 + CellId | Positive land component label or negative ocean component label |

Storage is `16 + 4 * CellCount` bytes: Small 80,016; Medium 180,016; Large 320,016.
Dimensions are resolved from actual Grid presets, without a competing size table.
CellId is Grid's row-major identity. Positive labels 1..LandmassCount and negative
labels -1..-OceanCount identify maximal connected components. Each namespace
is independently numbered by ascending minimum CellId. Disconnected reuse,
gaps, reordered labels, adjacent same-kind components with different labels,
zero, Int32.MinValue and out-of-range labels are rejected.

Queries return positive component IDs; MissingId=0 means the other kind. Both
sides of a real land/ocean edge are coastal. Missing polar neighbors are not
ocean; cylindrical seam neighbors participate normally. Coastal flags, coordinates,
IDs and redundant per-cell objects/arrays are not stored. Counts derive from the
validated labels; coast queries inspect at most six real neighbors.

Canonical topology validation uses ascending first visits, a temporary queue and
visited bitmap: O(cells + edges) work and O(cells) temporary scratch. Cache the
validated immutable view rather than revalidating per frame or cell. All-land,
all-ocean and enclosed-ocean partitions are legal shared-codec inputs; geographic
quotas and stronger generator-specific checks belong to each generator.

## Accepted generators and files

| Location | Responsibility / approved production policy |
| --- | --- |
| [LandmassLayer.cs](LandmassLayer.cs) | Validate prerequisites and dispatch; CORE remains publication authority. |
| [LandmassData.cs](LandmassData.cs) | Checked immutable schema, canonical components and derived queries. |
| [pangea/](pangea/) | PangeaGenerator, PangeaIslandGrowth and PangeaProfile: connected multi-nucleus continent; land 40-45%, main component 90-97% of land, islands 3-10%. FIX01 removes forced coastal exclusion while preserving initial continental assembly. |
| [continents/](continents/) | Independent ContinentsGenerator/Profile: land 40-45%, two to four main components, each at least 10% of land in production; zero to six secondary components totaling at most 5%. Competitive connected growth permits natural mergers and bounded retries. |
| [archipelagos/](archipelagos/) | Hierarchical compression-guided generator/Profile and deformation, ocean-topology and residual-growth partials: land 35-40%, deformation 1.80, compression weight 16, twenty parents/six children, component cap 10% of sampled target land, twelve budget and 32 birth alternatives. |
| [shared/](shared/) | Canonical labeling, distinct periodic noise entries and existing weighted assembly/growth mechanics; not interchangeable geographic policies. |

Source profiles are the parameter authority. No new recalibration is authorized.
Archipelagos residual recovery runs only after all twelve original alternatives
fail: extend existing coasts using approved deformed costs, preserve component/
union/ocean checks, stop at ceil(0.35 * CellCount), and fail atomically if no valid
candidate exists. Each ocean cell is considered at most once. Historical Small
failures needed four and nineteen extra cells; all 28 prior successful hashes
were preserved. This is not an unrestricted retry or seed-specific exception.

Pangea FIX01 historically increased generation time by 38-43%; natural residual
straits remain. Continents recovery may merge initial groups and retry rejected
candidates. Archipelagos runs synchronously and can have noticeable latency.
Sampled success and visual acceptance do not prove physical geological realism,
all-seed success or universal equivalence of incremental/global ocean validation.
See the roadmap for the owner's accepted observation dispositions.

## Laboratory and future generators

Laboratory uses the same layer and exposes land/ocean, component and coast views,
coverage statistics and canonical cell inspection. It never regenerates on view
changes. Its real capability guard explicitly enables the same three WorldTypes;
RealEarth stays unavailable. No active game or saves are created.

To add a separately authorized generator:

1. Approve its independent geographic profile and stable WorldType identity.
2. Add only necessary generator/profile files; share mechanics for concrete needs.
3. Consume accepted Grid, complete Tectonics and the supplied deterministic stream.
4. Build and geographically validate a private candidate using the unchanged codec.
5. Add the explicit layer switch branch without changing CORE lifecycle authority.
6. Enable the real Laboratory capability and reuse its existing three views.
7. Validate determinism, topology, unavailable cases, atomicity and existing outputs.
8. Obtain visual approval, independent audit and formal owner acceptance separately.

Later layers read the published GenerationStage.Landmasses through existing
GenerationLayerInputs and LandmassData.FromLayerData; they must not depend on
generator classes or WorldType-specific storage. No later layer is implemented here.

## Build, run and surviving checks

From the repository root with the .NET 10 SDK:

```powershell
dotnet restore .\Evolve.sln
dotnet build .\Evolve.sln --configuration Debug
dotnet build .\Evolve.sln --configuration Release
dotnet run --project .\tests\laboratory\Evolve.Laboratory.Checks.csproj --configuration Release
dotnet run --project .\game\Evolve.Game.csproj --configuration Release
```

The phase-specific Landmass runner and experiments were retired with explicit
owner authorization after acceptance. Do not recreate them to validate cleanup.
LaboratoryLandmassChecks and other surviving regressions remain; see
[tests](../../../../tests/readme.md). Historical 900/900 new worlds and 94/94
reference hashes (994 total) belong to WG-02-D, not a current executable suite.
Their evidence remains in [Git](https://github.com/fgabo404/Evolve/tree/7a7d8d3fabab56a6ffd86896646eb3d30e3fbf42).


## Final closure and observation dispositions

The owner definitively accepts administrative WG-02 closure and authorizes
retiring its roadmap. WG-02-D verified 900/900 new valid worlds and 94/94
unchanged geographic references (994 total); favorable independent audits and
formal owner acceptance are historical evidence, not new cleanup executions.
Validation: 7a7d8d3fabab56a6ffd86896646eb3d30e3fbf42; cleanup:
4f37e702e06c166e9474c1d76060719fbc81644f. No phase runner is recreated.

| Observation | Final owner disposition / future boundary |
| --- | --- |
| MINOR-03 | Deferred, nonblocking: Pangea alternate SelectNuclei path does not revalidate minimum separation/maximum extent. Revisit before widening experimental profiles. |
| MINOR-04 | Accept experimental ContinentsProfile.MinimumContinentShare flexibility; production remains exactly 10%. No production change. |
| MINOR-05 | Accept empirical Archipelagos results; defer additional global ocean defense. Incremental validation is not claimed universally equivalent to a global check. |
| INFO-01 | Defer native GPU profiling of extreme zoom-out costs; remains future work, not a WG-02 blocker. |
| INFO-02 | Closed: satisfactory expanded statistical seed coverage in D. |
| INFO-03 | Closed: owner accepts natural island growth unions compatible with the approved profile. |
| INFO-04 (Continents) | Closed documentarily: recovery cost characterized in D; distinct from historical Tectonics INFO-04. |
| INFO-05 | Accepted nonblocking limitation: synchronous Archipelagos latency; future optimization requires separate authorization. |

Deferred items remain nonblocking future work. No WG-03 work or branch merge is authorized.
