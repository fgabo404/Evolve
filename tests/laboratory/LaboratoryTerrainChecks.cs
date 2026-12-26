// Exercises final Elevation publication and retained diagnostics through actual Laboratory session/viewport logic.
// Uses real production worlds and byte-derived colors; no comparative profile route or synthetic terrain is enabled.
using Evolve.Game;
using Evolve.Definitions.WorldGeneration;
using Evolve.Engine.WorldGeneration;
using Evolve.Engine.WorldGeneration.Layers.Elevation;
internal static class LaboratoryTerrainChecks
{
    private static void Require(bool value,string text){if(!value)throw new InvalidOperationException(text);}
    internal static void Lifecycle()
    {
        foreach(var type in new[]{WorldType.Pangea,WorldType.Continents,WorldType.Archipelagos})foreach(var size in Enum.GetValues<MapSize>())
        {
            var s=new LaboratorySession();s.SetWorldType(type);s.SetSize(size);s.SetSeedText("0");s.Open();
            Require(s.CreateSession()&&s.RunNextStage()&&s.RunNextStage()&&s.RunNextStage(),"Real upstream generation failed.");
            Require(!s.SelectViewOption(LaboratorySession.FinalElevationOption)&&s.CanAdvance&&s.Elevation is null,"Final view was available before publication.");
            var controller=new LaboratoryViewport();controller.Synchronize(s,1280,720,0,1);s.Select(s.Grid!.CellCount/2);
            controller.Camera.Pan(124,40);controller.Camera.Zoom(2,640,360);var camera=(controller.Camera.CenterX,controller.Camera.CenterY,controller.Camera.Scale);
            var previous=Enumerable.Range(0,3).Select(i=>s.Context!.GetLayerData((GenerationStage)i)).ToArray();
            Require(s.RunNextStage()&&s.Elevation is not null&&s.ReliefView==TectonicReliefView.Elevation,"Manual Elevation did not publish/show final data.");
            var publication=(LayerData<byte>)s.Context!.GetLayerData(GenerationStage.Elevation)!;var snapshot=publication.ToArray();
            for(int view=12;view<23;view++)
            {
                Require(s.SelectViewOption(view),"Retained Elevation diagnostic unavailable.");controller.Synchronize(s,1280,720,0,1);
                Require(camera==(controller.Camera.CenterX,controller.Camera.CenterY,controller.Camera.Scale)&&s.SelectedCell==s.Grid.CellCount/2,"View switch changed camera or selection.");
                Require(ReferenceEquals(publication,s.Context.GetLayerData(GenerationStage.Elevation)),"Viewing regenerated Elevation.");
            }
            s.SelectViewOption(LaboratorySession.FinalElevationOption);int cell=s.SelectedCell!.Value;
            Require(s.DescribeSelection().Contains("ALTURA FINAL ENTERA: "+s.Elevation!.GetElevation(cell))&&s.DescribeSelection().Contains("DIAGNOSTICO DOUBLE B+T+M+D:"),"Final integer and decimal diagnostics are not distinguished.");
            int[] starts=new int[14],counts=new int[14];for(int i=0;i<s.Grid.CellCount;i++)counts[s.Tectonics!.GetPlateId(i)]+=18;
            for(int i=1;i<14;i++)starts[i]=starts[i-1]+counts[i-1];
            var colors=TectonicReliefDisplay.Colors(s.Relief!,TectonicReliefView.Elevation,s.Tectonics!,starts,s.Terrain,s.Elevation);var cursor=starts.ToArray();
            for(int i=0;i<s.Grid.CellCount;i++)
            {
                byte plate=s.Tectonics!.GetPlateId(i);uint expected=TectonicReliefDisplay.Pack(TectonicReliefDisplay.HeightColor(s.Elevation.GetElevation(i)));
                for(int v=0;v<18;v++)Require(colors[cursor[plate]++]==expected,"Final map color does not read the published byte.");
            }
            s.ReturnToMenu();s.Open();controller.Synchronize(s,1280,720,0,1);
            Require(camera==(controller.Camera.CenterX,controller.Camera.CenterY,controller.Camera.Scale),"Navigation reset camera.");
            var runner=(WorldGenerationOrchestrator)typeof(LaboratorySession).GetField("orchestrator",System.Reflection.BindingFlags.Instance|System.Reflection.BindingFlags.NonPublic)!.GetValue(s)!;
            runner.RebuildFrom(s.Context,GenerationStage.Elevation);controller.Synchronize(s,1280,720,0,1);
            Require(s.Elevation is null&&!s.SelectViewOption(LaboratorySession.FinalElevationOption)&&s.Terrain is not null,"Elevation invalidation kept final data or dropped valid prior diagnostics.");
            Require(s.RunNextStage()&&snapshot.SequenceEqual((LayerData<byte>)s.Context.GetLayerData(GenerationStage.Elevation)!),"Manual rebuild changed deterministic bytes.");
            for(int i=0;i<3;i++)Require(ReferenceEquals(previous[i],s.Context.GetLayerData((GenerationStage)i)),"Rebuild replaced upstream publication.");
            s.ClearSession();Require(s.Elevation is null&&s.Terrain is null,"Cleared session retained data.");
        }
    }
    internal static void Scales()
    {
        Require(LaboratorySession.ViewOptionCount==23&&LaboratorySession.ViewOptionName(LaboratorySession.FinalElevationOption)=="ELEVATION","Wrong consolidated selector.");
        Require(!Enum.GetNames<LaboratoryAction>().Contains("TerrainProfile")&&!Enum.GetNames<TectonicReliefView>().Contains("DetailDifference")&&typeof(LaboratorySession).GetMethod("SelectTerrainVariant")is null,"Retired controls remain public.");
        Require(typeof(TerrainDetailDiagnostics).GetMethod("WithVariant")is null&&typeof(TerrainDetailDiagnostics).GetProperty("Variant")is null,"Historical selection escaped engine tests.");
        foreach(var view in new[]{TectonicReliefView.TerrainDetail,TectonicReliefView.RegionalDetail,TectonicReliefView.IntermediateDetail,TectonicReliefView.LocalDetail,TectonicReliefView.TerrainAdaptation})
            Require(TectonicReliefDisplay.TerrainColor(view,default)==ElevationVisualGeometry.Ocean,"Ocean looks like zero detail land.");
    }
}
