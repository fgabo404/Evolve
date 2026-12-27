# Run from the repository root. Generated projects and captures remain under ignored output/.
param([string] $Destination = ('output/elevation-f2-native-' + [Guid]::NewGuid().ToString('N')), [switch] $RetentionOnly)
$ErrorActionPreference = 'Stop'
$repositoryRoot = (Get-Location).ProviderPath
$absoluteDestination = if ([IO.Path]::IsPathRooted($Destination)) { $Destination } else { Join-Path $repositoryRoot $Destination }
$resolved = [IO.Path]::GetFullPath($absoluteDestination)
$outputRoot = [IO.Path]::GetFullPath((Join-Path $repositoryRoot 'output')) + [IO.Path]::DirectorySeparatorChar
if (!$resolved.StartsWith($outputRoot, [StringComparison]::OrdinalIgnoreCase)) { throw 'Choose a child of output/.' }
# The relative Game reference requires this depth: output/<evidence-folder>/native/.
if ((Split-Path (Split-Path $resolved -Parent) -Leaf) -ne 'output') { throw 'Choose output/<evidence-folder>.' }
$projectDirectory = Join-Path $resolved 'native'
New-Item -ItemType Directory -Force $projectDirectory | Out-Null
$source = if ($RetentionOnly) { 'tests/laboratory/performance/LaboratoryRetentionProbe.cs.txt' } else { 'tests/laboratory/performance/LaboratoryPerformanceProbe.cs.txt' }
Copy-Item $source (Join-Path $projectDirectory 'LaboratoryPerformanceProbe.cs')
Copy-Item tests/laboratory/performance/LaboratoryPerformanceProbe.csproj.txt (Join-Path $projectDirectory 'LaboratoryPerformanceProbe.csproj')
dotnet run --project (Join-Path $projectDirectory 'LaboratoryPerformanceProbe.csproj') -c Release -- (Join-Path $resolved 'native-results')
if ($LASTEXITCODE -ne 0) { throw 'Native performance probe failed; retain logs for diagnosis.' }
