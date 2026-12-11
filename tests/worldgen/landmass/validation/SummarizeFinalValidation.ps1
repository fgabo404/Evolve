param([string]$Evidence = 'tests/worldgen/landmass/validation')
$ErrorActionPreference = 'Stop'
[Threading.Thread]::CurrentThread.CurrentCulture = [Globalization.CultureInfo]::InvariantCulture
$utf8 = [Text.UTF8Encoding]::new($false)
$entries = @(Get-Content -LiteralPath "$Evidence/final/details.jsonl" | ForEach-Object { $_ | ConvertFrom-Json })
$cases = @($entries | ForEach-Object { $_.Case })
$new = @($cases | Where-Object { !$_.Reference })
$reference = @($cases | Where-Object Reference)
if ($cases.Count -ne 994 -or $new.Count -ne 900 -or $reference.Count -ne 94) { throw 'Final matrix is incomplete; do not summarize a partial run.' }
foreach ($group in ($new | Group-Object Type,Size)) { if ($group.Count -ne 100) { throw 'Missing predetermined type/size cases.' } }
function Get-Statistics($Values) {
    if ($null -eq $Values) { return [pscustomobject]@{Count=0;Mean=$null;Median=$null;P95=$null;Maximum=$null} }
    $sorted = @($Values | ForEach-Object { [double]$_ } | Sort-Object)
    if (!$sorted.Count) { return [pscustomobject]@{Count=0;Mean=$null;Median=$null;P95=$null;Maximum=$null} }
    function Get-Quantile([double]$q) { $p=($sorted.Count-1)*$q; $lower=[int][Math]::Floor($p); $upper=[int][Math]::Ceiling($p); $sorted[$lower]+($p-$lower)*($sorted[$upper]-$sorted[$lower]) }
    [pscustomobject]@{Count=$sorted.Count;Mean=($sorted|Measure-Object -Average).Average;Median=Get-Quantile .5;P95=Get-Quantile .95;Maximum=$sorted[-1]}
}
$pangea = @($entries | Where-Object { $_.Case.Type -eq 'Pangea' })
$nuclei = @($pangea | ForEach-Object { $_.Probe.Nuclei })
$archipelagos = @($entries | Where-Object { $_.Case.Type -eq 'Archipelagos' -and $_.Case.Status -eq 'Completed' })
$fixtures = Get-Content -LiteralPath "$Evidence/final/topology-fixtures.json" -Raw | ConvertFrom-Json
$supplement = Get-Content -LiteralPath "$Evidence/observations/topology-supplement.json" -Raw | ConvertFrom-Json
if ($fixtures.Count -ne 11 -or $supplement.Count -ne 128) { throw 'Unexpected topology fixture count; check JSON array enumeration.' }
$comparable = @($supplement | Where-Object ComparableFromValidBase)
$constructorInput = Get-Content "$Evidence/observations/continents-profile.json" -Raw | ConvertFrom-Json
$constructors = @(foreach ($item in $constructorInput) {
    [pscustomobject]@{MinimumContinentShare=[double]$item.MinimumContinentShare;AcceptedByExistingConstructor=[bool]$item.AcceptedByExistingConstructor;ProductionDefault=[bool]$item.ProductionDefault}
})
if ($constructors.Count -ne 3) { throw 'Unexpected constructor observation count.' }
$continents = foreach ($group in ($new | Where-Object Type -eq 'Continents' | Group-Object Size)) {
    $first = @($group.Group | Where-Object Attempts -eq 1)
    $retried = @($group.Group | Where-Object Attempts -gt 1)
    [pscustomobject]@{Size=$group.Name;Cases=$group.Count;RetryWorlds=$retried.Count;FirstAttemptMs=Get-Statistics $first.Ms;RetriedMs=Get-Statistics $retried.Ms;RetriedMeanAllocatedBytes=($retried|Measure-Object AllocatedBytes -Average).Average}
}
$rejections = @(Get-Content -LiteralPath "$Evidence/rejections/continents-rejections.jsonl" | ForEach-Object { $_ | ConvertFrom-Json })
$rejectionReasons = @{}
$joined = [Collections.Generic.List[object]]::new()
foreach ($record in $rejections) {
    $attempts = @($record.Probe.Candidates)
    for ($index=0; $index -lt $attempts.Count; $index++) {
        $attempt=$attempts[$index]
        if ($index -lt $attempts.Count-1 -or $record.Case.Status -eq 'Failed') {
            $reasons = if ($attempt.Reason) { @($attempt.Reason) } else { @($attempt.Reasons) }
            foreach($reason in $reasons) { if($reason){if(!$rejectionReasons.ContainsKey($reason)){$rejectionReasons[$reason]=0};$rejectionReasons[$reason]++} }
        }
    }
    if ($record.Case.Status -ne 'Completed') { continue }
    $last=$attempts[-1]; $components=@{}
    for($index=0;$index -lt @($last.FinalNucleusComponents).Count;$index++) {
        foreach($component in @($last.FinalNucleusComponents[$index]|Sort-Object -Unique)) {
            if($component -le 0){continue};$key=[string]$component
            if(!$components.ContainsKey($key)){$components[$key]=0};$components[$key]++
        }
    }
    $shared=@($components.GetEnumerator()|Where-Object Value -gt 1)
    if($shared.Count){$joined.Add([pscustomobject]@{Size=$record.Case.Size;Seed=$record.Case.Seed;Reference=$record.Case.Reference;SharedFinalComponents=$shared.Count;MaximumInitialGroupsInOneComponent=($shared|Measure-Object Value -Maximum).Maximum})}
}
$residual = foreach ($group in ($entries | Where-Object { !$_.Case.Reference -and $_.Case.Type -eq 'Archipelagos' } | Group-Object { $_.Case.Size })) {
    [pscustomobject]@{Size=$group.Name;Cases=$group.Count;BudgetRetryWorlds=@($group.Group|Where-Object {$_.Case.Attempts -gt 1}).Count;ResidualAttemptWorlds=@($group.Group|Where-Object {$_.Probe.Residual}).Count;ResidualSuccessfulWorlds=@($group.Group|Where-Object {$_.Probe.Residual -and $_.Case.Status -eq 'Completed'}).Count;AddedCells=($group.Group.Case|Measure-Object ResidualCells -Sum).Sum}
}
$result = [ordered]@{
    MatrixCases=$cases.Count;NewCases=$new.Count;ReferenceCases=$reference.Count
    ApprovedReferencesValid=@($reference|Where-Object Valid).Count
    AdditionalValid=@($new|Where-Object Valid).Count
    GenerationFailures=@($new|Where-Object Status -eq 'Failed')
    InvalidPublished=@($new|Where-Object {$_.Status -eq 'Completed' -and !$_.Valid})
    Minor03=[ordered]@{PangeaWorlds=$pangea.Count;SelectionCalls=$nuclei.Count;NucleusPositions=($nuclei|ForEach-Object {$_.CellIds.Count}|Measure-Object -Sum).Sum;FallbackSelections=($nuclei|Measure-Object Fallbacks -Sum).Sum;ConstraintViolationCalls=@($nuclei|Where-Object Violates).Count;ForcedFixture=(Get-Content "$Evidence/final/instrumentation-selftest.json" -Raw|ConvertFrom-Json)}
    Minor04=[ordered]@{ObservedConstructors=$constructors;NormalGameUsesDefaultOnly=$true;Source='Unchanged LandmassLayer constructs new ContinentsGenerator() with default .10; custom constructors are diagnostic fixtures, not production worlds'}
    Minor05=[ordered]@{PublishedArchi=$archipelagos.Count;GlobalInvalid=@($archipelagos|Where-Object {$_.Metrics.EnclosedOceans -gt 0}).Count;CompleteSetDisagreements=@($archipelagos|Where-Object {$_.Metrics.IncrementalFullRejects -ne ($_.Metrics.EnclosedOceans -gt 0)}).Count;GlobalOracleMs=Get-Statistics $archipelagos.Case.GlobalOceanMs;GlobalOracleBytes=Get-Statistics $archipelagos.Case.GlobalOceanBytes;StructuredFixtures=$fixtures.Count;StructuredDisagreements=@($fixtures|Where-Object {$_.IncrementalRejects -ne $_.GlobalRejects}).Count;SupplementFixtures=$supplement.Count;ValidBaseFixtures=$comparable.Count;SupplementFalseAccepts=@($comparable|Where-Object {!$_.IncrementalRejects -and $_.GlobalRejects}).Count;SupplementFalseRejects=@($comparable|Where-Object {$_.IncrementalRejects -and !$_.GlobalRejects}).Count;Limitation='Complete-set tests and bounded synthetic proposals do not intercept every actual production growth proposal or prove universal equivalence'}
    ContinentsConditionalCosts=@($continents)
    ContinentsRejectionTraceWorlds=$rejections.Count
    RejectionReasonCounts=$rejectionReasons
    JoinedComponentsInRetriedWorlds=@($joined)
    UnionScope='Final components containing nuclei from different original groups in the selected retry subpopulation, not a complete-population merger rate or chronological count of union operations'
    ArchipelagosRecovery=@($residual)
    PangeaIslandRecovery=@($entries|Where-Object {!$_.Case.Reference -and $_.Case.Type -eq 'Pangea'}|Group-Object {$_.Case.Size}|ForEach-Object{[pscustomobject]@{Size=$_.Name;Worlds=$_.Count;OuterRetryWorlds=@($_.Group|Where-Object {$_.Case.Attempts -gt 1}).Count;IslandRecoveryWorlds=@($_.Group|Where-Object {$_.Probe.IslandRecoveries -gt 0}).Count;IslandRecoveryCalls=($_.Group.Probe|Measure-Object IslandRecoveries -Sum).Sum}})
    WorstNewCases=@($new|Sort-Object Ms -Descending|Select-Object -First 9)
    StatisticalLimit='One fixed list of 100 new seeds shared across nine combinations, not 900 independent random draws or proof over all Int64 seeds'
}
[IO.File]::WriteAllText((Join-Path (Get-Location) "$Evidence/assessment.json"), ($result|ConvertTo-Json -Depth 16)+"`n", $utf8)
Write-Output "Assessment: $($result.AdditionalValid)/900 valid; $($result.ApprovedReferencesValid)/94 references; fallback calls $($result.Minor03.FallbackSelections); global-invalid Archipelagos $($result.Minor05.GlobalInvalid)."
Write-Output "Detailed Continents retries: $($rejections.Count) worlds; shared-component examples $($joined.Count)."
