# E4-02 verification evidence

Developer evidence, not owner acceptance or the independent audit verdict.
The [delivery report](../../../../game/laboratory/e4-02.md) documents changes,
all test/build results, units/scales, buffer sizes and pending observations.
files.csv lists every affected path; captures.csv lists every image/hash.
visual/buffers.csv records actual GL buffer sizes for all 24 field frames.

Headless checks: Laboratory 24/24, Tectonics 38/38, menu 16/16 and full Grid
regressions including both 1,160,000-comparison BFS sets. Engine/Game Release
build logs report zero warnings/errors. The binary-audit folder records the
unchanged original Mantle bytes and input bindings. No WorldState, saves,
unimplemented geographic layer, E4-03/E5 or GATE-01 closure is introduced.

## Reproduce actual rendering in PowerShell

From the repository root, use new output directories to avoid overwriting
committed evidence. The retained source/project are validation tools, not a
second production renderer or application window:

```powershell
New-Item -ItemType Directory -Force .\output\e4-02-capture | Out-Null
Copy-Item .\tests\laboratory\validation\e4-02\FieldCaptureEntryPoint.cs.txt .\output\e4-02-capture\FieldCaptureEntryPoint.cs
Copy-Item .\tests\laboratory\validation\e4-02\Capture.csproj.txt .\output\e4-02-capture\Capture.csproj
dotnet run --project .\output\e4-02-capture\Capture.csproj --configuration Release -- .\output\e4-02-capture-rerun
```

One hidden NativeWindow supplies OpenGL 3.3; reflection instantiates and calls
the actual Game session, camera, renderer and presentation. No native user
window is manipulated. The tool manually advances real Grid/Tectonics once per
size, checks identical publication/Grid references on every view switch, reads
pixels into lossless PNG, verifies known buffer sizes and checks GL errors.
The same packed buffer is used for every field; no synthetic field values.

Actual device: NVIDIA GeForce RTX 3050 Laptop GPU, OpenGL 3.3.0 NVIDIA 592.00,
.NET 10.0.13, Windows API version 10.0.26200. Thirty-six screenshots cover eight
views x three sizes, Grid, selected-cell cards, zoom/pan, 400x300 compact mode
and a 2560x1440 scale-2 frame. Framebuffer scale tests are not native DPI events.
Explicit test-context buffer deletion passed, but native focus/input/minimize/
restore/window-close and driver storage retention still require owner/Auditor
evidence. INFO-02/MEM-01 remain open, PERF-01 remains pending E5; no FPS/VRAM
threshold or formal visual/GATE-01 acceptance is claimed.
