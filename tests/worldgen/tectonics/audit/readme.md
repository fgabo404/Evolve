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

[E3-FIX01 report](readme.md)
records findings, limits and full regression evidence. Independent Auditor
execution/verdict and the owner's acceptance/freezing were subsequently completed; WG-01/E5/GATE-01 are closed with documented limits.



## Preserved checks and historical acceptance

The self-test covers malformed Brotli streams/channels; full verification checks
all fifteen Mantle files, sixty input bindings, 2,900,000 float words, exact
physical/logical lengths and SHA-256, manifest fields, source locks and allowed
transition chain. The main suite additionally exercises 84 null/missing/wrong-kind
JSON cases and independently reconstructs global conservation budgets. No vector
is regenerated or expectation weakened. Logs/reports are temporary output.
WG-01/E5/GATE-01 were formally accepted after the favorable independent audit;
this executable provides repeatable technical evidence, not automatic new approval.
Use a fresh report destination and preserve original .br bytes during transport.
All source/fixture paths in the archive command above remain available.
