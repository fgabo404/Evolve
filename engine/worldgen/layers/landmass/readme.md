# Layer 02: Landmass

WG-02-A establishes the shared immutable contract and unavailable executor on
`world-landmass`, v0.0.57. It does not implement a geographic generator or
Laboratory integration in that increment. WG-02-A is now formally owner-accepted;
WG-02-B is also formally accepted. MINOR-01/MINOR-02 technical corrections are
implemented in v0.0.59, pending independent audit before WG-02-C1. The binary
contract is unchanged and no real generators are added. [The single roadmap](roadmap.md) records delivery,
independent audit and owner acceptance separately. Tectonics, E5 and GATE-01
were formally owner-closed at [the preceding closure](../tectonics/e-roadmap.md).

## Responsibility and inputs

Landmass will produce land/ocean regions, connected continental groups, islands
and coastal queries using the accepted Grid, Tectonics and existing WorldType.
Pangea, two-to-four continents, archipelagos and future extensions have separate
authorized increments. RealEarth remains an existing selection without an
implemented generator. Do not produce placeholder worlds.

LandmassLayer implements IWorldGenerationLayer with GenerationStage.Landmasses
(the existing plural enum identity remains unchanged). Execute reads only
GenerationLayerInputs: one Grid descriptor matching request MapSize, and a
Tectonics result accepted by the existing checked TectonicData reader. This
reader still supports its accepted schema-1/schema-2 contracts. LandmassLayer
now additionally requires valid regions, motion, boundaries, Influence and
Mantle before its WorldType switch; valid but insufficient historical R/M
results are rejected with a prerequisite diagnostic and no candidate. This
does not remove Tectonics' legacy-reader compatibility or change its contracts.
Normal current Tectonics publication contains schema 2/features 31.

The existing WorldType switch has four explicit unavailable branches. Each
returns LayerExecutionResult.Failed, never Success with synthetic data. Request
enums remain validated by definitions. Argument/stage errors are explicit;
malformed prerequisites return failure diagnostics. WG-CORE alone owns execution,
publication, progress, exceptions/retry, rebuild and invalidation. No orchestrator,
context mutator, PRNG, local seed derivation or simulation dependency is added.
The supplied GenerationLayerInputs.Random remains the only future stage stream;
the unavailable branches consume no random words. Per-generator algorithms and
stream subdivision are deferred until individually authorized, not guessed here.

## LandmassData immutable contract

Both builders and checked readers reuse HexGridData topology, including the
east/west seam and missing polar neighbors. Public factories:

```csharp
LayerData<int> LandmassData.CreateCandidate(HexGridData grid, IEnumerable<int> componentIds)
LandmassData LandmassData.FromLayerData(LayerData data, HexGridData grid)
```

CreateCandidate checks exact input length and all invariants, then creates the
existing defensively copied LayerData<int>, owned by GenerationStage.Landmasses.
It returns a candidate only; callers must use the existing orchestrator to publish.
FromLayerData validates ownership, element type, header and topology, then holds
the immutable buffer reference. It does not copy the world. No public constructors
or mutation APIs are exposed. No object/reference payload bypasses LayerData.

Queries: GetCellId(HexOffset), IsLand(CellId), IsOcean(CellId),
GetLandmassId(CellId), GetOceanId(CellId), IsCoastal(CellId). Metadata: Size,
CellCount, SchemaVersion, LandmassCount, OceanCount, LandCellCount,
OceanCellCount, LandCoveragePercentage. Invalid CellIds/coordinates throw
ArgumentOutOfRangeException. Coverage is `100d * LandCellCount / CellCount`,
in percent, without rounding or generator-specific quotas. All-land and all-ocean
are legal contract fixtures, not outputs of an unavailable production generator.

### Word layout and identity

One signed Int32 word per cell, preceded by four Int32 header words. Binary
transport, when needed, writes these words as little-endian Int32 without padding;
this increment defines the layout, not a save-file system or separate serializer.

| Word | Value |
| --- | --- |
| 0 | Magic `0x4C4D4153` |
| 1 | Schema revision `1` |
| 2 | Existing MapSize numeric identity |
| 3 | Exact Grid CellCount |
| 4 + CellId | Positive land component ID or negative ocean component ID |

Published bytes: `16 + 4 * CellCount`: Small 80,016; Medium 180,016;
Large 320,016. Dimensions come from Grid presets, never a second dimensions
table. HexGridData exposes dimensions rather than MapSize, so the codec resolves
the selector by comparing against those actual presets.

CellId is Grid's row-major identity. Positive IDs 1..LandmassCount and negative
labels -1..-OceanCount represent maximal connected components of each kind.
Each namespace is independently numbered by ascending minimum CellId. Thus an
equivalent partition has exactly one legal labeling, independent of traversal
order or random IDs. A disconnected reuse, gap, swapped order or adjacent
same-kind cells with different IDs is invalid. Zero and labels outside
[-CellCount, CellCount], including Int32.MinValue, are rejected in stored data.
Queries expose positive IDs; MissingId=0 means the cell belongs to the other kind.

IsCoastal is true on either side of an actual land/ocean adjacency. Missing polar
neighbors do not imply ocean; seam neighbors participate normally. Coastlines
are computed on demand over at most six neighbors, never stored as a redundant
per-cell array. Counts are derived once by checked reading, with ocean count of
cells and coverage derived from those counts. Persisted storage has no flags,
coordinates, duplicated IDs, per-cell objects or per-component arrays.

### Validation cost and limits

Ascending first visits plus a reusable queue and visited bitmap validate canonical
maximal components in O(cells + edges) time and O(cells) temporary scratch.
Only the signed-label buffer and a few aggregate values remain in the view.
Candidate construction has a private packed array followed by LayerData's
required defensive copy; invalid candidates are rejected before that copy.
Cache a validated immutable view; do not revalidate per cell or rendered frame.

The contract does not decide land coverage targets, coast smoothing, tectonic
influence policy, generator algorithms, or continent-count thresholds beyond
the already approved future two-to-four-continent objective. Shared helpers,
generator folders/profiles and Laboratory views are intentionally deferred.
The previous documentation under landmasses/ is consolidated here; its historical
roadmap scaffold remains in Git, without a second active plan.

## Files and validation

- LandmassLayer.cs: prerequisite checks, WorldType selection and explicit unavailable result.
- LandmassData.cs: checked candidate/view, compact layout, canonical components and queries.
- [Headless checks](../../../../tests/worldgen/landmass/readme.md): synthetic partitions and actual WG-CORE integration.
- [General roadmap](../../roadmap.md) and [logical architecture](../../../../architecture.MD).

```powershell
dotnet run --project .\tests\worldgen\landmass\Evolve.WorldGeneration.Landmass.Checks.csproj --configuration Release
dotnet build .\Evolve.sln --configuration Debug
dotnet build .\Evolve.sln --configuration Release
```
