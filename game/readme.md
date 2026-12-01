# Game

Game owns graphical presentation and player input, not generation or simulation
rules. It uses C#/.NET 10, OpenTK 4.9.4 and OpenGL 3.3. All screens share the
single `EvolveWindow`; no additional native window or generator belongs here.

## Source organization

| Location | Responsibility |
| --- | --- |
| `Evolve.Game.csproj` | Executable and existing Engine reference; derive version metadata from root VERSION. |
| `EvolveEntryPoint.cs` | Start the native loop and dispose the window afterwards. |
| `EvolveWindow.cs` | Translate native events, route menu/LAB actions, scale client input to framebuffer space and manage graphics lifetime. |
| `GameVersion.cs` | Read exact AssemblyInformationalVersion, including v and patch zeros. |
| `menu/` | Button/key identities, input state, shared drawing/hit layout, presentation and style. |
| `rendering/` | PixelMenuRenderer and original LegacyBitmapFont, shared by menu and Laboratory. |
| `laboratory/` | Configuration/session adapters, UI layout, camera, picking and visualization of published Engine results. |

The SDK discovers these sources automatically; namespaces are unchanged.
C# headers/comments follow [AGENTS.md](../AGENTS.md).
[Laboratory documentation](laboratory/readme.md) describes controls, rendering,
current tectonic modes and unresolved native validation.

## Approved main menu and interaction

The menu shows EVOLVE, the real assembly version and exactly INICIAR, LAB,
OPCIONES, SALIR. Its original 5x7 bitmap font, Spanish accented capitals,
six-pixel advance, dark blue background, muted blue-gray buttons/thin borders,
subtle shadows and empty 12% footer remain approved. Unsupported glyphs retain
blank advance; lowercase maps to uppercase, including displayed v.

The historical visual reference is worldgeneration commit
`ef35e9f8865b02081c8f532a298a314e01091a8d`: UiRenderer glyphs,
Program button/background styling and GridLaboratoryLayout proportions.
At 1280x720, buttons are 360 pixels wide, about 51 high with 14-pixel gaps,
1.5-pixel borders and 3x4 shadows. The initial client size is 1280x720, minimum
400x300; fractional bitmap pixel sizes and scaled short-window layout are
existing choices. There is no TTF dependency, texture font or runtime download.

MainMenuInteraction owns press/selection/notice/exit state without OpenGL.
MainMenuLayout supplies identical button rows for rendering and hit detection;
gaps/shadows and right/bottom bounds do not activate. The window converts each
axis using the current framebuffer/client ratio.

- Left release activates only the same button that owned the press.
- Up/Down wrap; from no selection Down starts INICIAR and Up starts SALIR.
- Enter/Space activate on matching release, suppress repeats and default to
  INICIAR if there was no selection/hover.
- Pointer movement takes over selection and cancels keyboard presses;
  keyboard navigation cancels pointer presses. A stationary pointer does not
  override keyboard selection.
- Focus loss, pointer exit and client/framebuffer resize cancel pending presses.
- LAB opens the Laboratory inside EvolveWindow. INICIAR and OPCIONES retain
  their existing unavailable notices. SALIR requests the native close lifecycle.
  No normal world creation, active state or saves are implemented.

## Build, run and checks

From the repository root with the .NET 10 SDK:

```powershell
dotnet restore .\game\Evolve.Game.csproj
dotnet build .\game\Evolve.Game.csproj --configuration Release --no-restore
dotnet run --project .\game\Evolve.Game.csproj --configuration Release --no-build
dotnet run --project .\tests\menu\Evolve.Menu.Checks.csproj --configuration Release
dotnet run --project .\tests\laboratory\Evolve.Laboratory.Checks.csproj --configuration Release
```

The menu executable links actual production interaction/layout sources without
OpenTK or another UI implementation. It reports 16 named checks and a nonzero
exit code on failure; dotnet test is not its runner.

Confirm the compiled display metadata after rebuilding:

```powershell
$expectedVersion = (Get-Content .\VERSION -Raw).Trim()
$assemblyPath = (Resolve-Path .\game\bin\Release\net10.0\Evolve.Game.dll).Path
$actualVersion = [System.Diagnostics.FileVersionInfo]::GetVersionInfo($assemblyPath).ProductVersion
if ($actualVersion -cne $expectedVersion) { throw 'Display version differs from VERSION.' }
```

## Manual verification and limitations

1. Compare idle menu font/colors/title/version/buttons/footer with the approved
   design at 400x300, 800x600, 1280x720 and maximized sizes.
2. Check hover/pressed states, same-button release, invalid drags, matching
   Enter/Space releases, circular navigation and repeat suppression.
3. Cancel held inputs by focus change, pointer exit, resizing and input-mode
   changes; releasing afterwards must not activate an old action.
4. Verify INICIAR/OPCIONES notices, LAB navigation and unchanged LAB data when
   returning to activate INICIAR.
5. Test minimize/restore and cross-display DPI transitions; headless hit-bound
   checks do not establish native cursor scaling or event ordering.
6. In separate runs close with SALIR, X and Alt+F4. Record exit code zero,
   no lingering process and actual GPU resource disposal with appropriate tools.
7. Follow the [Laboratory checklist](laboratory/readme.md#requested-manual-visual-verification)
   for generated maps and all current views.

The entry point disposes the window; OnUnload disposes graphics before context
shutdown. Static source review and exit-intent checks do not prove native event
delivery or physical GPU resource reclamation. The historical closure below
does not mark those pending properties as verified.

## UI audit history

Historical record consolidated from [the baseline document](https://github.com/fgabo404/Evolve/blob/b0efc80612ab327764549b09277e9b8784d2bbde/game/audit.md). Its delivery dates, measurements and pending decisions describe that increment, not new CLEAN-01 execution or acceptance. Later authorizations are recorded in the current roadmap.

### Official closure — 2026-11-18

**Roadmap status:** CLOSED — Approved by the project owner.

**Independent audit verdict:** APPROVE WITH OBSERVATIONS.

**Audited commit:** `60b82a54025306367dcba40c8ba84c8ff529a5cc`

**Audited version:** `v0.0.06`.

The project owner supplied this audit outcome and authorized formal closure
after reviewing and approving the later `game/menu/` and `game/rendering/`
structure. The Auditor identified no confirmed critical or major defects.
This closure records that outcome; it does not perform a new independent audit
or claim that the Auditor executed the automated checks.

#### Observation dispositions

| ID | Observation | Accepted treatment |
| --- | --- | --- |
| AUD-01 | Roadmap stage/status inconsistency. | Resolved by this documentary closure: UI-01 through UI-04 are recorded as completed and accepted. |
| AUD-02 | Grammatical observation in the unavailable-feature message. | Correction deferred by the project owner. The existing message, including OPCIONES, is unchanged. |
| AUD-03 | DPI validation pending. | Known limitation; real DPI and cross-display validation remain pending. No execution is asserted. |
| AUD-04 | Display prefix `v` rendered with the `V` glyph. | Accepted by the project owner. The current bitmap font and its mapping are retained. Exact informational metadata still comes from root `VERSION`. |
| AUD-05 | Native-event and real resource-release validation. | Manual verification remains pending wherever sufficient evidence is absent. Code review and exit-intent checks do not establish native/GPU cleanup. |

#### Later structural approval and development evidence

The independent audit examined **`v0.0.06`**, not the later **`v0.0.07`**
reorganization at commit `9db15d1e614edf88b37137b112868eb32b58d0e9`.
The owner approved that subsequent structure. Development recorded:

- 16/16 automated checks passed after moving the files.
- Release build succeeded with zero warnings and errors.
- Whitespace verification passed.
- A comparison of all 13 C# source files preserved their non-comment contents;
  no functional changes were identified by the development review.
- Built informational metadata matched `v0.0.07`.

These are executed development checks and a development source review, not an
assertion that the Auditor independently tested or reviewed `v0.0.07`.
Historical evidence and the manual checklist above remain available. DPI,
native events and real resource release are not marked as verified by closure.

The `v0.0.08` closure changed only documentation and root `VERSION`. Approved
interface decisions, including the single `EvolveWindow` policy for future
screens, were recorded in the completed roadmap and are now maintained in
`readme.md`. The retired roadmap remains in Git history. No navigation, new
screen, source-code change or observation-related correction was implemented
in that closure.

#### Closure validation performed by development

The following commands were executed on 2026-11-18 for the documentary closure:

```powershell
dotnet run --project .\tests\menu\Evolve.Menu.Checks.csproj --configuration Release
dotnet build .\game\Evolve.Game.csproj --configuration Release
git diff --check
```

Results: 16/16 checks passed; Release build succeeded with zero warnings and
errors; whitespace verification passed. Built informational metadata was read
from `Evolve.Game.dll` and matched root `VERSION` exactly: `v0.0.08`.
The change list was restricted to the interface roadmap (retired after closure),
`audit.md`, `readme.md` and root `VERSION`; no C# source, project or test code was
changed. These are development validation results, not a new Auditor execution.
No manual GPU, DPI or native
event verification was performed for this closure.

### Completed roadmap retirement

After official closure, the project owner authorized deletion of the completed
interface roadmap without moving it or retaining a working-tree copy. The
closure document remains available in Git at commit
`e55644686a83dec18be47078b23c978ae29b6305`.

The approved interface decisions are maintained in `readme.md`. All historical
audit evidence, the verdict and observation dispositions above remain valid;
retirement does not mark pending DPI, native-event or GPU resource-release
checks as completed. No replacement roadmap or new development is authorized
by this retirement.
