param([string]$Destination = 'tests/worldgen/landmass/validation')
$ErrorActionPreference = 'Stop'
$root = (Get-Location).Path.TrimEnd('\')
$baseline = 'cb0584f7d6624f629dc08cf0dd23dfa581a421ad'
$utf8 = [Text.UTF8Encoding]::new($false)
$tracked = [Collections.Generic.HashSet[string]]::new([StringComparer]::OrdinalIgnoreCase)
git ls-tree -r --name-only $baseline | ForEach-Object { [void]$tracked.Add($_) }
if ($LASTEXITCODE -ne 0) { throw 'Cannot read baseline Git inventory.' }
$outputPath = [IO.Path]::GetFullPath((Join-Path $root $Destination))
if (!$outputPath.StartsWith($root + '\', [StringComparison]::OrdinalIgnoreCase)) { throw 'Inventory destination must remain in the repository.' }
New-Item -ItemType Directory -Force -Path $outputPath | Out-Null
$generated = @('cleanup-files.csv', 'cleanup-folders.csv', 'cleanup-dependencies.csv', 'cleanup-scope.json')
$allFiles = [Collections.Generic.List[object]]::new()
$pending = [Collections.Generic.Stack[string]]::new()
foreach ($name in 'output','tests','definitions','engine','game','state','saves') {
    $path = Join-Path $root $name
    if (Test-Path -LiteralPath $path -PathType Container) { $pending.Push($path) }
}
while ($pending.Count) {
    $directory = $pending.Pop()
    foreach ($item in Get-ChildItem -LiteralPath $directory -Force) {
        if ($item.Attributes -band [IO.FileAttributes]::ReparsePoint) { throw "Inventory requires manual review of reparse point: $($item.FullName.Substring($root.Length + 1))" }
        if ($item.PSIsContainer) { $pending.Push($item.FullName); continue }
        $relative = $item.FullName.Substring($root.Length + 1).Replace('\','/')
        if ($item.DirectoryName -eq $outputPath -and $item.Name -in $generated) { continue }
        $category = if ($relative -match '(^|/)(bin|obj|cache|\.cache)/') { 'RegenerableBuildOrCache' }
            elseif ($relative.StartsWith('output/')) { 'OutputEvidenceOrExperiment' }
            elseif ($relative.StartsWith('tests/worldgen/landmass/')) { 'WG02PhaseChecksOrEvidence' }
            else { 'RetainProductionOrOtherPhase' }
        $allFiles.Add([pscustomobject]@{Path=$relative;Category=$category;Bytes=$item.Length;InBaselineGit=$tracked.Contains($relative)})
    }
}
$candidates = @($allFiles | Where-Object Category -ne 'RetainProductionOrOtherPhase' | Sort-Object Path)
function SaveCsv($Name, $Rows) { [IO.File]::WriteAllText((Join-Path $outputPath $Name), (($Rows | ConvertTo-Csv -NoTypeInformation) -join "`n") + "`n", $utf8) }
SaveCsv 'cleanup-files.csv' $candidates
$folders = $candidates | Group-Object { if ($_.Path.StartsWith('output/')) { if ($_.Path.Split('/').Length -gt 2) { ($_.Path.Split('/')[0..1] -join '/') } else { 'output' } }
    elseif ($_.Path.StartsWith('tests/worldgen/landmass/')) { 'tests/worldgen/landmass' }
    else { $_.Path -replace '/(bin|obj|cache|\.cache)/.*$', '/$1' } } | ForEach-Object {
    [pscustomobject]@{Directory=$_.Name;Files=$_.Count;Bytes=($_.Group|Measure-Object Bytes -Sum).Sum;Action='Remove only after favorable audit and formal WG-02-D owner acceptance; recheck dependencies and paths first'}
} | Sort-Object Directory
SaveCsv 'cleanup-folders.csv' $folders
$dependencyFiles = @($allFiles | Where-Object { $_.Category -eq 'RetainProductionOrOtherPhase' -and $_.Path -match '\.(md|csproj|cs)$' } | Select-Object -ExpandProperty Path)
$dependencyFiles += @('README.md','Evolve.sln','.gitignore','.gitattributes')
$solutionText = [IO.File]::ReadAllText((Join-Path $root 'Evolve.sln'))
$phaseGuid = [regex]::Match($solutionText, '"Evolve\.WorldGeneration\.Landmass\.Checks"[^\r\n]+"(\{[0-9A-Fa-f-]+\})"').Groups[1].Value
if (!$phaseGuid) { throw 'Cannot identify the existing Landmass check-project GUID.' }
$referencePattern = 'output[/\\]|worldgen[/\\]landmass|Evolve\.WorldGeneration\.Landmass\.Checks|' + [regex]::Escape($phaseGuid)
$dependencies = foreach ($path in ($dependencyFiles | Sort-Object -Unique)) {
    foreach ($match in Select-String -LiteralPath (Join-Path $root $path) -Pattern $referencePattern) {
        [pscustomobject]@{Path=$path;Line=$match.LineNumber;Reference=$match.Line.Trim();Action='Review/update affected reference after approved cleanup; retain production and unrelated tests'}
    }
}
SaveCsv 'cleanup-dependencies.csv' $dependencies
$scope = [ordered]@{
    BaselineCommit=$baseline
    SnapshotUtc=[DateTime]::UtcNow.ToString('o')
    Mode='Inventory only: no deletion, moving, solution/project editing or ignore-rule changes'
    CandidateFiles=$candidates.Count
    CandidateBytes=($candidates|Measure-Object Bytes -Sum).Sum
    GeneratedInventoryFilesExcluded=$generated
    RemoveAfterApproval=@('output/ complete','WG-02-only tests/worldgen/landmass project, fixtures, final diagnostics and evidence','Regenerable bin/obj/cache directories listed in the file inventory')
    Retain=@('All production source including LandmassData, LandmassLayer, all three generators and shared mechanics','WG-CORE/Grid/Tectonics production and frozen profiles','All 75 permanent tectonic buffers and manifests under tests/worldgen/tectonics','Grid, Tectonics, Mantle auditor, Laboratory and menu regression projects','LaboratoryLandmassChecks: active shared presentation/lifecycle regressions required by the surviving Laboratory suite')
    RequiredReferenceReview=@('Remove only the Landmass check-project entry/configuration GUID from Evolve.sln after approval','Update active test/output links and commands identified in cleanup-dependencies.csv; preserve historical provenance','Review the curated /output allow rules in .gitignore and scoped /output text/PNG rules in .gitattributes','Re-run surviving regressions and Debug/Release builds after separately authorized cleanup')
    CoverageLimit='Exact existing files at this snapshot; re-run before deletion. New files/directories or dependencies added later require a new review. This inventory is not approval to remove retained contracts or other phases.'
}
[IO.File]::WriteAllText((Join-Path $outputPath 'cleanup-scope.json'), ($scope | ConvertTo-Json -Depth 5) + "`n", $utf8)
Write-Output "Inventory only: $($candidates.Count) candidate files, $($scope.CandidateBytes) bytes; no files deleted."
