# Independent Mantle binary audit

This framework-only .NET 10 executable references no Engine or main test
project, never runs a generator and never writes expected vectors. It reads
the fifteen original files completely, validates Brotli input/output lengths,
both SHA-256 values, all four little-endian float channels, sixty logical/input
bindings and the E3-FINAL source/reference lock. The decoder library is shared
with .NET; the reader and checks are separately implemented.

E4-01 explicitly authorizes only the TectonicData codec and TectonicPlatesLayer
executor to transition beyond their historical source fingerprints. The
separate integration-source-transition.json records both old and new hashes;
the historical lock and all four numerical profiles/references remain unchanged.
The auditor checks this narrow authorization when present; the other 27 source
dependencies must still match exactly. This changes no binary reference check.

E4-02 adds one explicit chained diagnostic-source-transition.json for
TectonicPlatesLayer only, rooted at the E4-01 commit and requiring its exact
previous source hash. It changes message context, not profiles or buffers.

From the repository root, with a new empty report directory:

```powershell
dotnet run --project .\tests\worldgen\tectonics\audit\Evolve.Mantle.BinaryAudit.csproj --configuration Release -- .\tests\worldgen\tectonics .\output\mantle-audit-rerun
```

Exit 0 means all checks completed; exit 1 prints a diagnostic. Output contains
buffers.csv (fifteen complete physical/logical records), bindings.csv (sixty
cases), and environment.json. `--self-test` exercises synthetic malformed
streams/channels without any world files. No approval is inferred from execution.

## Transport without truncated Large files

Use a normal Git clone/fetch at the delivered full SHA instead of copying a
connector's abbreviated blob response. Alternatively, after checkout of that
commit, create a ZIP containing the exact Git blobs and sufficient source for
standalone verification (no production project will be built by this tool):

```powershell
New-Item -ItemType Directory -Force .\output | Out-Null
git archive --format=zip --output=output/Evolve-E3-FIX01-audit.zip HEAD architecture.MD VERSION engine/worldgen definitions/worldgen tests/worldgen/tectonics/audit tests/worldgen/tectonics/mantle-verification-lock.json tests/worldgen/tectonics/integration-source-transition.json tests/worldgen/tectonics/diagnostic-source-transition.json tests/worldgen/tectonics/mantle-candidate-vectors tests/worldgen/tectonics/vectors tests/worldgen/tectonics/motion-vectors tests/worldgen/tectonics/influence-vectors
Get-FileHash .\output\Evolve-E3-FIX01-audit.zip -Algorithm SHA256
Expand-Archive -LiteralPath .\output\Evolve-E3-FIX01-audit.zip -DestinationPath .\output\mantle-audit-source
dotnet run --project .\output\mantle-audit-source\tests\worldgen\tectonics\audit\Evolve.Mantle.BinaryAudit.csproj --configuration Release -- .\output\mantle-audit-source\tests\worldgen\tectonics .\output\mantle-audit-transport-report
```

Use new destination/report directories; do not overwrite prior evidence.
ZIP transport does not change embedded file bytes. Compare the complete
SHA-256 of each .br file with the delivered lock/manifest after extraction;
the tool performs that comparison and then checks decompressed contents.
The original Large files are about 1.18 MB each; raw length is 1,280,000 bytes.
Do not replace them with summaries, sampled values or regenerated references.

[E3-FIX01 report](readme.md#mantle-fix01-verification)
records findings, limits and full regression evidence. Independent Auditor
execution/verdict and the owner's acceptance/freezing decision remain pending.


## Mantle FIX01 verification

Historical record consolidated from [the baseline document](https://github.com/fgabo404/Evolve/blob/b0efc80612ab327764549b09277e9b8784d2bbde/engine/worldgen/layers/tectonics/e3-fix01.md). Its delivery dates, measurements and pending decisions describe that increment, not new CLEAN-01 execution or acceptance. Later authorizations are recorded in the current roadmap.

### Findings and disposition

| Finding | Correction / evidence |
| --- | --- |
| FIX01-MINOR-01 | ReadManifest validates JSON kinds, presence and non-null references before deserialization or dereference. Root, Identity, Parameters, arrays, elements, required strings/scalars and paths have controlled diagnostics. Existing typed validation also rejects null arrays/elements/strings. 84 JSON null/missing/wrong-kind cases, plus direct null-root validation, pass without NullReferenceException. |
| FIX01-INFO-01 | The independent edge oracle now reconstructs every global diagnostic from its own fluxes/W arrays: double/stored sums, outward absolute sums, cast-error bound and gamma budgets. Exact diagnostic comparison rejects five forged sum/budget/rounding records. No tolerance or builder budget is used as expected data. |
| FIX01-INFO-02 | Added positive physical CompressedBytes to the 60 manifest rows. Check FileInfo.Length before reading; verify length/hash again and exact decoder consumption/output. Reject truncation, arbitrary suffixes, concatenated streams, wrong lengths and checksums. RawBytes and both SHA-256 fields remain unchanged. |
| FIX01-INFO-03 | A reviewed lock pins 29 source dependencies and all fifteen original physical/logical vector identities. Default checks and the isolated auditor verify it. Line-ending normalization prevents checkout-only mismatches. No production component or numerical revision changed. |
| FIX01-AUDIT-01 | A standalone framework-only executable checks all fifteen physical files, all 2,900,000 float words and sixty logical/input bindings. All five Large files were read completely. It supplies reproducible evidence; the independent Auditor must still rerun it and issue a verdict. |

These are developer resolutions/evidence, not independent acceptance of the
findings. MEM-01, PERF-01, E1 MINOR-01, GATE-01 and Layer 01 closure remain pending.

### Manifest compatibility and binary evidence

FormatVersion remains **1**. CompressedBytes is additive container metadata,
not a numerical profile or payload change. Its absence remains readable for
the original E3-FINAL format; an explicitly null/nonpositive value is rejected.
When absent, actual file size is still bounded and hash-checked and the decoder
must consume every input byte and produce exactly RawBytes. Current references
all provide the explicit length. No manifest/vector export was run.

An automated comparison against the exact baseline commit confirms that every
pre-existing manifest value is identical; only CompressedBytes was added.
The [before/after matrix](../validation/mantle-fix01/compatibility.csv)
lists all fifteen files, physical/logical lengths and both complete before/after
SHA-256 pairs. Every pair is equal. The original fifteen Brotli files are
byte-identical; R/M/Influence sources, vectors and manifests are untouched.
Raw sizes remain 320000/720000/1280000 bytes for Small/Medium/Large.

The standalone [audit project](Evolve.Mantle.BinaryAudit.csproj)
has **no ProjectReference, linked production source, package dependency,
generator or use of MantleCandidateVectors**. Its independent JsonDocument
reader uses a bounded BrotliDecoder destination and exact consumed/written
counts, SHA256 and BinaryPrimitives little-endian decoding. It checks each
Potential in [-1,1], each U/V/W within the existing outward-rounded 12 bound,
all words finite and no negative zero. It verifies all sixty size/seed/type
keys, baseline identities, actual B/M file hashes, decoded Influence hashes,
input manifest bindings, and schema 1/features 7 in M references. Self-tests
reject five malformed streams and twenty invalid channel words.

The reader is independent code, but both tools use the framework Brotli codec;
this is not a separately implemented decompression algorithm. It verifies
reference integrity and channel validity, not geological correctness or a
second generation algorithm. Complete independent A0/potential/edge oracles
remain in the main suite. Native .NET 10 execution in the Auditor's own
environment is still required; developer execution does not close that limit.

### Budget and numerical dependency traceability

The former oracle independently reconstructed local W, but global acceptance
reused the builder's DoubleSum/DoubleBudget/FloatBudget. The new check derives
all of them before comparing metadata. For independently enumerated f, it
forms an outward sum A of abs(f), B=gamma(6)*(2*A), then double/stored absolute
sums and cast errors. DoubleBudget=B+gamma(N)*sumAbsDouble;
FloatBudget=B+roundingUpper+gamma(N)*sumAbsFloat, with the approved directed
rounding at every step. Expected W is accumulated on independent Offset edges.
Neither exact zero nor an arbitrary geological tolerance is required.
Shared assumptions remain: the approved mathematical gamma model, IEEE
binary64/binary32 and runtime elementary/rounding functions. The oracle reads
actual potentials; separate independent signal/potential checks protect those
inputs. This is implementation independence, not a second proof of the model.

| Dependency | Regression protection |
| --- | --- |
| DeterministicStageRandom, stage identity, settings/enums | Independent seed vectors, signed extremes, stage isolation, normalized source hashes. |
| PeriodicTectonicNoise and A0 float centers | Complete independent signal/potential words, seam/pole tests and dependency hashes. |
| Grid geometry/topology/dimensions and tectonic normals | Independent Offset edge/normals oracle, Grid BFS regressions and source hashes. |
| R/M generation/profiles/boundaries | Original complete vectors, archived compatibility controls and source closure. |
| Influence sources/distance/propagation/profile | Original full buffers, complete independent Influence oracles and source closure. |
| Potential arithmetic, R0 traversal/casts/accumulation | All fifteen complete raw hashes, complete word oracles, independent budget reconstruction and source hashes. |

The [verification lock](../mantle-verification-lock.json)
records the exact paths and E3-FINAL hashes. UTF-8 text normalizes only CRLF to
LF. The closure conservatively includes every Grid/Tectonics C# file, three
configuration files and seed/stage/request code. Future changes fail even if
the Mantle revision was accidentally left at 1. Never silently refresh the
lock to bypass a mismatch: explicit compatibility/revision review is required.
The lock is not a cryptographic signature against coordinated fixture/test
replacement; runtime/compiler/libm differences also require actual vector
checks. No new numerical version or public tuning is introduced.

### Executed checks

| Check | Result |
| --- | --- |
| Full Tectonics Release | 34/34 groups: original 33 retained plus E3-FIX01; final run includes physical pre-read bounds and legacy-length decoding. |
| Historical CAL01/CAL02 | 60/60 automatic controls preserved. |
| Frozen R/M/Influence | All 45 original buffers retained and checked. |
| Independent binary audit | 15/15 full buffers, 60/60 bindings, 2,900,000 words, 29 dependency fingerprints. |
| Grid Release | V01-V06 pass; 1,160,000 geometry BFS + 1,160,000 API BFS comparisons retained. No new performance run. |
| Laboratory / menu Release | 19/19 and 16/16. |
| Engine / Game Release builds | Success, zero warnings/errors. Game ProductVersion v0.0.49; FileVersion 0.0.49.0. |

An additional historical command, `dotnet run --project
tests/worldgen/Evolve.WorldGeneration.Checks.csproj --configuration Release`,
was attempted and returned exit 1 because that project is absent from this
baseline (see core-attempt.json, preserving the captured diagnostic). No
standalone CORE checks were executed or claimed.
The actual current projects are Tectonics, Grid, Laboratory, menu and the new
auditor; all were executed successfully. Existing CORE lifecycle/atomicity
coverage remains in the unchanged regression groups of Tectonics/Grid.

[Validation logs](../validation/mantle-fix01/),
[binary file records](../validation/mantle-fix01/binary/buffers.csv),
[all bindings](../validation/mantle-fix01/binary/bindings.csv)
and [file inventory](../validation/mantle-fix01/files.csv)
provide the exact changed paths and evidence. No Engine, Grid, CORE, frozen
profile, production payload, Laboratory, menu, State or Saves source changed.
No GUI, simultaneous-memory-peak, E4/E5 or independent approval is claimed.

### Reproduce independently in PowerShell

From a full checkout/source archive with .NET 10 SDK, use a new report directory:

```powershell
dotnet run --project .\tests\worldgen\tectonics\audit\Evolve.Mantle.BinaryAudit.csproj --configuration Release -- .\tests\worldgen\tectonics .\output\mantle-audit-rerun
dotnet run --project .\tests\worldgen\tectonics\Evolve.WorldGeneration.Tectonics.Checks.csproj --configuration Release
dotnet run --project .\tests\worldgen\grid\Evolve.WorldGeneration.Grid.Checks.csproj --configuration Release
dotnet run --project .\tests\laboratory\Evolve.Laboratory.Checks.csproj --configuration Release
dotnet run --project .\tests\menu\Evolve.Menu.Checks.csproj --configuration Release
dotnet build .\engine\worldgen\Evolve.Engine.WorldGeneration.csproj --configuration Release
dotnet build .\game\Evolve.Game.csproj --configuration Release
git diff HEAD^ HEAD --check
```

The custom checks run with dotnet run, not dotnet test. The isolated auditor's
`--self-test` switch needs no vectors. Its report directory must be empty to
avoid overwriting evidence. See [transport instructions](readme.md)
for obtaining the original Large files without connector truncation. Stop for
architectural review, independent audit and express owner decision; Mantle
remains candidate revision 1 and normal publication remains schema 1/features 7.
