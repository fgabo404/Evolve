# Accepted Continents: retained WG-02-D evidence

C2 v0.0.63 is owner-accepted. MINOR-04 (MinimumContinentShare configurability)
and INFO-04 (recovery cost / broader seed statistics) remain pending for WG-02-D.

- [30 accepted outputs, measured cost and full hashes](headless-verified/continents-measurements.csv)
- [Structural measurements](headless-verified/continents-components.json) and [ablations](headless-verified/continents-ablations.csv).
- [All traced attempts, including failures](matrix-initial/attempts.json) and [accepted trace hashes](matrix-initial/summary.csv).
- [Original profile](profile.json) and [measured performance summary](performance-summary.json).
- [Selected native views](native-evidence-final/visual-index.md); only twelve original views retained.
- [Rejected attempts](rejected-review/visual-index.md): twelve original images and their metrics,
  retained for recovery analysis, not presented as successful generations.

The accepted matrix includes two, three and four main continents, natural mergers,
periodic components and closed-water regions. Periodic planar-shape cut limitations
remain in the structural records; no physical-realism or independent aesthetic
claim follows from these numbers. Mean recorded generator costs were approximately
118.97/273.43/598.52 ms for Small/Medium/Large, with hardware-dependent variation.

The small diagnostic/ and native/ hosts remain reproducible; native/ reads only
the retained matrix-initial/summary.csv. Raw word dumps, duplicate runs, obsolete
review tools, generated builds and console logs have been retired. No accepted
algorithm, frozen profile or numeric reference was regenerated.

```powershell
dotnet run --project .\output\continents-c2\diagnostic\Diagnostic.csproj --configuration Release -- .\output\continents-trace-new
dotnet run --project .\output\continents-c2\native\NativeCapture.csproj --configuration Release -- .\output\continents-native-new
```