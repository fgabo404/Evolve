# Replays historical Elevation and current mountain checks from a clean checkout. Writes only ignored output; never changes numerical references or source.
# Performance observations precede regression loads; conditional budget deviations are reported, not CI assertions.
param([string] $Destination = ('output/elevation-validation-' + [Guid]::NewGuid().ToString('N')), [switch] $MeasurePerformance)
$ErrorActionPreference = 'Stop'
if ((git status --porcelain)) { throw 'Use a clean checkout; do not discard existing work.' }
if ($LASTEXITCODE -ne 0) { throw 'Cannot inspect repository state.' }
$repositoryRoot = (Get-Location).ProviderPath
$absoluteDestination = if ([IO.Path]::IsPathRooted($Destination)) { $Destination } else { Join-Path $repositoryRoot $Destination }
$target = [IO.Path]::GetFullPath($absoluteDestination)
$outputRoot = [IO.Path]::GetFullPath((Join-Path $repositoryRoot 'output')) + [IO.Path]::DirectorySeparatorChar
if (!$target.StartsWith($outputRoot,[StringComparison]::OrdinalIgnoreCase) -or (Split-Path (Split-Path $target -Parent) -Leaf) -ne 'output') { throw 'Choose output/<fresh-evidence-folder>.' }
if (Test-Path -LiteralPath $target) { throw 'Use a fresh evidence destination.' }
New-Item -ItemType Directory $target | Out-Null
$head = git rev-parse HEAD
@{ base=$head; version=(Get-Content VERSION -Raw).Trim(); clean=$true; utc=[DateTime]::UtcNow.ToString('O') } | ConvertTo-Json | Set-Content -Encoding utf8 (Join-Path $target 'base.json')
$script:steps = @()
function Invoke-FinalStep([string] $Name, [string] $Command, [string[]] $CommandArguments, [hashtable] $ScriptParameters = @{}) {
    $started = [DateTime]::UtcNow
    $log = Join-Path $target ($Name + '.log')
    try {
        if ($ScriptParameters.Count) { & $Command @ScriptParameters *> $log } else { & $Command @CommandArguments *> $log }
        $result = $LASTEXITCODE
        $script:steps += @{ name=$Name; command=$Command; arguments=$CommandArguments; scriptParameters=$ScriptParameters; exitCode=$result; startedUtc=$started.ToString('O'); endedUtc=[DateTime]::UtcNow.ToString('O'); log=$Name+'.log' }
        $script:steps | ConvertTo-Json -Depth 6 | Set-Content -Encoding utf8 (Join-Path $target 'steps.json')
        if ($result -ne 0) { throw "$Name failed with exit $result. Keep the full log." }
        Write-Output "Completed $Name; full log retained."
    } catch {
        $_ | Out-String | Add-Content -Encoding utf8 (Join-Path $target 'runner-failure.log')
        throw
    }
}
$check = 'tests/worldgen/elevation/Evolve.WorldGeneration.Elevation.Checks.csproj'
Invoke-FinalStep 'node-audit' 'node' @('tests/worldgen/elevation/verify-elevation-payloads.cjs','tests/worldgen/elevation',"$target/node-audit")
Invoke-FinalStep 'debug' 'dotnet' @('build','Evolve.sln','-c','Debug')
Invoke-FinalStep 'release' 'dotnet' @('build','Evolve.sln','-c','Release')
$deviations = 'not remeasured; accepted conditional observations remain in the Elevation guide'
if ($MeasurePerformance) {
foreach ($type in @('Pangea','Continents','Archipelagos')) {
    foreach ($size in @('Small','Medium','Large')) {
        Invoke-FinalStep "engine-$type-$size" 'dotnet' @('run','--project',$check,'-c','Release','--no-build','--','--mountain-performance',$type,$size,"$target/engine")
    }
}
Invoke-FinalStep 'native' 'tests/laboratory/performance/run-performance.ps1' @() @{ Destination=$target }
Invoke-FinalStep 'budgets' 'node' @('tests/worldgen/elevation/evaluate-elevation-budgets.cjs',"$target/engine","$target/native-results","$target/budgets")
# No acceptance is inferred from budget command exit 0; read budgets.json decisions and qualification limits.
$budgetResults = Get-Content (Join-Path $target 'budgets/budgets.json') -Raw | ConvertFrom-Json
$deviations = @($budgetResults.budgets | Where-Object decision -EQ 'OBSERVED_DEVIATION').Count
Write-Output "Conditional budget deviations: $deviations; no timings are hidden or used as rigid CI assertions."
}
Invoke-FinalStep 'accepted-binary-audit' 'node' @('tests/worldgen/elevation/verify-coastal-identity.cjs','--references','tests/worldgen/elevation/references',"$target/accepted-binary-audit")
Invoke-FinalStep 'accepted-369-worlds' 'dotnet' @('run','--project',$check,'-c','Release','--no-build','--','--elevation-reference-identity',"$target/accepted-369-worlds")
foreach ($set in @('historical','new')) {
    Invoke-FinalStep "f1-$set" 'dotnet' @('run','--project',$check,'-c','Release','--no-build','--','--final-elevation',$set,"$target/f1-$set")
}
Invoke-FinalStep 'elevation-BCD' 'dotnet' @('run','--project',$check,'-c','Release','--no-build')
# The historical reserved D command requires this exact frozen registration; it is not a new calibration choice.
New-Item -ItemType Directory -Force (Join-Path $target 'history-D') | Out-Null
'gains=1,8,16; caps=8/12,7/10,5/8' | Set-Content -Encoding utf8 (Join-Path $target 'history-D/registered.txt')
foreach ($set in @('training','reserved')) {
    Invoke-FinalStep "history-D-$set" 'dotnet' @('run','--project',$check,'-c','Release','--no-build','--','--mantle-calibration',$set,"$target/history-D")
    Invoke-FinalStep "history-E-$set" 'dotnet' @('run','--project',$check,'-c','Release','--no-build','--','--terrain-calibration',$set,"$target/history-E")
}
Invoke-FinalStep 'history-E3' 'dotnet' @('run','--project',$check,'-c','Release','--no-build','--','--elevation-integration',"$target/history-E3")
Invoke-FinalStep 'exceptional-mountains' 'dotnet' @('run','--project',$check,'-c','Release','--no-build','--','--exceptional-mountains',"$target/exceptional-mountains")
foreach ($name in @('Laboratory','Tectonics','Grid','Menu')) {
    $project = switch ($name) {
        'Laboratory' { 'tests/laboratory/Evolve.Laboratory.Checks.csproj' }
        'Tectonics' { 'tests/worldgen/tectonics/Evolve.WorldGeneration.Tectonics.Checks.csproj' }
        'Grid' { 'tests/worldgen/grid/Evolve.WorldGeneration.Grid.Checks.csproj' }
        'Menu' { 'tests/menu/Evolve.Menu.Checks.csproj' }
    }
    Invoke-FinalStep $name 'dotnet' @('run','--project',$project,'-c','Release','--no-build')
}
Invoke-FinalStep 'grid-performance' 'dotnet' @('run','--project','tests/worldgen/grid/Evolve.WorldGeneration.Grid.Checks.csproj','-c','Release','--no-build','--','--performance')
foreach ($configuration in @('Debug','Release')) {
    Invoke-FinalStep "camera-$configuration" 'dotnet' @('run','--project','tests/laboratory/Evolve.Laboratory.Checks.csproj','-c',$configuration,'--no-build','--','--camera-diagnostics')
}
Invoke-FinalStep 'mantle-audit' 'dotnet' @('run','--project','tests/worldgen/tectonics/audit/Evolve.Mantle.BinaryAudit.csproj','-c','Release','--no-build','--','tests/worldgen/tectonics',"$target/mantle-audit")
if ($MeasurePerformance) {
Invoke-FinalStep 'native-ownership' 'tests/laboratory/performance/run-performance.ps1' @() @{ Destination=($target+'-ownership'); RetentionOnly=$true }
New-Item -ItemType Directory -Force (Join-Path $target 'native-ownership-results') | Out-Null
Copy-Item -LiteralPath (Join-Path ($target+'-ownership') 'native-results/retention.json') -Destination (Join-Path $target 'native-ownership-results/retention.json')
}
Invoke-FinalStep 'whitespace' 'git' @('diff','--check')
Write-Output "Functional commands completed. Conditional deviations: $deviations. Review raw evidence, limitations and independent audit status: $target"
