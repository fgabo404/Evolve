// Exercises E2 through the production Laboratory session, dropdown and viewport controllers used by EvolveWindow.
// Verifies fixed transfer functions, selective invalidation and immutable real publications without requiring OpenGL.
using System.Diagnostics;
using Evolve.Definitions.WorldGeneration;
using Evolve.Engine.WorldGeneration;
using Evolve.Engine.WorldGeneration.Layers.Elevation;
using Evolve.Game;

internal static class LaboratoryTerrainChecks
{
    private static void Require(bool value,string text){if(!value)throw new InvalidOperationException(text);}
    internal static void Lifecycle()
    {
        foreach(var type in new[]{WorldType.Pangea,WorldType.Continents,WorldType.Archipelagos})foreach(var size in Enum.GetValues<MapSize>())
        {
            var s=new LaboratorySession();s.SetWorldType(type);s.SetSize(size);s.SetSeedText("0");s.Open();
            Require(s.TerrainVariant==TerrainDetailVariant.Baseline&&s.CreateSession()&&s.RunNextStage()&&s.RunNextStage()&&s.RunNextStage(),"Real E2 world failed.");
            var viewport=new LaboratoryViewport();var layout=viewport.Synchronize(s,1280,720,0,1);
            long first=Stopwatch.GetTimestamp();Require(s.SelectViewOption(15),"Provisional unavailable.");double firstMs=Stopwatch.GetElapsedTime(first).TotalMilliseconds;
            int cell=Enumerable.Range(0,s.Grid!.CellCount).First(s.Landmass!.IsLand);s.Select(cell);
            viewport.Camera.Pan(97,31);viewport.Camera.Zoom(2,700,400);var camera=(viewport.Camera.CenterX,viewport.Camera.CenterY,viewport.Camera.Scale);
            var grid=s.Grid;var tect=s.Tectonics;var land=s.Landmass;var baseData=s.ContinentalBase;var relief=s.Relief;var context=s.Context!;
            var publications=Enumerable.Range(0,3).Select(i=>context.GetLayerData((GenerationStage)i)).ToArray();
            foreach(var variant in Enum.GetValues<TerrainDetailVariant>())
            {
                s.SelectViewOption(17);string oldInspection=s.DescribeSelection();
                long bytes=GC.GetAllocatedBytesForCurrentThread(),started=Stopwatch.GetTimestamp();s.SelectTerrainVariant(variant);
                double changeMs=Stopwatch.GetElapsedTime(started).TotalMilliseconds;bytes=GC.GetAllocatedBytesForCurrentThread()-bytes;
                Require(ReferenceEquals(oldInspection,s.DescribeSelection()),"Changing detail reformatted invariant Mantle inspection.");
                foreach(int view in Enumerable.Range(12,12))
                {
                    var ui=new LaboratoryUiState();ui.Toggle(LaboratoryAction.View);for(int i=0;i<view;i++)ui.MoveOption(1,layout);
                    Require(ui.HighlightedOption==view&&s.SelectViewOption(ui.HighlightedOption),"Real dropdown/session route lost an E2 view.");
                    viewport.Synchronize(s,1280,720,0,1);
                    Require((viewport.Camera.CenterX,viewport.Camera.CenterY,viewport.Camera.Scale)==camera&&s.SelectedCell==cell,"Detail switch reset navigation.");
                    Require(ReferenceEquals(grid,s.Grid)&&ReferenceEquals(tect,s.Tectonics)&&ReferenceEquals(land,s.Landmass)&&ReferenceEquals(baseData,s.ContinentalBase)&&ReferenceEquals(relief,s.Relief),"Detail switch regenerated a prior input.");
                    if(TectonicReliefDisplay.UsesTerrain(s.ReliefView)&&s.ShowingRelief)
                    {
                        var read=s.Terrain!.Read(cell,true);var baseline=s.Terrain.WithVariant(TerrainDetailVariant.Baseline).GetSample(cell);
                        Require(read.Sample.Applied-baseline.Applied==read.BaselineDifference,"Difference is not same-cohort BASELINE.");
                        var amps=s.Terrain.Amplitudes;
                        Require(read.Adaptation==(read.Sample.RegionalAmplitude+read.Sample.IntermediateAmplitude+read.Sample.LocalAmplitude)/(amps.Regional+amps.Intermediate+amps.Local),"Combined adaptation differs from authorized ratio.");
                        string text=s.DescribeSelection();Require(text.Contains("D APLICADO:")&&text.Contains("DIFERENCIA BASELINE:")&&text.Contains(variant.ToString()),"Actual inspector lacks selected Terrain Detail.");
                        Require(TectonicReliefDisplay.TerrainColor(TectonicReliefView.TerrainDetail,read)==TectonicReliefDisplay.Signed(read.Sample.Applied,10)&&
                            TectonicReliefDisplay.TerrainColor(TectonicReliefView.Provisional,read)==TectonicReliefDisplay.HeightColor(read.Sample.Provisional),"E2 palette uses synthetic or stale values.");
                    }
                }
                s.ReturnToMenu();s.Open();viewport.Synchronize(s,1280,720,0,1);
                Require(ReferenceEquals(context,s.Context)&&s.SelectedCell==cell,"Menu route lost the world.");
                Console.WriteLine(FormattableString.Invariant($"E2 LAB {type}/{size}/{variant}: first diagnostic {firstMs:G17} ms; variant handler {changeMs:G17} ms / {bytes} bytes; twelve views/camera/publications PASS."));
            }
            for(int i=0;i<3;i++)Require(ReferenceEquals(publications[i],context.GetLayerData((GenerationStage)i)),"E2 replaced a publication.");
            Require(context.GetLayerData(GenerationStage.Elevation)is null,"E2 published a provisional result.");
            var runner=(WorldGenerationOrchestrator)typeof(LaboratorySession).GetField("orchestrator",System.Reflection.BindingFlags.NonPublic|System.Reflection.BindingFlags.Instance)!.GetValue(s)!;
            runner.RebuildFrom(context,GenerationStage.Landmasses);viewport.Synchronize(s,1280,720,0,1);
            Require(s.Terrain is null&&!s.ShowingRelief,"Rebuild retained invalid Terrain Detail.");
            Require(s.RunNextStage()&&s.SelectViewOption(23)&&s.Terrain is not null,"Terrain Detail did not recover after manual rebuilding.");
            s.ClearSession();Require(s.Terrain is null,"Clearing retained a terrain reader.");
        }
    }
    internal static void Scales()
    {
        Require(LaboratorySession.ViewOptionCount==24,"Expected twelve Elevation views plus previous fields.");
        var ui=new LaboratoryUiState();ui.Toggle(LaboratoryAction.TerrainProfile);Require(ui.OptionCount==3,"Unexpected experimental profiles.");
        foreach(var view in new[]{TectonicReliefView.TerrainDetail,TectonicReliefView.RegionalDetail,TectonicReliefView.IntermediateDetail,TectonicReliefView.LocalDetail,TectonicReliefView.TerrainAdaptation,TectonicReliefView.DetailDifference})
            Require(TectonicReliefDisplay.TerrainColor(view,default)==ElevationVisualGeometry.Ocean,"Zero ocean became neutral land.");
        Require(TectonicReliefDisplay.Limit(TectonicReliefView.TerrainDetail)==10&&TectonicReliefDisplay.Limit(TectonicReliefView.DetailDifference)==20&&
            TectonicReliefDisplay.Limit(TectonicReliefView.RegionalDetail)==5&&TectonicReliefDisplay.Limit(TectonicReliefView.IntermediateDetail)==4&&
            TectonicReliefDisplay.Limit(TectonicReliefView.LocalDetail)==3&&TectonicReliefDisplay.Limit(TectonicReliefView.TerrainAdaptation)==1,"World-dependent or incorrect limits.");
    }
}
