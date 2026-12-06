# Accepted Pangea FIX01: retained WG-02-D evidence

Pangea/FIX01 is owner-accepted. MINOR-03 nucleus-fallback validation, broader seed
statistics and residual natural straits remain for WG-02-D; none is resolved here.

- [34 production outputs and hashes](headless/pangea-measurements.csv).
- [Unchanged-prefix/full-result comparison](comparison-isolated/comparisons.json).
- [Paired absolute generator time/allocation measurements](comparison-isolated/generator-performance.csv).
- [Native subset](native-evidence/visual-index.md): four problem worlds, land and coastal detail.
- [Original/new comparison data](../pangea-fix01-experiment/experiment-report.md).

The approved strategy preserved initial continental masks and passed all 34 cases;
strict one-cell channels fell from 1,439 to 25 (287 to four in the original problem
worlds). There were 34 natural contact/union operations in fourteen worlds. Some
residual straits are natural. Generation was observed to be 38-43% slower in the
original evaluation; this historical comparison is not a hardware-independent
threshold. The retained paired CSV records matching generator measurement scopes.

The native/ host still reads the four retained accepted experiment attempts.json
and original-metrics.json records. Old instrumented verification projects, repeated
regression outputs and builds are retired; use permanent checks for fresh validation:

```powershell
dotnet run --project .\tests\worldgen\landmass\Evolve.WorldGeneration.Landmass.Checks.csproj --configuration Release -- --report .\output\pangea-validation-new
dotnet run --project .\output\pangea-fix01-integration\native\NativeCapture.csproj --configuration Release -- .\output\pangea-native-new
```

Native captures are programmatic OpenGL evidence, not manual input/DPI acceptance
or proof of physical GPU memory release. Preserved records have not been recalculated.