# Laboratory-only Interface Checks

**Historical E4-02:** that delivery ran 24 checks, retaining all prior 19.
It additionally links TectonicView, TectonicDisplay and TectonicFieldGeometry:
eight exhaustive value/color mappings, actual range extrema, glyph directions
and proportional lengths, nine-option popup/DPI/hit behavior, immutable view
switching, failure/retry/rebuild and legacy unavailable fields. Expectations
come from actual published data; no OpenTK is loaded by headless checks.
The linked legacy M fixture remains unchanged. See
[delivery](../../game/laboratory/e4-02.md) and
[offscreen GPU evidence](validation/e4-02/readme.md). Developer rendering evidence
does not replace native input/DPI/driver lifecycle review or owner acceptance.

```powershell
dotnet run --project .\tests\laboratory\Evolve.Laboratory.Checks.csproj --configuration Release
```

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
in the [Laboratory guide](../../game/laboratory/readme.md#continuous-horizontal-navigation-lab-wrap-01)
and [existing Landmass roadmap](../../engine/worldgen/layers/landmass/roadmap.md#lab-wrap-01-technical-interlude).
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
[manual verification checklist](../../game/laboratory/readme.md#requested-manual-visual-verification).
The original Laboratory/FIX01 design is accepted. C+FIX01 were subsequently
owner-accepted at v0.0.40. The owner now declares E4-03 manual validation
**7/7 PASS** and formal E4 closure with observations. This is distinct from
independent technical checks and from the headless suite's execution;
E5 and GATE-01 were subsequently formally owner-closed. See the [current status](../../engine/worldgen/layers/tectonics/e-roadmap.md).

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
[WG-01-C delivery](../worldgen/tectonics/validation/wg01d/readme.md#historical-c-delivery).
Native rendering/input/DPI, minimized windows and GPU retention/disposal still
require the owner's manual evidence and independent audit.
