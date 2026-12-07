# Reconstructs base source from Git for a serial optimization/calibration performance check.
# Temporary source/build files stay ignored; accepted production is never modified.
param([Parameter(Mandatory=$true)][string]$Destination)
$ErrorActionPreference='Stop'
$repo=(Resolve-Path -LiteralPath (Join-Path $PSScriptRoot '../..')).Path
$destinationPath=[IO.Path]::GetFullPath((Join-Path $repo $Destination))
if(Test-Path -LiteralPath $destinationPath){throw 'Choose a new destination.'}
$temporary=Join-Path $PSScriptRoot ('optimization-workspace-check-'+[guid]::NewGuid().ToString('N'))
New-Item -ItemType Directory -Path $temporary | Out-Null
Push-Location $repo
try {
    $source=& git show '6c492b70354d623f86d0bfdb5be0007ec48c616a:output/archipelagos-compression-c3/archipelagos/ArchipelagosGenerator.cs'
    if($LASTEXITCODE){throw 'Base commit must be available in Git history.'}
    [IO.File]::WriteAllText((Join-Path $temporary 'ReferenceHierarchyGrowth.cs'),(($source -join [Environment]::NewLine).Replace('ArchipelagosGenerator','ReferenceHierarchyGrowth')),[Text.UTF8Encoding]::new($false))
    $project=@'
<Project Sdk="Microsoft.NET.Sdk">
<PropertyGroup><OutputType>Exe</OutputType><TargetFramework>net10.0</TargetFramework><ImplicitUsings>enable</ImplicitUsings><Nullable>enable</Nullable></PropertyGroup>
<ItemGroup>
<ProjectReference Include="../../../engine/worldgen/Evolve.Engine.WorldGeneration.csproj" />
<Compile Include="../archipelagos/ArchipelagosGenerator.cs" Link="ArchipelagosGenerator.cs" />
<Compile Include="../archipelagos/ArchipelagosProfile.cs" Link="ArchipelagosProfile.cs" />
<Compile Include="../archipelagos/CalibrationProfiles.cs" Link="CalibrationProfiles.cs" />
<Compile Include="../archipelagos/GrowthDeformation.cs" Link="GrowthDeformation.cs" />
<Compile Include="../archipelagos/ProspectiveOceanTopology.cs" Link="ProspectiveOceanTopology.cs" />
<Compile Include="../../../engine/worldgen/layers/landmass/shared/LandmassConnectivity.cs" Link="LandmassConnectivity.cs" />
<Compile Include="../../../engine/worldgen/layers/tectonics/generation/PeriodicTectonicNoise.cs" Link="PeriodicTectonicNoise.cs" />
</ItemGroup></Project>
'@
    [IO.File]::WriteAllText((Join-Path $temporary 'Optimization.csproj'),$project)
    $runner=@'
// Measures original, equivalent optimization and selected calibration after serial warm-up.
// Reports current-thread allocations, not retained memory, using actual Grid/Tectonics.
using System.Diagnostics;
using System.Runtime.InteropServices;
using System.Security.Cryptography;
using System.Text.Json;
using Evolve.Engine.WorldGeneration;
using Evolve.Engine.WorldGeneration.Layers.Grid;
using Evolve.Engine.WorldGeneration.Layers.Tectonics;
using Evolve.Definitions.WorldGeneration;
using Evolve.Experimental.Archipelagos;
internal static class OptimizationEntryPoint
{
    private sealed class Unavailable(GenerationStage stage):IWorldGenerationLayer {public GenerationStage Stage=>stage;public LayerExecutionResult Execute(GenerationLayerInputs inputs)=>LayerExecutionResult.Failed("Unavailable");}
    private static void Main(string[] args)
    {
        System.Globalization.CultureInfo.CurrentCulture=System.Globalization.CultureInfo.InvariantCulture;
        Directory.CreateDirectory(args[0]);var neutral=new ArchipelagosProfile();var selected=CalibrationProfiles.All[CalibrationProfiles.Selected];
        var rows=new List<string>{"Size,Seed,Implementation,Batch,LandPct,ElapsedMs,AllocatedBytes,SHA256"};
        foreach(var(size,seed)in new[]{(MapSize.Small,-1560842622393740912L),(MapSize.Medium,0L),(MapSize.Large,0L),(MapSize.Large,17L)})
        {
            var runner=new WorldGenerationOrchestrator(new WorldGenerationLayerRegistry(Enum.GetValues<GenerationStage>().Select(stage=>stage switch{GenerationStage.Grid=>(IWorldGenerationLayer)new HexGridLayer(),GenerationStage.Tectonics=>new TectonicPlatesLayer(),_=>new Unavailable(stage)})));
            var context=runner.CreateGeneration(new(seed,new(WorldType.Archipelagos,size)));runner.RunUntil(context,GenerationStage.Tectonics);
            var grid=new HexGridData(size);var tectonics=TectonicData.FromLayerData(context.GetLayerData(GenerationStage.Tectonics)!,grid);ulong stream=DeterministicStageRandom.DeriveSeed(seed,GenerationStage.Landmasses);
            LayerData<int> Generate(string implementation)=>implementation=="original"?new ReferenceHierarchyGrowth(neutral).Generate(grid,tectonics,new(stream)).Data:new ArchipelagosGenerator(implementation=="optimized"?neutral:selected).Generate(grid,tectonics,new(stream)).Data;
            foreach(string name in new[]{"original","optimized","selected"})_ = Generate(name);
            for(int batch=0;batch<2;batch++)
            {
                LayerData<int>? baseline=null;
                foreach(string name in new[]{"original","optimized","selected"})
                {
                    long start=GC.GetAllocatedBytesForCurrentThread();var watch=Stopwatch.StartNew();var data=Generate(name);watch.Stop();long bytes=GC.GetAllocatedBytesForCurrentThread()-start;
                    if(name=="original")baseline=data;if(name=="optimized"&&!baseline!.SequenceEqual(data))throw new Exception("Optimization changed complete result");
                    string hash=Convert.ToHexString(SHA256.HashData(MemoryMarshal.AsBytes(data.ToArray().AsSpan())));
                    double coverage=100d*Enumerable.Range(4,grid.CellCount).Count(i=>data[i]>0)/grid.CellCount;
                    string row=FormattableString.Invariant($"{size},{seed},{name},{batch},{coverage:F6},{watch.Elapsed.TotalMilliseconds:F3},{bytes},{hash}");rows.Add(row);Console.WriteLine(row);File.WriteAllLines(Path.Combine(args[0],"performance.csv"),rows);
                }
            }
        }
        File.WriteAllText(Path.Combine(args[0],"environment.json"),JsonSerializer.Serialize(new{Runtime=RuntimeInformation.FrameworkDescription,OS=RuntimeInformation.OSDescription,Architecture=RuntimeInformation.ProcessArchitecture.ToString(),LogicalProcessors=Environment.ProcessorCount,Processor=Environment.GetEnvironmentVariable("PROCESSOR_IDENTIFIER"),Warmup="One full call per implementation/case",Batches=2,Method="Serial generator-only scopes; allocations include Stopwatch and bookkeeping; no GPU/peak memory claim"},new JsonSerializerOptions{WriteIndented=true}));
    }
}
'@
    [IO.File]::WriteAllText((Join-Path $temporary 'OptimizationEntryPoint.cs'),$runner)
    & dotnet run --project (Join-Path $temporary 'Optimization.csproj') --configuration Release -- $destinationPath
    if($LASTEXITCODE){throw 'Optimization verification failed.'}
} finally {
    Pop-Location
    $resolved=[IO.Path]::GetFullPath($temporary)
    if(-not $resolved.StartsWith($PSScriptRoot+[IO.Path]::DirectorySeparatorChar,[StringComparison]::OrdinalIgnoreCase)){throw 'Unexpected temporary path'}
    if((Get-Item -LiteralPath $resolved).Attributes -band [IO.FileAttributes]::ReparsePoint){throw 'Reparse root'}
    if(Get-ChildItem -LiteralPath $resolved -Recurse -Force | Where-Object { $_.Attributes -band [IO.FileAttributes]::ReparsePoint }){throw 'Reparse child'}
    Remove-Item -LiteralPath $resolved -Recurse -Force
}
