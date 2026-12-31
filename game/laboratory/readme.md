# World Generation Laboratory

LAB-GRID-02 including FIX01 is formally owner-accepted, as confirmed in the
WG-00-D authorization. The E4-02 extension (v0.0.51) provides eight real tectonic
views. The owner declares E4-03 manual validation **7/7 PASS** and formal
WG-01-E4 closure with observations, as communicated in WG-CLEAN-01-FIX01.
This is owner-reported manual validation, distinct from independent technical
checks. [historical E4-02 evidence](https://github.com/fgabo404/Evolve/blob/4f37e702e06c166e9474c1d76060719fbc81644f/game/laboratory/e4-02.md) retains the historical developer checks and
offscreen images. WG-01, E5 and GATE-01 were later formally owner-closed after
the definitive favorable independent audit, retaining documented limits.
WG-02-B prepares three Landmass views and is formally owner-accepted. Follow-up
MINOR-01/MINOR-02 corrections are formally owner-accepted in the WG-02-C1
authorization. The owner formally accepts real Pangea, FIX01 and LAB-WRAP-01
in the C2 authorization. v0.0.63 adds Continents through the same
real LandmassLayer, subsequently formally owner-accepted. Earlier rejected C3 deliveries were reverted. The owner-approved hierarchical compression-guided Archipelagos 1.80 implementation is now enabled at v0.0.64; v0.0.65 FIX01 resolves the two known coverage failures without UI changes; C3/FIX01, C4 and D are subsequently formally owner-accepted after favorable independent audits. WG-02 is technically closed; administrative closure follows cleanup review.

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
- Final Elevation alone shows the published integer height at each visible cell
  center when camera scale reaches 18 framebuffer pixels per world unit. Zooming
  out hides labels automatically. Cached 0-99 bitmap strings, integer pixel
  origins and dark backplates preserve contrast; no extra selector is added.
  `ElevationCellLabels` culls visible rows/columns and cylindrical images without
  frame allocations. `HexGridRenderer` shares the existing bitmap renderer in
  batches of at most 256 labels, without persistent per-cell text geometry.
- Selecting a cell in final Elevation shows its published byte and conceptual
  40 m/unit equivalent first, then signed rounded B/T/M/D/P contributions and
  general identifiers/coastal distance/profile. The final value never comes
  from adding rounded display values. DATOS TECNICOS expands the complete
  existing diagnostics with their unchanged G9/G17 formats; it starts collapsed
  for a new publication or after leaving the view, retains the preference across
  cell selection, and scrolls within the existing sidebar. `ElevationCellInspection`
  caches this read-only projection; layout/hit detection share the toggle bounds.
- Revision-3 Elevation adds Coastal Transition as option 24, preserving every
  previous view ID. Its fixed -60..0 scale shows real engine C diagnostics over
  the same published cohort; legacy revisions keep the option unavailable.
  Final Elevation shows previous B/T/M/D/P height and signed C alongside its
  published final byte. The approved small fonts, zoom, picking, cylindrical
  navigation and final-view-only cell labels remain unchanged.

## Continuous horizontal navigation (LAB-WRAP-01)

v0.0.61 adds an authorized technical interlude, formally owner-accepted in the C2
authorization. See the [permanent Landmass guide](../../engine/worldgen/layers/landmass/readme.md).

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

Historical LAB-WRAP-01 developer evidence used real Small/Medium/Large Pangea
sessions (seed 0, three manual RunNext calls), not synthetic executors. Its 60
PNGs covered twelve views, seam selection, crossing, min/max zoom, wide viewports
and simulated framebuffer DPI. The phase-specific capture tool and evidence were
retired during authorized cleanup; see [the historical tree](https://github.com/fgabo404/Evolve/tree/7a7d8d3fabab56a6ffd86896646eb3d30e3fbf42/output/lab-wrap-01-capture).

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

The retired phase capture tool is not a current reproduction dependency.
Permanent headless coverage remains in tests/laboratory/. To review the current
application, build Game Release and run its normal entry point. Actual input,
monitor DPI transitions and visual quality require native manual review;
offscreen checks do not establish native event or monitor verification.

Manual review: for all sizes, generate Grid/Tectonics/Pangea; pan through several
east/west turns in every view, select the same seam cell in different images,
zoom at the pointer across the seam, use min/max zoom, resize/move across DPI
scales, minimize/restore, toggle B/V, switch views and return to menu. Confirm
unchanged inspection/publications, no horizontal blank strip or camera jump,
and unchanged nonperiodic polar edges. LAB-WRAP-01 is formally owner-accepted; these historical checks retain their
original measured scope and do not imply new native validation.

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
capabilities include the real LandmassLayer for WorldType.Pangea and WorldType.Continents. It consumes
published Grid/Tectonics through CORE; no synthetic executor ships in Game.
Archipelagos now uses the real production generator and existing three Landmass views. RealEarth retains NO DISPONIBLE. Bounded coverage failures leave Landmass unpublished and display the existing failure state; no placeholder geography is shown.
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

Historical [WG-02-B offscreen evidence](https://github.com/fgabo404/Evolve/tree/7a7d8d3fabab56a6ffd86896646eb3d30e3fbf42/output/wg02b-capture) used:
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

### Real Landmass manual validation

For each size and implemented WorldType, enter seed 0, -1, Int64.MinValue,
Int64.MaxValue or 1, create a session, then explicitly generate Grid, Tectonics
and Landmasses. Inspect TIERRA Y OCEANOS, MASAS TERRESTRES, COSTAS and the same
world's tectonic plates; scroll the sidebar/cell card for counts and selection.
View switches must preserve publication, camera and selection without generation.
Confirm zoom/pan, fit, return to menu and unsupported WorldType gating. INICIAR
still reports unavailable; no active game or save is created.

Historical [Pangea developer captures](https://github.com/fgabo404/Evolve/tree/7a7d8d3fabab56a6ffd86896646eb3d30e3fbf42/output/wg02c1-capture)
contained 75 real screenshots and environment/hash records. These used normal
production sessions on a hidden OpenGL context, not native input or independent
visual reproduction. Their retired diagnostic is not part of the current build.
See the [Landmass guide](../../engine/worldgen/layers/landmass/readme.md) for
accepted generator policies and limitations. Cleanup creates no new graphical
or physical GPU-memory release evidence.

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
[Actual offscreen captures](https://github.com/fgabo404/Evolve/blob/4f37e702e06c166e9474c1d76060719fbc81644f/tests/laboratory/validation/e4-02/readme.md)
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

WG-01/E5/GATE-01 were subsequently formally closed; INFO-02 is closed and
MEM-01/PERF-01 are closed with the measured limits documented below.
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


## Accepted native gate provenance and resource limits

WG-01/E5/GATE-01 are formally closed; the following historical evidence preserves
its actual provenance, not new native input or physical memory claims. Retired
capture tools/logs are recoverable from Git; they are not clone dependencies.

| ID | Native status | Evidence available / responsible person's pending action |
| --- | --- | --- |
| N01 | PASS — owner declaration | Existing Pangea/Small/0 manual session declaration; no new native claim. |
| N02 | PASS — owner declaration | Manual Grid then Tectonics, one stage per action; not rerun. |
| N03 | PASS — owner declaration | Native N/G, repeated/held-key behavior; not rerun. |
| N04 | PASS — owner declaration | Visible fourteen-region/three-size inspection; not rerun. |
| N05 | PASS — owner declaration | Native B/V, view changes and persistent Grid; not rerun. |
| N06 | PASS — owner declaration | Interior/seam/polar selection and sidebar values; not rerun. |
| N07 | PASS — owner declaration | Wheel/right-drag/arrows/F and alignment; not rerun. |
| N08 | PASS — owner declaration | View changes and menu/LAB return without regeneration; not rerun. |
| N09 | PASS — owner declaration | Unavailable INICIAR before/after LAB; not rerun. |
| N10 | PASS — owner declaration | Resolution/control alignment checklist; no unprovided exact monitor metadata inferred. |
| N11 | PASS — owner declaration | DPI/monitor checklist; no unprovided physical setup or per-scale capture inferred. |
| N12 | PASS — owner declaration | Maximize/restore/resize with pending input; not rerun. |
| N13 | PASS — owner declaration | Minimize/restore Large; not rerun. |
| N14 | PASS — owner declaration | Focus loss during presses/dragging; not rerun. |
| N15 | PASS — owner declaration | Normal owner window/driver execution; not independently rerun. |
| N16 | PARTIAL — technical diagnostic | Current Large-to-Small logical buffer policy measured below. Retained dormant allocations are explicit; physical driver reclamation remains unverified. |
| N17 | PARTIAL — technical diagnostic | Four isolated real EvolveWindow programmatic exits returned normally, with logical GL deletion and process termination verified. Native click/WM_CLOSE dispatch and physical GPU reclamation remain unverified. |

**N16: storage.** A real Large/seed-0 Grid and integrated Tectonics result were
rendered in MantleFlow to populate all relevant buffers. GL.GetBufferParameter
reported these logical buffer-store sizes in bytes:

| State | Grid lines | Plate fill | Boundaries | Arrows | Selection | Field colors |
| --- | ---: | ---: | ---: | ---: | ---: | ---: |
| Large flow | 7,680,000 | 11,520,000 | 63,184 | 46,464 | 0 | 5,760,000 |
| Clear session | 7,680,000 | 11,520,000 | 63,184 | 46,464 | 0 | 5,760,000 |
| Small Grid only | 1,920,000 | 11,520,000 | 63,184 | 46,464 | 0 | 5,760,000 |
| Small plates | 1,920,000 | 2,880,000 | 29,984 | 672 | 0 | 5,760,000 |
| Small flow | 1,920,000 | 2,880,000 | 29,984 | 38,400 | 0 | 1,440,000 |

ClearSession suppresses drawing (Grid vertexCount is zero) while retaining
allocated stores. Small Grid replaces only its line store; inactive tectonic
stores remain allocated with boundary/arrow draw counts zero. Small Tectonics
replaces geometry; the dormant Large color store remains until Small's colored
field is selected. That transition then replaces the color store. This is an
observed retention/replacement policy, not immediate deallocation or proof of
a leak. The selection buffer was unused in this targeted scenario. No algorithm
or buffer policy was changed to obtain different measurements.

**N17: lifecycle.** Four distinct diagnostic child processes hosted the actual
EvolveWindow. Two invoked the existing SALIR activation method programmatically
from menu/LAB; two called GameWindow.Close from menu/LAB. The LAB cases generated
Small Grid/Tectonics solely to populate owned GPU resources. Each Run returned,
the actual production OnUnload executed, renderer ownership fields were cleared,
and its stored GL handles were reset. Seven buffers (six Grid/field/overlay
stores plus the pixel renderer), six vertex arrays and one program were checked.

The shader was still current when deletion was requested: GL delete status
confirmed the pending deletion. Diagnostic UseProgram(0), BindVertexArray(0),
BindBuffer(0) and Finish released diagnostic/current bindings, after which
GL.IsBuffer/IsVertexArray/IsProgram rejected all saved names, with no GL error.
This proves deletion of logical GL objects under those diagnostic conditions;
it does not claim that the driver physically reclaimed the bytes immediately.

| Path | Diagnostic PID | Exit code | Process absent after wait | Native input |
| --- | ---: | ---: | --- | --- |
| Menu SALIR activation | 30304 | 0 | Yes | Not executed |
| LAB SALIR activation | 32744 | 0 | Yes | Not executed |
| Menu Close() | 25872 | 0 | Yes | Not executed |
| LAB Close() | 17504 | 0 | Yes | Not executed |

These processes execute production window code inside a diagnostic host; they
are not a claim that the user's existing Evolve.Game.exe was closed or that a
native title-bar close/WM_CLOSE was delivered. The storage diagnostic also
completed its own normal unload/exit successfully. No Kill was needed for these
successful checks.

**Physical memory limit.** nvidia-smi is available and identifies NVIDIA RTX
3050 Laptop / driver 592.00, 4,096 MiB total. Its per-process used_gpu_memory
returns N/A on this environment, including Evolve. RenderDoc/Nsight diagnostic
commands were not found on PATH. Windows wpr.exe is present, but GPUView/WPA/
xperf were not found on PATH and the standard Windows Performance Toolkit
directory is absent. Recorder availability alone does not provide an analyzed
per-process memory trace. Global used/free memory includes the desktop,
other applications and the user's existing game, so it cannot establish this
diagnostic's retained/freed bytes. No physical release, exact GPU peak or leak
absence is inferred from global counters, logical deletion or process exit.
For new native review, run Game normally, record exact build/version/PID and
GPU/driver/resolution/DPI. Test SALIR from menu, native X from menu, LAB-to-menu
then SALIR, and native X directly from LAB. Record termination and exit code;
do not force termination into PASS or close unrelated game processes. N01-N15
were already owner-declared PASS; this procedure is not a claim of rerunning them.
Use a capable per-process graphics resource/memory profiler before asserting
physical GPU reclamation. Logical GL deletion/process exit alone is insufficient.

Integrated views preserve invariant G9/G17 values; compression/extension/shear
are cm/year-equivalent diagnostics and Mantle is dimensionless. Glyph lengths
represent real magnitude, no interpolation/artificial fields; view switching
never calls generation. Motion/flow share a buffer; scalar modes draw no vectors.
The MINOR-01 phase diagnostic fix was formally accepted with E4: nineteen private
failure boundaries retain phase-specific causes without weakening CORE atomicity.

## Elevation contract preparation (WG-03-A)

ElevationVisualGeometry supplies fixed 0-99 colors and inspection from checked
ElevationData. Headless synthetic tests exercise this source and the existing
periodic camera/picker. It is not registered in the live selector or renderer;
normal Laboratory still exposes the same Grid/Tectonics/Landmass views only.
Elevation generation remains unavailable, including with complete prerequisites.
No fake terrain, extra camera/mesh/window or native GPU verification is introduced.
Live integration needs a complete authorized production result in a later increment.

## Continental Base selected profile (WG-03-B5)

The owner accepted B3/B4 and chose BALANCED for Pangea, Continents and Archipelagos.
After creating a session and manually generating Grid -> Tectonics -> Landmasses,
choose CONTINENTAL BASE from the existing VISTA dropdown. WorldType selects its
approved coefficients automatically. The productive Elevation stage remains
NO DISPONIBLE; no provisional ElevationData is published.

At B5 the selector had thirteen choices: the twelve previous Grid/Tectonics/
Landmass views and Continental Base. The experimental profile control and Coastal
Distance, Primary/Secondary Field, Clamping and Profile Difference choices are
removed. Historical internal helpers and their regression evidence remain; B5
does not authorize final cleanup. INICIAR remains unavailable.

The map retains fixed land 1-40 colors and blue oceans; no world extrema are used
for normalization. Selected-cell information retains CellId/LandmassId, geometric
coast distance, actual regional fields, L0/C/G/R and raw/final double values in G17.
The removed historical BASELINE delta is not displayed. Coast distance/Rows is
geometric, not physical or topographic. Residual Archipelagos saturation is accepted.

The existing mesh/color buffer, cylindrical repetitions, zoom/pan and picking are
reused. Returning to an existing view reuses its private diagnostics; upstream
layers never regenerate. Session/rebuild changes discard stale references.
LaboratoryViewport contains the exact camera/layout synchronization used by
EvolveWindow. Only changed Grid identity resets spatial bounds; ordinary view
transitions and menu reopening preserve camera position, zoom and selection.

B5 headless checks traverse that shared production controller with fitted and
user-navigated cameras over all nine type/size pairs, not an independent camera
fixture. A local native harness also exercises actual EvolveWindow menu/view
routing and OpenGL rendering with real upstream seed-0 worlds. Its captures and
logs stay ignored under output/elevation-b5/. Programmatic checks do not establish
manual input behavior, physical DPI or aesthetic approval on other machines.
The [Elevation roadmap](../../engine/worldgen/layers/elevation/roadmap.md) records
commands, numeric preservation, historical provenance and MINOR investigation.

Manual review: compare the three supported WorldTypes/sizes; enter Continental
Base, inspect land/ocean cells, zoom/pan across the seam, change among retained
views, return/reopen LAB, resize and change configuration. Confirm that the five
experimental views/profile selector are absent, the camera is retained on ordinary
transitions, stale data disappear on rebuild and Elevation stays unavailable.
Performance remains indicative until WG-03-F. B5 and WG-03-B are formally closed by the owner in the C1 authorization; C1 adds no Laboratory view.

B5 developer evidence: Laboratory 37/37; Elevation 50/50 plus final 3/3 controls,
90/90 productive BALANCED references, all 189 B2 and 270 B3 hashes unchanged.
Grid, Tectonics 38/38, menu 16/16, Mantle audit and nine-project Debug/Release
builds pass. Native window routing passes in all nine type/size pairs. The
[reproduction section](../../engine/worldgen/layers/elevation/roadmap.md#validation-and-reproduction)
contains commands; the original B3 cause remains undetermined and documented.

## Selected tectonic relief (WG-03-C3)

C2 is owner-accepted and BALANCED is definitively selected for all three supported
WorldTypes. The live selector has sixteen views: the original thirteen plus
TECTONIC RELIEF, ELEVACION PROVISIONAL and TECTONIC ALIGNMENT. Continental Base
remains available and unchanged. The experimental profile selector and Relief
Difference are removed. No BASELINE result is calculated or retained during normal LAB.

Create a LAB session and manually run Grid, Tectonics and Landmasses. Select a
relief view without executing Elevation. Scales remain relief -60..60 and provisional
0..99, with blue oceans and actual typed thin boundaries in Alignment. Colors alone
saturate; numeric doubles above 99 remain intact. The inspector retains actual
CellId/PlateId/LandmassId, Base, published Influence, approximate guide distances,
uplift/rift/shoulder/shear, raw/applied relief and provisional height. Only the
comparative delta is removed. Scroll to inspect all G9/G17 values.

One selected immutable result shares the exact Continental Base. Camera, zoom,
cell selection, request and upstream publications survive view switches and menu
reopening through LaboratoryViewport and EvolveWindow. Rebuild invalidates stale
private diagnostics. Existing meshes, color buffers, periodic repetitions and
selection overlays are reused; no new renderer or partial Elevation publication.

The [Elevation roadmap](../../engine/worldgen/layers/elevation/roadmap.md) records
commands and results. Local evidence is under output/elevation-c3/, with real OpenGL
captures distinguished from CPU counterfactual maps. Manual review should cover
three types/sizes, all retained views, selected-cell values, zoom/pan across the seam,
resizing/DPI, menu reopening and upstream reconstruction. Programmatic captures
do not close accepted native-input, physical-DPI, GPU-memory or minimum-zoom limits.
C3 remains subject to independent audit and formal owner acceptance.

C3 developer execution: Laboratory 39/39 isolated, Elevation 57/57, Tectonics 38/38,
menu 16/16, Grid V01-V06 and a fresh Mantle audit PASS. Debug/Release solution builds
have zero warnings/errors. Programmatic OpenGL routes pass at all nine type/size
pairs; 46 native captures show the four retained Base/relief views, inspection and
selector. One selected result is retained; no profile control or difference view
is present. These results do not replace manual owner input/DPI/visual acceptance.


## D2 Mantle diagnostics

Historical workflow, superseded by the selected D3 path below.

After creating a supported world and generating Grid, Tectonics and Landmasses,
use VISTA to select ELEVACION PROVISIONAL, MANTLE ADJUSTMENT or MANTLE ALIGNMENT.
MANTO EXPERIMENTAL immediately below the view selects BASELINE, BALANCED or
DYNAMIC. The default is BASELINE. Camera, zoom, selected cell and publications
stay in the same session when selecting a profile.

Provisional Elevation displays B + T + M with the fixed 0-99 palette. Mantle
Adjustment shows applied values at fixed +/-12. Mantle Alignment maps the
original terrestrial SignedVertical on fixed +/-1, with ocean blue and the
corresponding actual adjustment in the inspector. Continental Base, Tectonic
Relief and the B + T Tectonic Alignment remain available. Inspect a cell and
scroll for profile limits, input, scaled and applied contributions, limit
activation, exact provisional height and the delta from BASELINE. Press B as
before in the tectonic views that expose boundary controls. Reopen Laboratory or
regenerate to check that readings follow the active publications. Diagnostics
stay private. See the [Elevation roadmap](../../engine/worldgen/layers/elevation/roadmap.md#d2-validation).


## D3 selected Mantle

The live view selector retains Continental Base, Tectonic Relief, Tectonic
Alignment, Mantle Adjustment, Mantle Alignment and Provisional Elevation.
Mantle uses owner-selected BALANCED automatically. The temporary MANTO
EXPERIMENTAL selector and baseline delta are retired. The inspector retains
input, gain, amplitudes, response stages and limit states. Previous D2
instructions describe the historical calibration workflow.

Camera diagnostics can be run with --camera-diagnostics on Laboratory Checks.
They report independent strict-zero allocation and bounded-origin conditions
after each measured section. Logs live under output/elevation-d3/camera-diagnostics/.
Native input, physical DPI and driver memory limits remain documented.


## E2 Terrain Detail comparison

E2 adds DETALLE EXPERIMENTAL (Baseline/Balanced/Rugged), initially Baseline.
TerrainDetailDisplay owns the G17 numerical inspector; TerrainDetailDiagnostics
is the shared immutable engine reader. Session switches small readers without
regenerating Grid/Tectonics/Landmass, changing progress, camera, zoom or selection.
Twelve Elevation views coexist with the prior Grid/Tectonics/Landmass views.
The six added views are Terrain Detail, Regional Detail, Intermediate Detail,
Local Detail, Terrain Adaptation and Detail Difference. Their fixed scales are
respectively +/-10, +/-5, +/-4, +/-3, 0..1 and +/-20. Provisional Elevation is now
B+T+M+D (display 0..99 only); Tectonic Alignment remains B+T and Mantle Alignment
remains original SignedVertical. Oceans differ from zero-valued terrestrial data.
Variant changes invalidate only dependent colors/text; no persistent sample cache
or second renderer is added. Rebuild clears the diagnostic and color-cache refs.
The existing scrolled configuration/inspection cards support the added controls.

Release Laboratory checks pass 41/41. Native OpenGL probes exercise the actual
window routes for nine real type/size worlds, three variants and twelve views
(324 routes), with 73 local captures. The inspector checks real double values;
old Alignment color-buffer content stays identical across variant switches.
Physical input, physical DPI, driver memory lifetime and owner visual acceptance
are not established by these programmatic probes. CPU maps are separate evidence.
The [Elevation guide](../../engine/worldgen/layers/elevation/readme.md#selected-terrain-detail-and-final-composition)
records configuration tables, replay commands, recommendations and limitations.
E2 is pending review/audit/selection; no final profile is selected and no
ElevationData is published. Existing navigation and unavailable INICIAR remain.


## E3 complete Elevation

The owner accepts E2, selects BALANCED for all three implemented WorldTypes and
approves final clamp/round quantization. The E2 section above is historical;
DETALLE EXPERIMENTAL and Detail Difference are now removed. Eleven Elevation
views remain (23 total selector options). Elevation replaces the provisional
view at its existing position and reads completed ElevationData bytes directly.
Its fixed 0-99 palette is unchanged. The ten decimal contribution/guide views
remain available after their prerequisites, with Tectonic Alignment B+T and
Mantle Alignment original SignedVertical unchanged.

Create a LAB session and manually execute Grid, Tectonics, Landmasses and then
Elevation. CORE alone executes/publishes stages; normal INICIAR and all later
layers remain unavailable. Final Elevation is disabled until the real byte
publication exists. The selected-cell panel labels the final integer separately
from G17 diagnostic B/T/M/D values. Rebuild invalidation drops the final view
and renderer cache without losing the camera or valid preceding diagnostics.
View changes never regenerate results. Existing color/mesh resources are reused.

Headless checks exercise all nine type/size pairs, final byte-derived colors,
manual generation, camera/selection/navigation, invalidation and deterministic
rebuilding. Native OpenGL probes verify every final uploaded vertex color against
published bytes, fixed buffer identity and actual window stage-button rebuilding.
Developer captures are programmatic evidence; physical input/DPI, driver memory
release and owner visual acceptance remain distinct. Recolor performance stays
an F observation. The [Elevation guide](../../engine/worldgen/layers/elevation/readme.md#selected-terrain-detail-and-final-composition)
contains exact contracts, results and replay commands. E3 awaits review/audit/
acceptance; accepted roadmap progress remains 62.5% and F/G are not started.

E3 developer verification: Laboratory 41/41; native OpenGL 99 view routes over nine real worlds, 57 captures, every final uploaded color checked against its published byte. Existing strict camera assertions and 216 diagnostic sections per Debug/Release configuration pass. No physical-DPI/input or driver memory approval is inferred.


## E3-FIX01 ocean color

ARCH-E3-01 corrects only the final published Elevation color branch: height 0 is
Ocean blue, while heights 1-99 keep the existing land transfer function. The new
independent RGB regression reproduces the original error, covers every land
height and preserves the accepted real E3 payload digest. Other views, geometry,
profiles and quantization are unchanged. E3-FIX01 v0.0.87 awaits independent/visual
review; formal progress remains 62.5%. Native evidence is local under
output/elevation-e3-fix01; synthetic palette fixtures remain test-only.

FIX01 developer verification: Elevation 67/67 and Laboratory 42/42 PASS; the independent ocean regression fails on the original code and passes after correction. Debug and Release solution builds pass with zero warnings/errors. Native OpenGL verifies 11,754 ocean cells, 8,246 land cells and 201,773 visible blue pixels, with the original E3 payload SHA-256 unchanged. All 131 relative documentation references and git diff --check pass. ARCH-E3-01 is technically addressed pending review; formal progress remains 62.5%.

## F1 owner acceptance record

The F1 authorization formally accepts E3, E3-FIX01 and WG-03-E and closes ARCH-E3-01. This supersedes earlier pending-review statements. Accepted Elevation roadmap progress is 75%. F1 performs headless numerical/morphological validation without changing Laboratory; graphical performance remains reserved for F2. No new native-input/DPI/driver-memory approval is inferred.

## F2 performance evaluation

F1 is formally owner-accepted; accepted Elevation progress remains 75%. F2
measures all eleven Elevation options on real data, with separate CPU recolor,
OpenGL submission/query/completion and programmatic interaction observations.
The existing pixel batch now uploads a borrowed list span instead of allocating
a full copy; order, bytes and storage stay unchanged. All 29 native before/after
PNG pairs are identical; mean steady allocation medians drop 99.523%. Some
interactive tail measurements worsen, so no blanket FPS improvement is claimed.
The [Elevation guide](../../engine/worldgen/layers/elevation/readme.md#conditional-performance-budgets)
records raw-methodology/results, proposed budgets and ownership limitations.
The [native runner](../../tests/laboratory/performance/run-performance.ps1)
reproduces from templates without changing Game visibility or normal dependencies.
Hidden-window/VSync-Off programmatic tests do not establish human input/DPI,
compositor latency or physical driver VRAM release. INFO-E2-04 is technically
evaluated pending independent review; F2 is not formally accepted here.

## F3 acceptance and final regression record

F2, INFO-E2-04 closure and the eight conditional performance references are
formally accepted by the owner in F3 authorization; PixelMenuRenderer stays
unchanged from accepted F2. F3 native validation covers ten diagnostics and
published Elevation across all nine type/size combinations; 29 captures match
F2 exactly and publication/buffer identities remain stable across views. Four
new conditional timing deviations remain visible (rebuild, first display, upload
and frame); allocations and sampled memory remain within observed targets.
No optimization, recalibration or UI change is made in F3. The
[Elevation guide](../../engine/worldgen/layers/elevation/readme.md#conditional-performance-budgets)
records full numerical/native outcomes, scope/statistical/retention limits,
original consoles and independent-replay material. Physical input, DPI,
compositor/default-VSync latency and physical VRAM release are not established
by the hidden programmatic probe. The owner subsequently accepts F3/F and all
four conditional performance deviations in G authorization; progress is 87.5%.
G consolidation remains subject to independent audit and owner acceptance.


## G consolidation

G preserves all production Laboratory facades, the renderer optimization and the
strict camera controls. Byte-identical F2 capture copies are replaced by links to
the retained F3 capture set; original raw timings and unfavorable observations
remain available. No new native-input, DPI or physical GPU-memory claim is made.


## HOTFIX-01 elevation inspector formatting

The owner accepts G and closes MINOR-F3-01. All eight WG-03 stages are accepted;
WG-03 remains open for the owner's manual validations. HOTFIX-01 (v0.0.92) rounds
height/contribution text to the nearest integer, midpoint ties away from zero.
RMS, noise, adaptation, factors and amplitudes retain decimals. Internal doubles,
colors and generation are unchanged; final height still reads the published byte.
No new view or automatic overall WG-03 closure is introduced.


## HOTFIX-02 exceptional mountain systems

The 24-option selector retains existing identities and appends Exceptional Mountain
Systems (option 23). It requires completed revision-2 Elevation. Muted untouched
terrain, yellow intervention regions and magenta selected summits share the
existing mesh/buffers and cylindrical camera. The legend is categorical; 40 m/unit
is conceptual. The panel reads prior B+T+M+D, P and the final published byte, with
HOTFIX-01 integer formatting. No stage runs on view switching; the diagnostic P
cache is derived once from the same immutable cohort and cleared on replacement.
Missing/historical revision-1 data disables this option. Generation, publication,
retry and invalidation remain owned exclusively by CORE. Real Small/Medium/Large
OpenGL captures and programmatic pan/zoom/selection checks are under
output/elevation-hotfix-02; manual input/DPI, physical VRAM release and final
visual acceptance are not inferred. The overall WG-03 remains open.

## Final Elevation consolidation

The owner formally accepts HOTFIX-03, HOTFIX-04 and HOTFIX-04-FIX01 in the
v0.0.101 authorization. Laboratory source, all views, the inspector and labels
are unchanged. Current Elevation data is locked by the accepted 369-world
revision-3 archive; earlier revision readers remain compatible. The original
eight performance objectives remain, including conditionally accepted primary
630.90/783.60/104.41 ms rebuild/first-display/diagnostic deviations. Original raw
favorable/adverse and reverse-order evidence is preserved; physical input/DPI,
instantaneous memory and driver VRAM limits remain distinct from owner acceptance.
See the [accepted reference and residual guide](../../engine/worldgen/layers/elevation/readme.md#definitive-reference-archive).
WG-03 remains open until the owner separately authorizes closure.
