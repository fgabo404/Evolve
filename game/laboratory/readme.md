# World Generation Laboratory

LAB-GRID-02 including FIX01 is formally owner-accepted, as confirmed in the
WG-00-D authorization. The E4-02 extension (v0.0.51) provides eight real tectonic
views. The owner declares E4-03 manual validation **7/7 PASS** and formal
WG-01-E4 closure with observations, as communicated in WG-CLEAN-01-FIX01.
This is owner-reported manual validation, distinct from independent technical
checks. [E4-02 evidence](e4-02.md) retains the historical developer checks and
offscreen images. WG-01, E5 and GATE-01 were later formally owner-closed after
the definitive favorable independent audit, retaining documented limits.
WG-02-B prepares three Landmass views and is formally owner-accepted. Follow-up
MINOR-01/MINOR-02 corrections are formally owner-accepted in the WG-02-C1
authorization. The owner formally accepts real Pangea, FIX01 and LAB-WRAP-01
in the C2 authorization. v0.0.63 adds experimental Continents through the same
real LandmassLayer. The owner accepts C2 in the C3 authorization. v0.0.64 adds experimental Archipelagos to the same pipeline; architecture and visual review remain pending.

Only LAB opens this screen within EvolveWindow. INICIAR remains unavailable:
it opens no configuration screen, runs no generator and preserves retained LAB
data. Normal creation, active WorldState and saves remain unimplemented.
The approved blue sidebar/map design, bitmap font and controls are unchanged.

## Navigation and manual generation

- The scrollable left sidebar contains type, size, seed, view, actions, eight
  stage cards and selected-cell information. Back navigation stays pinned;
  the right canvas uses uniform scaling without stretching hexagons.
- Type/size choices use existing WorldType/MapSize enums. Seeds are signed
  64-bit integers: digits, leading sign, Backspace/Delete. Invalid, incomplete
  or overflowing input cannot create a request. R explicitly randomizes using
  framework cryptographic bytes without consuming deterministic stage streams.
- CREAR SESION / N (or Enter while editing seed) creates a pending context only.
  A stage click / G calls RunNext exactly once for the next implemented stage:
  Grid, then Tectonics, then Landmasses for Pangea, Continents or Archipelagos. RealEarth stops
  after Tectonics; the five later stages remain unavailable, not completed.
- CONFIGURACION discards the temporary session/map, preserving editable settings.
  Escape closes a popup/edit first; back/Escape returns to the menu. Reopening
  LAB retains inspection state.
- Mouse or Up/Down/Enter selects dropdown options. Wheel scrolls the sidebar,
  open view dropdown or cell card according to pointer bounds. Resizing, focus
  loss and scrolling cancel pending presses/popups as appropriate.
- Wheel over the map zooms at the pointer; right drag/arrows pan; AJUSTAR/F fits.
  Click a hex to select its canonical CellId; seam neighbors keep original IDs.
  B toggles tectonic boundaries and V the existing vector overlay.

## Continuous horizontal navigation (LAB-WRAP-01)

v0.0.61 adds an authorized technical interlude on world-landmass; it does not
accept or extend WG-02-C1. Its audit resumes after this interlude is formally
closed. See the [existing roadmap](../../engine/worldgen/layers/landmass/roadmap.md#lab-wrap-01-technical-interlude).

Right drag/arrows can circle the world indefinitely in either horizontal
direction. No new toggle or screen is added. The engine's
FlatHexGeometry.PeriodWidth supplies the exact unit-radius period: 1.5 * Columns,
not the hex polygon bounding width (which is half a unit wider). The current
Grid, eight tectonic modes, three Landmass modes and selection all repeat.
Only X is periodic. Existing Y pan/zoom behavior and polar cell limits remain
unchanged: no vertical images or new camera clamp is introduced.

- EvolveWindow passes real Grid bounds and period when the Grid reference changes,
  rather than resetting the camera on view changes.
- GridCamera keeps CenterX in [0, period). Pan reduces the framebuffer displacement
  modulo the screen-space period before arithmetic, avoiding an ever-growing
  world origin. Zoom preserves the pointer's world point modulo the period.
  ToWorld returns local presentation coordinates; ToScreen projects the explicit
  image coordinate supplied by the caller. Whole-period origin changes merely
  relabel indistinguishable images and do not change the rendered scene.
- VisibleCopies computes the inclusive intersecting instance range with ceiling
  and floor against the camera viewport. Active arrow extents participate in
  culling; minimized/empty viewports draw no images. No image list is retained.
- HexGridRenderer reuses all six GPU buffers. The shared OpenGL 3.3 shader adds
  gl_InstanceID * period; the first instance offset is projected on the CPU in
  double precision. Instanced passes draw all fills, Grid lines, tectonic borders,
  arrows, neighbor highlights and selected outlines in that order. A later image's
  fill cannot erase another image's protruding glyph or selection.
- TectonicVisualGeometry stores a logical boundary once. Its periodic instance
  supplies the opposite seam image, removing the old duplicate physical cuts.
  Grid lines retain the same regular polygons and ordinary shared-edge overlap.
- GridVisualGeometry.Pick normalizes X and tests each canonical cell's nearest
  periodic polygon. Every image returns the original CellId; inspection reads
  the same immutable data. Picking remains linear and occurs only on clicks.
- PixelMenuRenderer.Begin resets the periodic uniform for ordinary UI/menu
  drawing. No font, colors, menu behavior, profile, geographic result, renderer
  instance, publication or per-image persistent mesh is added or duplicated.

### Executed graphics evidence and limitations

Local ignored source/project: output/lab-wrap-01-capture/. Actual production
sessions use Small/Medium/Large, Pangea seed 0 and the existing three manual
RunNext calls; no synthetic executor participates. The 60 PNGs under
output/lab-wrap-01-capture/final-evidence/ cover all twelve views, selected seam
cells, both crossing directions, min/max zoom, wide 3072x900 viewports and 150%
framebuffer-DPI simulation. checks.csv, timings.csv, memory.csv, environment.txt
and SHA-256 index accompany them. Earlier ignored capture tools target their
original delivery; use this interlude's diagnostic for current camera/rendering.

Real OpenGL checks compare complete map framebuffers after east/west one-turn
and million-turn translations (identical bytes for every view/size), test an
interior horizontal transect for unfilled seam pixels with a diagnostic clear
color, verify stable six buffer names/sizes and immutable publications, hash the
unchanged static Grid/fill buffer contents, and draw 600 navigation frames per
size. UI captures use the normal approved background. Selected-cell and arrow
repetitions are visible; no new geographic generation occurs during navigation.

One developer diagnostic run used .NET 10.0.13, NVIDIA RTX 3050 Laptop / OpenGL
3.3 driver 592.00. At 1280x720, minimum scale 0.01 required 326/218/164 instances
for Small/Medium/Large. Single observed Draw+glFinish costs were 55.700/71.262/
112.882 ms, versus 0.402/0.559/0.900 ms at scale 2 (two intersecting images).
Maximum scale 500 cost 0.321/0.518/0.864 ms. These are single warmed wall-clock
samples excluding UI, not statistical benchmarks or performance acceptance.
The full mesh is still processed for each visible image: extreme zoom-out has
substantial GPU cost and tiny/unreadable hexagons. No LOD policy is introduced.

Three 200-frame batches per size retained identical buffer names/sizes. Forced-GC
managed memory of the whole diagnostic host was approximately 25.48-25.51 MB,
26.50-26.52 MB and 27.95-27.97 MB, with no monotonic per-turn growth. These totals
include reflection/report/runtime caches; production camera tests separately
measure zero navigation allocations. Logical GPU storage reuse and stable
observations do not prove physical driver-memory reclamation.

Reproduce locally with a new destination after building Game Release:

```powershell
dotnet run --project .\output\lab-wrap-01-capture\Capture.csproj --configuration Release -- .\output\lab-wrap-01-visual-rerun
```

The diagnostic is local ignored tooling, not guaranteed in a fresh clone.
Permanent headless coverage remains in tests/laboratory/. Actual mouse/keyboard
feel, monitor DPI transitions and owner visual acceptance remain manual; offscreen
DPI/resizing checks do not claim native event or monitor verification.

Manual review: for all sizes, generate Grid/Tectonics/Pangea; pan through several
east/west turns in every view, select the same seam cell in different images,
zoom at the pointer across the seam, use min/max zoom, resize/move across DPI
scales, minimize/restore, toggle B/V, switch views and return to menu. Confirm
unchanged inspection/publications, no horizontal blank strip or camera jump,
and unchanged nonperiodic polar edges. Independent audit and formal owner
acceptance of LAB-WRAP-01 remain pending; WG-02-C2 is not started.

## Published views and cell values

Grid is a separate entry alongside eight Tectonics views:
Plates, Motion, Compression, Extension, Shear, MantlePotential, MantleFlow and
VerticalMotion. Views read one published TectonicData and never call RunNext,
change the context, regenerate fields or reset the camera/selection.
Legacy buffers disable unavailable channels instead of supplying artificial zeros.

Plates retain stable fourteen-color territories. Motion arrows use actual
direction/speed; flow vectors use published east/south X/Y and magnitude.
Compression/Extension/Shear legends use diagnostic cm/year-equivalent values;
Mantle is dimensionless, not physical mantle velocity. Unsigned colors use
actual maxima; signed colors use symmetric ranges with neutral zero.
Vertical intensity is resolution-dependent. Zero vectors draw no arrow.

The scrollable information card reads actual CellId, offset/geography,
plate/area, motion, boundary distance, C/E/S and every Mantle channel.
Float/double values use G9/G17 respectively. Eight small range records are
cached per result; rebuilds discard stale references.

## Responsibilities and rendering

WG-02-B appends TIERRA Y OCEANOS, MASAS TERRESTRES and COSTAS after the nine
existing Grid/Tectonics options. Landmass options are disabled until a complete
published result passes the unchanged LandmassData reader. Normal production
capabilities include the real LandmassLayer for WorldType.Pangea, WorldType.Continents and WorldType.Archipelagos. It consumes
published Grid/Tectonics through CORE; no synthetic executor ships in Game.
RealEarth retains NO DISPONIBLE for Landmasses.
Changing WorldType clears the old context and dependent visual references.

When valid Landmass data exists, the same scrolling column gains its coverage
bar, land/ocean percentages, total/land/ocean cells and land/ocean component counts.
Selection retains Grid/Tectonics values and adds explicit MASA TERRESTRE #N or
OCEANO #N and coastal SI/NO. Missing polar neighbors are not coast; the accepted
contract highlights both sides of real land/ocean adjacencies. No elevation or
depth is displayed. Future Elevation's sea=0/land=1..99 scale is independent.

LandmassVisualGeometry derives deterministic display colors from canonical IDs,
coverage from LandmassData, and vertex colors in the existing plate-grouped
triangle order. HexGridRenderer reuses its current fill/color buffers and static
Grid; no second renderer, mesh/topology or persistent per-cell copy is introduced.
Color uploads occur on publication/view changes. Tectonic boundaries/arrows remain
tectonic-only overlays. The selection overlay and visible Grid remain above fills.
The bitmap font adds only the missing #/% glyphs needed for labels/percentages.

Rebuild/failure/context replacement clears dependent Landmass references and
falls back to valid predecessor views. Viewing never invokes RunNext; the
orchestrator remains the sole progress/publication/rebuild authority. Invalid
test publications never become selectable maps or statistics. If checked
SelectView fails after a completed CORE stage, RunNextStage returns false and
preserves the specific diagnostic; it does not overwrite it with a completed
notice or change CORE's authoritative state/publication.

Local offscreen WG-02-B evidence is under output/wg02b-capture/evidence/:
14 PNGs explicitly named SYNTHETIC, actual center-pixel checks for all three
modes across Small/Medium/Large, unchanged GL handles/publications, statistics,
selection, compact popup and return to Tectonics. Grid/Tectonics are real;
Landmass comes exclusively from the test assembly's valid four-band fixture.
These are not generated geographic worlds or native input/DPI acceptance.


WorldConfiguration is the sole editable settings/seed model and constructs the
existing WorldGenerationSettings/GenerationRequest. LaboratorySession discovers
real HexGridLayer/TectonicPlatesLayer/LandmassLayer capabilities and supplies unavailable guards
for the remaining registry slots; those guards cannot produce fake results.
CreateSession creates context only; explicit RunNextStage advances once.

### Real Pangea validation

For each Small/Medium/Large size, select Pangea, enter seed 0, -1, Int64.MinValue,
Int64.MaxValue or 1, create a session, then explicitly generate Grid, Tectonics
and Landmasses. Inspect TIERRA Y OCEANOS, MASAS TERRESTRES, COSTAS and the same
world's tectonic plates; scroll the sidebar/cell card for counts and selection.
View switches must preserve publication, camera and selection without generation.
Confirm zoom/pan, fit, return to menu and unsupported WorldType gating. INICIAR
still reports unavailable; no active game or save is created.

Local developer evidence: output/wg02c1-capture/final-evidence/ contains all 75 real
screenshots (five per each declared case), cases.csv, sha256.txt and environment.txt.
Unlike the earlier WG-02-B images, these use the default production session,
without test injection. Same six GL buffer names and published references are
checked across views. Captures use one hidden OpenGL 3.3 context on NVIDIA RTX
3050 Laptop / driver 592.00, not native user input. Source and project are local
ignored diagnostics under output/wg02c1-capture/; they are not guaranteed in a
fresh clone. After building Game Release, rerun locally with a new destination:

```powershell
dotnet run --project .\output\wg02c1-capture\Capture.csproj --configuration Release -- .\output\wg02c1-visual-rerun
```

The contact sheet includes all fifteen land/ocean maps without selecting only
favorable shapes. See the [Landmass guide](../../engine/worldgen/layers/landmass/readme.md)
for assembly policy and experimental limitations. Existing native/DPI/GPU-memory
evidence retains its original scope; no new driver-memory release or independent
visual approval is inferred from these offscreen captures.
GenerationProgress is the sole authoritative progress source.

LaboratorySession shares private view-cleanup operations while preserving the
different policies for new sessions and invalidated results. Its existing
DescribeSelection API delegates to LaboratorySelectionText, which reads published
values and preserves all labels and invariant G9/G17 formats without owning state.

LaboratoryUiState owns editing/dropdowns/scrolling. LaboratoryLayout shares
drawing/hit bounds in framebuffer coordinates; window input uses the current
client/framebuffer ratios. LaboratoryPresentation uses the existing bitmap
renderer. GridCamera, GridVisualGeometry, TectonicVisualGeometry and
HexGridRenderer consume accepted Engine coordinates/topology/results.

LaboratoryPresentation composes the same map frame, clipped sidebar and pinned
navigation batches through private drawing methods. Configuration, progress,
selection and popup drawing retain their original order within the sidebar.

Draw order is active fill, always-visible thin Grid lines, enabled contrasting
boundaries, white vectors, then selection. There is no Grid-hide toggle.
Static geometry uploads once per grid/result replacement, not every frame.
The same position buffers and camera serve all modes; one RGBA8 color buffer
updates on mode/result changes and one arrow buffer is reused. Real flow arrows
sample 800/903/968 cells at Small/Medium/Large without invented interpolation.

Grid position storage is 1,920,000/4,320,000/7,680,000 bytes. Large fills add
11,520,000 position bytes; current RGBA8 colors use 1.44/3.24/5.76 MB across sizes.
Selection plus six neighbors needs at most 672 position bytes. Temporary CPU
upload arrays coexist; shared edges are drawn twice. These are logical buffer
sizes, not measured total driver memory. Construction is O(cell count) per
replacement and picking O(cell count) per click. Generation/first upload run on
the UI thread; no scheduling or performance budget is approved.

## Build and automated verification

From the repository root with the .NET 10 SDK:

```powershell
dotnet run --project .\tests\laboratory\Evolve.Laboratory.Checks.csproj --configuration Release
dotnet run --project .\tests\menu\Evolve.Menu.Checks.csproj --configuration Release
dotnet run --project .\tests\worldgen\grid\Evolve.WorldGeneration.Grid.Checks.csproj --configuration Release
dotnet run --project .\tests\worldgen\tectonics\Evolve.WorldGeneration.Tectonics.Checks.csproj --configuration Release
dotnet build .\engine\worldgen\Evolve.Engine.WorldGeneration.csproj --configuration Release
dotnet build .\game\Evolve.Game.csproj --configuration Release
```

The E4-02 developer record reports 24/24 Laboratory, 38/38 Tectonics,
16/16 menu, complete Grid regressions and clean Release builds. These historical
results are not new CLEAN-01 execution. Headless Laboratory checks exercise
actual production configuration/session/layout/camera/presentation logic.
[Actual offscreen captures](../../tests/laboratory/validation/e4-02/readme.md)
cover eight modes and all sizes; they do not prove native-event delivery,
DPI transitions, normal close or physical GPU reclamation.

## Requested manual visual verification

The owner declares **7/7 E4-03 manual checks PASS**. This records the owner's
validation, not a new Codex execution or independent Auditor verification.
The checklist below remains a reproduction guide; the declaration does not
independently verify each listed environment or close the historical native/
DPI/GPU observations, E5 or GATE-01.

```powershell
dotnet run --project .\game\Evolve.Game.csproj --configuration Release --no-build
$LASTEXITCODE
```

Record screenshots, client/framebuffer sizes, DPI, OS/GPU/driver and pass/fail:

1. Compare approved layout at 400x300, 800x600, 1280x720, maximized and
   100%/125%/200% DPI. Reach every control/card with scrolling.
2. Configure every type/size, invalid/extreme signed seeds and randomization.
   Create a pending session, manually generate Grid then Tectonics, and confirm
   later stages remain unavailable. No playable-world transition may occur.
3. At Small/Medium/Large inspect Grid plus all eight tectonic modes, legends,
   actual selected values, B/V overlays and switching without regeneration.
4. Verify uniform fit, pointer-anchored zoom, pan, selection, seam/polar cells,
   resizing, and state retained through LAB → menu → LAB.
5. Test focus loss during editing/clicking/dragging, minimize/restore and
   cross-display DPI changes; pending actions/popups must cancel correctly.
6. Activate INICIAR with mouse/Enter/Space after leaving LAB: only its existing
   unavailable notice appears and LAB results remain unchanged.
7. Close through SALIR, X and Alt+F4 separately; check exit code, process exit
   and real resource deletion. Record Large responsiveness without inventing
   universal FPS or memory thresholds.

INFO-02/MEM-01 remain open; PERF-01 is pending E5. E5 and GATE-01 are not closed.
The Auditor's .NET 10 native-execution limitation remains distinct from developer
builds, headless checks and offscreen GPU evidence.

## Non-blocking observations retained after acceptance

1. E4-03 has owner-declared manual validation (7/7 PASS). Independent technical
   verification of native input, DPI transitions and actual GPU lifecycle/
   resource deletion remains separate; the declaration does not close the
   historical GATE-01 matrix or remove the Auditor's .NET 10 execution limit.
2. GPU buffer retention is unchanged: returning to the menu retains the LAB
   session/mesh, and clearing a session resets draw counts without immediately
   shrinking the existing buffer allocation. A later upload replaces storage;
   disposal deletes it at window shutdown. This source-level behavior is not a
   measured driver-memory/lifecycle guarantee or evidence of a leak correction.

WG-00-D only records these observations; it changes no Laboratory code or UI.


## Laboratory delivery history

Historical record consolidated from [the baseline document](https://github.com/fgabo404/Evolve/blob/b0efc80612ab327764549b09277e9b8784d2bbde/game/laboratory/roadmap.md). Its delivery dates, measurements and pending decisions describe that increment, not new CLEAN-01 execution or acceptance. Later authorizations are recorded in the current roadmap.


### E4-02 - Published integrated tectonic views

Owner authorization at v0.0.50 / 3cdb01802dcb8039ce81007db8e6734d8303d839
permits the eight Tectonics views and E4-01 MINOR-01 diagnostics. Implemented
at v0.0.51, pending architectural review, independent audit and owner acceptance.
[E4-02 report](e4-02.md) records values/scales, lifecycle, CPU/GPU evidence and
limits. Original delivery gates below remain historical; no native/acceptance
gate is closed by this entry. E4-03, E5 and GATE-01 closure are unauthorized.
INFO-02/MEM-01 remain open; PERF-01 remains for E5. No new generation algorithms,
active State or Saves are introduced.

**Repository:** `fgabo404/Evolve`
**Working branch:** `world-grid`
**Authority:** explicit project-owner request for LAB-GRID-01.
**Engine baseline:** `v0.0.31`, `4f0049dba50f68b426c99bb7bafb749648c16d42`.
**Delivery version:** `v0.0.32`.
**LAB-GRID-01 status:** initial implementation delivered but not visually accepted; its visual design is superseded by corrective LAB-GRID-02 below.

### Independent scope

This separately authorized visual delivery neither advances nor closes
[WG-00](../../engine/worldgen/layers/grid/roadmap.md). D01–D11, accepted
WG-00-A/B/C and WG-CORE contracts remain unchanged. WG-00-D/E, other geographic
layers, saves and active WorldState integration are excluded.
The existing EvolveWindow presents menu and LAB; no second window or generator.

### Delivery gates

- [x] Inspect approved architecture, Grid and WG-CORE contracts.
- [x] Connect LAB and return to the menu within the existing window.
- [x] Configure existing size/type enums and a validated signed 64-bit seed.
- [x] Create contexts via CreateGeneration and execute only Grid via RunNext.
- [x] Inspect actual GenerationProgress and LayerData<HexGridDescriptor>.
- [x] Guard unavailable stages without producing candidate geography.
- [x] Cache regular outlines, use uniform zoom/pan, initial fit and canonical
      selection with engine IDs and geographic information.
- [x] Run production-model headless checks, menu/Grid regressions and Release builds.
- [ ] Complete manual visual/native-event/GPU-lifetime validation.
- [ ] Obtain independent audit and formal owner acceptance.

### Evidence and remaining limits

Developer evidence: 11/11 LAB checks, 16/16 menu checks and the complete
A/FIX01/B/C Grid suite passed, including 10/10 integration checks and 2,320,000
BFS assertions. Engine and Game Release builds reported zero warnings/errors.
See [readme.md](readme.md) for commands, file responsibilities, capability-guard
registration, rendering tradeoffs and the pending manual checklist.

No visual run, runtime shader approval, framerate budget, native DPI/focus
approval or actual graphics-resource-release observation is claimed.
Rendering work remains separate from pending WG-00 query-performance work.
This roadmap authorizes no follow-on delivery or branch merge.

### LAB-GRID-02 — Corrective redesign and world creation

**Authority:** explicit owner request and supplied principal reference image;
latest owner clarification keeps Evolve's original blue colors and uses the
reference for structure.
**Baseline:** `v0.0.32`, `db1900966bf49f22aa1c91131ef3cb4d2519d2d8`.
**Delivery:** `v0.0.33`.
**Historical status:** Laboratory design visually approved by the owner; the
INICIAR scope below is superseded by LAB-GRID-02-FIX01.

LAB-GRID-01 was not visually accepted. This correction replaces its full-width
toolbar with a scrollable compact left sidebar and large right canvas. LAB and
INICIAR reuse the same configuration, dropdowns, stage cards, map renderer,
camera and cell-information components. Accepted mathematical/core sources,
D01–D11, State and Saves remain unchanged. No WG-00-D/E or merge is authorized.

- [x] Shared enum-backed dropdowns, validated seed editing and explicit randomization.
- [x] Connect both LAB and INICIAR using tested production navigation.
- [x] LAB manual context creation and next eligible capability execution.
- [x] INICIAR automatic progression via the same core RunNext path, stopping at
      unavailable capability or failure, with a clearly partial map.
- [x] Show all eight canonical stages and distinguish actual completion/failure
      from unavailability; inspect only real completed Grid output.
- [x] Return to configuration/menu without finalization, playable-world claims,
      State promotion or persistence.
- [x] Preserve uniform-scale cached Grid visualization and add empty-map guidance.
- [x] Headless shared-screen/configuration/capability/layout tests and all menu/
      Grid regressions; clean Engine/Game Release builds.
- [ ] Compare native UI against the reference across sizes and DPI settings.
- [ ] Independently audit, resolve authorized observations and obtain owner acceptance.

Developer evidence: 18/18 shared-screen checks, 16/16 menu checks and the complete
A/FIX01/B/C Grid suite passed, including 10/10 integration checks and 2,320,000
BFS assertions. Both Release builds reported zero warnings/errors.
The corrected DPI test setup uses logical client sizes and physical framebuffer
dimensions consistently. See [readme.md](readme.md) for exact commands, UI/core
boundaries, remaining performance limits and requested manual verification.
LAB-GRID-02 does not retroactively approve LAB-GRID-01 or advance other increments.

### LAB-GRID-02-FIX01 — Laboratory-only interface

**Authority:** owner approval of the Laboratory appearance and explicit scope
correction: INICIAR must remain unavailable.
**Baseline:** `v0.0.33`, `ceaa289018b1a56eafe3417a0d64e6b4fb3c5b70`.
**Delivery:** `v0.0.34`.
**Status:** formally accepted by the owner, as confirmed in the WG-00-D authorization.

This correction supersedes only the earlier normal-creation scope. The approved
LAB presentation, layout, configuration, map and manual controls remain intact.
The normal-creation mode and automatic creation entry point are removed; reusable
configuration and presentation components remain available. LAB creates a pending
session and explicitly advances through RunNext once per manual request.

- [x] Restore INICIAR's original notice without opening or generating anything.
- [x] Preserve generated LAB data when INICIAR is activated after returning.
- [x] Preserve manual LAB controls and remove automatic normal creation.
- [x] Add production-model regression coverage and run Release checks/builds.
- [x] Owner confirmed formal acceptance of LAB-GRID-02 including FIX01 before WG-00-D.

Developer evidence: 18/18 Laboratory checks, 16/16 menu checks and the complete
A/FIX01/B/C Grid suite, including 10/10 integration checks and 2,320,000 BFS
assertions; Engine and Game Release builds with zero warnings/errors.
No new native visual/input/GPU verification is claimed. The owner's visual
approval and formal acceptance are separate from headless execution. The two
non-blocking observations remain visible in
[readme.md](readme.md#non-blocking-observations-retained-after-acceptance): native
input/DPI/GPU lifecycle evidence and retained GPU buffer allocation. Acceptance
does not claim those observations resolved; WG-00-D changes no Laboratory code.
WG-CORE, accepted Grid algorithms, D01–D11 and WG-00-D/E remain unchanged.

C3 uses the same production Laboratory presentation without new controls or
screens. The only capability change is real WorldType.Archipelagos Landmasses.
Its parameters, exact validation and local visual evidence are recorded in the
[single Landmass roadmap](../../engine/worldgen/layers/landmass/roadmap.md#wg-02-c3-delivery-and-review-boundary).
World creation through INICIAR and RealEarth remain unavailable. Native C3 captures
are programmatic evidence; existing manual/native-input, DPI, GPU-memory and
minimum-zoom performance limitations are not silently closed.
