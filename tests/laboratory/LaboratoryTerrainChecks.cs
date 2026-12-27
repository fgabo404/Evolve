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
                byte plate=s.Tectonics!.GetPlateId(i);byte height=s.Elevation.GetElevation(i);
                uint expected=TectonicReliefDisplay.Pack(height==0?ElevationVisualGeometry.Ocean:TectonicReliefDisplay.HeightColor(height));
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
    // Freeze the accepted real payload and check the uploaded colors against an independent fixed RGB oracle.
    // Synthetic heights cover every land byte only in this test; they never enter the generation context.
    internal static void OceanColors()
    {
        var session=new LaboratorySession();session.SetSize(MapSize.Small);session.SetWorldType(WorldType.Pangea);session.SetSeedText("0");
        Require(session.CreateSession(),"Ocean regression session failed.");
        for(int i=0;i<4;i++)Require(session.RunNextStage(),"Ocean regression manual generation failed.");
        var grid=session.Grid!;var tectonics=session.Tectonics!;var landmass=session.Landmass!;
        var publication=(LayerData<byte>)session.Context!.GetLayerData(GenerationStage.Elevation)!;
        string hash=Convert.ToHexString(System.Security.Cryptography.SHA256.HashData(publication.ToArray()));
        Require(hash=="8529F244EB853925D3016082D2A755849E31FB4992DD5A77E8B8A71D589B5572","Accepted E3 Small/Pangea/0 Elevation bytes changed.");
        Console.WriteLine("ARCH-E3-01 original E3 Elevation SHA256="+hash);
        int[] starts=new int[14],counts=new int[14];for(int i=0;i<grid.CellCount;i++)counts[tectonics.GetPlateId(i)]+=18;
        for(int i=1;i<14;i++)starts[i]=starts[i-1]+counts[i-1];
        uint Expected(byte height)
        {
            System.Numerics.Vector3 rgb;
            if(height==0)rgb=new(.16f,.36f,.65f);
            else
            {
                double t=(height-1)/98d;
                rgb=t<.4?System.Numerics.Vector3.Lerp(new(.22f,.59f,.34f),new(.67f,.68f,.43f),(float)(t/.4)):
                    System.Numerics.Vector3.Lerp(new(.67f,.68f,.43f),System.Numerics.Vector3.One,(float)((t-.4)/.6));
            }
            return (uint)(rgb.X*255)|((uint)(rgb.Y*255)<<8)|((uint)(rgb.Z*255)<<16)|0xff000000u;
        }
        void Verify(ElevationData data)
        {
            var before=Enumerable.Range(0,data.CellCount).Select(data.GetElevation).ToArray();
            var colors=TectonicReliefDisplay.Colors(session.Relief!,TectonicReliefView.Elevation,tectonics,starts,session.Terrain,data);
            var cursor=starts.ToArray();int oceans=0;
            for(int cell=0;cell<grid.CellCount;cell++)
            {
                byte height=data.GetElevation(cell),plate=tectonics.GetPlateId(cell);if(height==0)oceans++;
                for(int vertex=0;vertex<18;vertex++)Require(colors[cursor[plate]++]==Expected(height),"Independent final Elevation RGB mismatch at height "+height);
            }
            Require(oceans>0 && before.SequenceEqual(Enumerable.Range(0,data.CellCount).Select(data.GetElevation)),"Coloring mutated data or omitted oceans.");
        }
        Verify(session.Elevation!);
        var fixture=ElevationData.CreateCandidate(session.Context.Request,grid,landmass,
            Enumerable.Range(0,grid.CellCount).Select(i=>landmass.IsOcean(i)?(byte)0:(byte)(1+i%99)));
        var synthetic=ElevationData.FromLayerData(fixture,session.Context.Request,grid,landmass);
        Require(Enumerable.Range(0,grid.CellCount).Select(synthetic.GetElevation).Where(h=>h>0).Distinct().Count()==99,"Missing land palette fixture heights.");
        Verify(synthetic);
        Require(ReferenceEquals(publication,session.Context.GetLayerData(GenerationStage.Elevation))&&
            hash==Convert.ToHexString(System.Security.Cryptography.SHA256.HashData(publication.ToArray())),"Color checks replaced or mutated the real publication.");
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
