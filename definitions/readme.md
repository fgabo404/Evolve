# Definitions

Base data/configuration belongs here, without game progress, algorithms,
rendering or dependency on the engine. The implemented .NET 10
worldgen/Evolve.Definitions.WorldGeneration.csproj has no project/package dependencies.

WorldGenerationSettings is immutable and validates existing WorldType and MapSize.
WorldType identities are Pangea, Continents, Archipelagos and RealEarth; the last
is recognized but has no production generator. MapSize is Small, Medium or Large.
Approved Grid presets own dimensions; this module does not implement geometry.
Future catalogs/settings need separate authorization.

See [CORE contracts](../engine/worldgen/core-contracts.md) and
[architecture](../architecture.MD). CORE-01 acceptance is complete.
