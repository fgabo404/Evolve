# Automated checks

Checks exercise actual production code separately from the graphical game.
All current projects are custom .NET 10 console runners: use dotnet run in
Release, not dotnet test. A failed assertion returns a nonzero exit code.

| Suite | Instructions / responsibility |
| --- | --- |
| [Menu](#menu-permanent-coverage) | Sixteen linked production interaction/layout checks, no OpenTK. |
| [Laboratory](#laboratory-permanent-coverage) | Configuration, routing, manual stage execution, view/selection/camera logic; no GPU. |
| [Elevation](../engine/worldgen/layers/elevation/readme.md) | 48 executable A/B1/B2/B3 groups: contracts, independent geometry/noise/composition oracle, 270 shared-engine calibration evaluations, domains/lifecycle and optional CPU diagnostics; no complete Elevation publication. |
| [Grid](../engine/worldgen/layers/grid/readme.md) | Geometry, immutable API, CORE integration, independent BFS and performance. |
| [Tectonics](worldgen/tectonics/readme.md) | R/M/Influence/Mantle, complete references, malformed data and atomic integration. |
| [Independent Mantle auditor](worldgen/tectonics/audit/readme.md) | Framework-only complete binary verification and transport. |

The retired standalone CORE runner is available in Git history; do not claim
it exists or reran. Grid and Tectonics retain production CORE integration checks.
Benchmarks are separate serial commands with recorded environments/variation,
not universal acceptance thresholds. Native input/DPI/GPU cleanup remains
manual; see the [native procedures and evidence limits](../game/laboratory/readme.md#accepted-native-gate-provenance-and-resource-limits).

The phase-specific Landmass runner and WG-02 experiments were retired after
formal owner acceptance. Historical 900/900 new worlds and 94/94 reference hashes
(994 cases) belong to [WG-02-D](https://github.com/fgabo404/Evolve/tree/7a7d8d3fabab56a6ffd86896646eb3d30e3fbf42/tests/worldgen/landmass).
They are not a currently executable suite. LaboratoryLandmassChecks remains in
the Laboratory project, protecting shared views, statistics and publication logic.
Frozen tectonic buffers/manifests and the independent Mantle auditor remain intact.
Run generated audit reports in a new temporary directory; do not overwrite fixtures.


## Menu: permanent coverage

The lightweight console suite prints each named result and returns `0` for a
passing suite or `1` when any check fails. It uses `dotnet run`, not `dotnet test`.

`Evolve.Menu.Checks.csproj` links the production `MainMenuInteraction`,
`MainMenuLayout`, `MainMenuButton` and `MainMenuActivationKey` source files from
`../game/menu/`.
There is no copied menu implementation, graphics dependency or test package.
`MenuCheckEntryPoint.cs` launches the suite; `MenuInteractionChecks.cs` contains
the input scenarios and assertions.

Coverage includes mouse ownership and invalid releases, pointer drag feedback,
selection and wrapping, Enter/Space matching and repeat suppression, cancellation
and focus reset, input takeover, unavailable notices, exit intent and real layout
hit bounds at compact, normal and high-DPI framebuffer dimensions.

Tests do not create a window, synthesize OS events or validate GPU resources.
See [Game documentation](../game/readme.md#ui-audit-history) for historical audit evidence and the current manual validation/limitations.


## Laboratory: permanent coverage

This .NET 10 executable links production WorldConfiguration, LaboratorySession,
LaboratoryUiState, LaboratoryLayout, GridCamera, GridVisualGeometry and menu
button identities. It references actual Engine/Definitions and loads no OpenTK.
All 35 named checks must pass for exit code zero (29 before LAB-WRAP-01).

## Cylindrical presentation checks (LAB-WRAP-01)

LaboratoryWrappingChecks adds six headless groups using the actual camera,
picking, visual geometry and default production session:

- Exact engine period (300/450/600 at unit radius), distinct from the polygon
  bounding width; dynamic intersecting images, protruding glyph footprints,
  multi-image viewports, minimum/maximum zoom, DPI scales and minimized viewport.
- Repeated east/west crossings, full and million-turn translations, a finite
  1e300-pixel pan, bounded origin and cursor zoom preserved modulo the period.
  Resizing preserves user navigation; the existing open-Y transform is unchanged.
- Canonical IDs at translated centers/near polygon edges, including the seam,
  polar rows, signed million-image indices and framebuffer-coordinate conversion.
  No vertical repetition or cell outside the real polar boundary is invented.
- One stored segment per logical tectonic boundary, unique modulo the period;
  independently verify both endpoints belong to both adjacent hexagons, including
  real seam boundaries. Instancing replaces the former two physical-cut segments.
- All twelve real published views for each size retain identical cell inspection
  within a view across images, camera state and every publication reference.
- 100,000 turns per size allocate zero managed bytes in Pan/VisibleCopies after
  warm-up. No per-turn history, image-array cache or new world data is retained.

These checks do not load OpenTK. Actual GPU evidence and its limits are described
in the [Laboratory guide](../game/laboratory/readme.md#continuous-horizontal-navigation-lab-wrap-01)
and [existing Landmass roadmap](../engine/worldgen/layers/landmass/readme.md).
No new project, geographic fixture or secondary roadmap is introduced.

The MINOR-02 regression separately verifies that an invalid test-only Landmass
publication makes RunNextStage return false and preserves the exact checked-view
diagnostic. It also asserts that UI rejection does not rewrite CORE's completed
state, failure table or immutable buffer, advance downstream stages or replace
Grid/Tectonics. This distinguishes presentation failure from generation failure.

WG-02-B adds LaboratoryLandmassChecks: three synthetic-only Landmass views across
all 145,000 approved cells, correct grouped colors/coasts/component IDs, statistics
and 0/100% bar endpoints, explicit selection labels, unchanged G9/G17 fields,
culture independence, twelve-option scrolling, shared immutable publications,
rebuild/failure/retry/history and invalid-result suppression. WG-02-C1 updates
normal capability coverage; C2 extends it to real Pangea and Continents, each
run manually through the same orchestrator. Their
three views preserve publication, and changing to an unsupported type clears
data/capability. Archipelagos also uses the real accepted generator; RealEarth
stays unavailable. Synthetic executors
exist only in this test assembly, with no Game reference to it.

The historical WG-02-B graphical diagnostic used this fixture in an isolated
host, not production synthetic geography. Its 14 SYNTHETIC images remain in
[Git history](https://github.com/fgabo404/Evolve/tree/7a7d8d3fabab56a6ffd86896646eb3d30e3fbf42/output/wg02b-capture).
The tool was retired with owner authorization. LaboratoryLandmassChecks remains
unchanged and has no dependency on that diagnostic or the removed phase runner.
The twelve-choice popup regression preserves tectonic mode identities and fixtures.

The selection and lifecycle checks also guard invariant G9/G17 text across
cultures, view-cache cleanup during context replacement, retained overlay/field
preferences and the unchanged empty-selection and session notices.

Coverage retains numeric seeds, enum cycling, real Grid across 24 configurations,
metadata replacement, canonical selection, camera/picking/outlines and headless
dependencies. The old toolbar-layout expectation is replaced by the authorized
sidebar contract: all controls and stages remain reachable by scrolling, back
stays fixed, popup hit bounds agree, and physical sizes correctly reflect
logical client dimensions at 100%, 125% and 200% DPI.

FIX01 checks exercise production LAB-only routing and the original INICIAR
notice before generation and after leaving a generated LAB session. They verify
that INICIAR opens no screen and changes no context/results, automatic creation
APIs are absent, and LAB advances once per explicit request. Other checks retain
capability discovery, atomic failure/invalid-candidate retry, seed validation,
dropdown navigation/scroll cancellation and completed-data inspection. The suite
links the actual production menu interaction model and activation keys.
The historical FIX01 inventory contained real Grid only. WG-01-C now registers
real Grid and Tectonics; test wrappers count calls/inject failures around the
actual executor, not fake tectonic geography or an alternate orchestrator.

These tests do not run native events/GLSL, inspect screenshots, measure GPU
performance or observe GPU cleanup. Use the
[manual verification checklist](../game/laboratory/readme.md#requested-manual-visual-verification).
The original Laboratory/FIX01 design is accepted. C+FIX01 were subsequently
owner-accepted at v0.0.40. The owner now declares E4-03 manual validation
**7/7 PASS** and formal E4 closure with observations. This is distinct from
independent technical checks and from the headless suite's execution;
E5 and GATE-01 were subsequently formally owner-closed. See the [current status](../engine/worldgen/layers/tectonics/readme.md).

## Historical WG-01-C production inspection

The C delivery passed 19/19 checks, preserving previous assertions and adapting
manual advancement to the newly authorized second real stage. It links the
actual TectonicVisualGeometry, with no OpenTK dependency, and tests published
flags-7 data for Small/Medium/Large and signed seeds. Exhaustive fill-to-owner
mapping and regular corners, all fourteen colors/anchors, arrow direction,
physical seam cuts, scrollable plate information, overlay toggles, camera reuse,
reopening and stale-session replacement are checked. The earlier capability/
retry assertions now use real TectonicPlatesLayer output.

Run the same Release command above. Final logs and limits are linked from
[WG-01-C delivery](https://github.com/fgabo404/Evolve/blob/4f37e702e06c166e9474c1d76060719fbc81644f/tests/worldgen/tectonics/validation/wg01d/readme.md#historical-c-delivery).
Native rendering/input/DPI, minimized windows and GPU retention/disposal still
require the owner's manual evidence and independent audit.

## Run all surviving suites

From the repository root with .NET 10:

```powershell
dotnet restore .\Evolve.sln
dotnet build .\Evolve.sln --configuration Debug --no-restore
dotnet build .\Evolve.sln --configuration Release --no-restore
dotnet run --project .\tests\worldgen\elevation\Evolve.WorldGeneration.Elevation.Checks.csproj --configuration Release --no-build --no-restore
dotnet run --project .\tests\menu\Evolve.Menu.Checks.csproj --configuration Release --no-build --no-restore
dotnet run --project .\tests\laboratory\Evolve.Laboratory.Checks.csproj --configuration Release --no-build --no-restore
dotnet run --project .\tests\worldgen\grid\Evolve.WorldGeneration.Grid.Checks.csproj --configuration Release --no-build --no-restore
dotnet run --project .\tests\worldgen\tectonics\Evolve.WorldGeneration.Tectonics.Checks.csproj --configuration Release --no-build --no-restore
dotnet run --project .\tests\worldgen\tectonics\audit\Evolve.Mantle.BinaryAudit.csproj --configuration Release --no-build --no-restore -- .\tests\worldgen\tectonics .\output\mantle-audit-rerun
git diff --check
```

Menu expects 16/16; Laboratory 44/44; Tectonics 38/38. Grid retains V01-V06,
including 2,320,000 independent BFS comparisons, and its separate --performance
mode (V07). Headless coverage is not native mouse/keyboard/DPI/GPU evidence.
Historical reports/captures are retired after acceptance; permanent fixtures,
locks, checks and measurement modes remain. Use fresh ignored output directories
for optional measurements; do not overwrite references or commit generated data.


## Permanent Elevation verification

The [Elevation guide](../engine/worldgen/layers/elevation/readme.md#permanent-regressions-and-references)
consolidates the twelve immutable references, 71 default groups, explicit B/C/D/E/F
matrices, independent Node/Brotli reader and strict camera checks. The complete
[replay procedure](worldgen/elevation/run-final-validation.ps1) preserves native/engine
measurement and ownership tooling. Historical reference-creation commands and an
optional C3 map exporter are retired; their original source remains in Git at
7990cd82ac0e835abbd3ac060b5d0ddecc3404c8. All locks/readers/oracles remain.
The [budget evaluator](worldgen/elevation/evaluate-elevation-budgets.cjs) rejects
malformed protocols and has 50 negative controls. Its conditional timing
deviations remain nonblocking reports; G does not change accepted budgets.

HOTFIX-01 adds signed, midpoint and culture-independent inspector checks: only
height/contribution text is rounded, while technical decimals and productive
double/byte values remain unchanged.

HOTFIX-02 retains the complete revision-1 F1/E3 references through an explicit
internal historical route. Current production emits revision 2 with P. The new
--exceptional-mountains mode registers 36 worlds before generation, validates
independent graph saddle floods/support/determinism/counts/bands and writes
provisional new payloads, metrics and fixed-scale comparative maps. Historical
F2 engine timing stays revision 1; native metadata reports the actual revision
so the conditional budget reporter cannot silently equate P to the old model.

HOTFIX-02-FIX01 adds `--mountain-controls`, `--mountain-robustness <directory>`,
`--mountain-adverse <matrix-directory> <directory>` and `--mountain-memory <directory>`.
The robustness matrix covers the 360 F1 worlds plus nine upper-count controls;
its complete manifest pairs every candidate with actual Landmass bytes. The
independent `verify-mountain-candidates.cjs <matrix-directory>` now requires all
369 cases and cell-wise identity, replacing the old permissive CSV-subset audit.
Use `--mountain-performance` instead of `--elevation-performance` for current
revision-2 timing. Native measurement includes P (12 views, 7,389 rows); the
budget evaluator preserves historical replay and has 52 negative controls.
Sparse diagnostic retention and conditional budget observations remain distinct
from physical GPU memory, independent Auditor execution and formal acceptance.

HOTFIX-02-FIX02 adds `--mountain-snapshot-controls`,
`--mountain-identity <frozen-directory> <current-directory>` and
`--mountain-census <snapshot-directory> <fresh-directory>`. The robustness matrix
also writes exact little-endian P/previous fields and complete immutable
summit/recovery diagnostics. Identity requires all 369 payloads and 606 summits,
without regenerating historical fixtures. The census checks all raw/published
maximum plateaus, including low maxima and shifted plateau representatives.
Temporary prominence workspace reuse is checked against independent saddle
floods. P03 now includes option 23 and rejects incomplete response coverage;
the budget evaluator has 53 negative controls, with unchanged limits.
