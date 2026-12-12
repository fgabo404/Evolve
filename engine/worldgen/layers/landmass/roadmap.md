# WG-02: Landmass generation roadmap

**Repository:** `fgabo404/Evolve`
**Working branch:** `world-landmass`
**Registration:** `world-tectonics`, v0.0.56, `abfdf62a83d613e099046812c05c1f0df2135889`
**Current delivery:** v0.0.68, definitive owner-authorized cleanup.

**Status:** all generators, WG-02-D and WG-02's technical closure are formally
owner-accepted following favorable independent audits without technical blockers.
The owner approves all observation dispositions below. The single roadmap stays
until cleanup verification and explicit administrative-closure authorization.
No WG-03 work or branch merge is authorized.

[General roadmap](../../roadmap.md) | [Current contracts and maintenance](readme.md)

## Authority and accepted increments

WG-01/E5/GATE-01 were formally closed before Landmass began at
`f6d5168db0a2179adb2c82d484cef3d1b1b80cba`,
`docs(worldgen): close tectonics roadmap`. world-landmass was created directly
from that closure without merging branches. Implementation, independent audit
and owner acceptance are separate events; the current cleanup authorization
formally accepts D, the favorable audit and technical WG-02 closure.

| Increment | Version / historical commit | Accepted result |
| --- | --- | --- |
| WG-02-A | v0.0.57 / `3a2ee5be5ad9d4adf6e74c3022fe53360be5ffdc` | Common immutable schema, prerequisites, selector, existing CORE integration. |
| WG-02-B | v0.0.58 / `10b43fe519007045acd88e8e2362cab056cb4084` | Three Laboratory views, statistics and cell inspection. |
| Prerequisite/diagnostic fixes | v0.0.59 / `723c6aeef35c7386447bd6bfd94b1e2b70bb4b21` | MINOR-01: require all tectonic channels; MINOR-02: preserve checked-view diagnostic and CORE authority. |
| WG-02-C1 | v0.0.60 / `8afdbdd3fbea86749f3e962bb22ca5750ff3608a` | Tectonic multi-nucleus Pangea. |
| Pangea FIX01 | v0.0.62 / `607dd9917b4cbf68664c4c86d88d240bd5dadbca` | Natural island growth, unchanged initial continent, 34/34 worlds. |
| WG-02-C2 | v0.0.63 / `8e3836c46bcf9868bf85e1170e74e8ae34952ee4` | Two-to-four-main-component Continents; 30 references. |
| WG-02-C3 | v0.0.64 / `0abf9f4a5584c36eb50338ffe09444e0636111d5` | Approved hierarchical compression-guided Archipelagos, deformation 1.80. |
| Archipelagos residual FIX01 | v0.0.65 / `191b834a188d4f4be62e02ecb13a283c8c278307` | Thirty valid references, preserve 28 earlier hashes; bounded recovery of four/nineteen cells after twelve failed alternatives. |
| WG-02-C4 | v0.0.66 / `cb0584f7d6624f629dc08cf0dd23dfa581a421ad` | Independent-generator extension boundary; unchanged production. |
| WG-02-D | v0.0.67 / `7a7d8d3fabab56a6ffd86896646eb3d30e3fbf42` | Definitive verification, favorable independent audit and formal owner acceptance. |

All A/B/C1/C2/C3/C4/D increments are accepted. Earlier visually rejected C3
implementations and experiments were reverted/discarded; they are historical,
not alternative production profiles. In particular structural alternatives A/B/C
at `c54188ee50a9a71dea34c512351485a954817f6c` are not the approved original
variant C/1.80. Geographic design approval did not alone imply implementation
acceptance; C3/FIX01 were formally accepted in the C4 authorization.

## LAB-WRAP-01 technical interlude

The owner accepted this authorized interlude in the C2 authorization:
v0.0.61 / `eeac9026939c9ba37a60ece11febc98431e27e22`. Laboratory repeats the same
GPU meshes using Grid's exact horizontal period, normalizes camera X and returns
canonical CellIds in every image. No topology, generation, buffers or geographic
results are duplicated. Zoom, selection and all twelve views remain supported.
See [Laboratory](../../../../game/laboratory/readme.md#continuous-horizontal-navigation-lab-wrap-01)
for implementation, historical graphics evidence and native/performance limits.

## Final validation record and provenance

WG-02-D verified **900/900 new valid worlds**, **94/94 preserved geographic
reference hashes**, **994 total cases**. Reference sets comprise 34 Pangea FIX01,
30 Continents and 30 Archipelagos worlds. Historical D evidence includes the
phase runner's 25/25 groups, surviving regression suites, Debug/Release builds,
determinism, atomicity, immutable histories, real cylindrical connectivity and
expanded statistical/recovery characterization. These historical results are not
new executions after deleting that runner. They do not prove all-seed success
or physical geological realism.

The favorable independent audit had no technical blockers. The owner formally
accepted its verdict, D, technical closure and all dispositions. Historical
metrics, hashes, methodology, capture scope and the audited cleanup inventory
remain available in [the validation commit](https://github.com/fgabo404/Evolve/tree/7a7d8d3fabab56a6ffd86896646eb3d30e3fbf42/tests/worldgen/landmass/validation)
and [historical experiments](https://github.com/fgabo404/Evolve/tree/7a7d8d3fabab56a6ffd86896646eb3d30e3fbf42/output).
Owner-declared visual/manual PASS results are distinct from developer execution
and independent reproduction. Native/DPI/GPU evidence retains its measured scope.

## Accepted observation dispositions

| Observation | Final owner disposition / future boundary |
| --- | --- |
| MINOR-03 | Deferred, nonblocking: Pangea alternate SelectNuclei path does not revalidate minimum separation/maximum extent. Revisit before widening experimental profiles. |
| MINOR-04 | Accept experimental ContinentsProfile.MinimumContinentShare flexibility; production remains exactly 10%. No production change. |
| MINOR-05 | Accept empirical Archipelagos results; defer additional global ocean defense. Incremental validation is not claimed universally equivalent to a global check. |
| INFO-01 | Defer native GPU profiling of extreme zoom-out costs; remains future work, not a WG-02 blocker. |
| INFO-02 | Closed: satisfactory expanded statistical seed coverage in D. |
| INFO-03 | Closed: owner accepts natural island growth unions compatible with the approved profile. |
| INFO-04 (Continents) | Closed documentarily: recovery cost characterized in D; distinct from historical Tectonics INFO-04. |
| INFO-05 | Accepted nonblocking limitation: synchronous Archipelagos latency; future optimization requires separate authorization. |

Deferred observations remain visible for future versions. No frozen profile,
recovery mechanism, shared binary contract or accepted geography is changed.

## Definitive cleanup and administrative boundary

The owner explicitly authorizes removing the complete local output directory,
phase-specific Landmass checks/project, experiments, diagnostic instrumentation,
captures, galleries, metrics and temporary inventory/build products. Git history
preserves evidence instead of relocating experiments or duplicating reports.
The solution retains eight projects. The 75 frozen tectonic buffers/manifests,
Mantle auditor, LaboratoryLandmassChecks and other surviving regressions remain.

The refreshed main inventory contained 1,084 files / 128,379,379 bytes, 32 folder
groups, 226 dependency references and 271 tracked target files. The audited
128,379,475-byte baseline differs by 96 bytes: 24 regenerable PDB copies each
four bytes smaller. Including the four expressly excluded inventory products,
initial physical removal covered 1,088 files / 128,560,811 bytes. Build products
created by cleanup verification are removed again before delivery.

Post-cleanup restore/build/regression results are recorded separately below;
the historical 994-world validation is not rerun or regenerated. Administrative
closure requires the owner's separate authorization after this cleanup review.
The roadmap is deliberately retained. No next layer or merge begins.
### Executed post-cleanup verification

With .NET SDK 10.0.402, clean `dotnet restore Evolve.sln --force` and
`dotnet build Evolve.sln --configuration Debug --no-restore` / Release succeeded:
eight projects, zero warnings/errors; both Game assemblies reported v0.0.68.
The initial sandbox denied access to user NuGet.Config; authorized elevated
restore succeeded without package/project changes.

Release commands used `dotnet run --project <project> --configuration Release
--no-build --no-restore` for the surviving Tectonics, Laboratory, menu and Grid
projects. Results: 38/38, 35/35, 16/16 and all Grid checks PASS, including
1,160,000 geometry plus 1,160,000 Grid API BFS comparisons. The independent
Mantle auditor received the retained Tectonics directory and a new report
subdirectory inside its own build directory: 15/15 buffers, 60/60 bindings,
2,900,000 complete float words and 29 source fingerprints PASS.

All 355 tracked non-Markdown tectonic files matched their pre-cleanup SHA-256,
including 75 buffers and five manifests. Production and surviving test source/
projects are unchanged against the v0.0.67 base. All 57 surviving Markdown files
passed relative-link/anchor checks. No current build depends on removed tools;
older retained capture templates create fresh scratch tools when requested.
`git diff --check` passed. No new GUI/native/DPI/physical GPU test is claimed.

The second cleanup removed 613 regenerated build/audit-report files totaling
82,824,006 bytes. These bytes were created and removed during verification;
they are not additional net savings over the initial 128,560,811-byte removal.
The complete output and Landmass phase-test directories remain absent, as do
build/cache products. Frozen references were never regenerated. Review and
administrative closure remain owner-controlled; no next stage begins.
