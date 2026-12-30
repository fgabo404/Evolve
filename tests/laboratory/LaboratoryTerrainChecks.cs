// Exercises final Elevation publication and retained diagnostics through actual Laboratory session/viewport logic.
// Uses real production worlds and byte-derived colors; no comparative profile route or synthetic terrain is enabled.
using Evolve.Game;
using Evolve.Definitions.WorldGeneration;
using Evolve.Engine.WorldGeneration;
using Evolve.Engine.WorldGeneration.Layers.Elevation;
internal static class LaboratoryTerrainChecks
{
    private static void Require(bool value,string text){if(!value)throw new InvalidOperationException(text);}

    // The P view is gated by actual revision-2 publication and shares the existing camera, mesh and inspector.
    internal static void ExceptionalMountains()
    {
        var session = new LaboratorySession(); session.SetSize(MapSize.Small); session.SetWorldType(WorldType.Pangea); session.SetSeedText("0");
        int option = LaboratorySession.ExceptionalMountainsOption;
        Require(!session.CanSelectViewOption(option), "Mountain diagnostics available without a world.");
        Require(session.CreateSession(), "Mountain session failed.");
        for (int i=0;i<3;i++) Require(session.RunNextStage(), "Mountain prerequisites failed.");
        Require(!session.SelectViewOption(option), "P view available before completed Elevation.");
        Require(session.RunNextStage() && session.Elevation!.GenerationRevision == 3 && session.SelectViewOption(option), "Published P view unavailable.");
        var terrain = session.Terrain!; var mountains = terrain.ExceptionalMountains;
        var publication = (LayerData<byte>)session.Context!.GetLayerData(GenerationStage.Elevation)!; var bytes = publication.ToArray();
        var viewport = new LaboratoryViewport(); viewport.Synchronize(session,1280,720,0,1);
        viewport.Camera.Pan(73,17);viewport.Camera.Zoom(1.2,300,300);
        var camera=(viewport.Camera.CenterX,viewport.Camera.CenterY,viewport.Camera.Scale);
        int peak=mountains.Summits[0].CellId;session.Select(peak);
        string text=session.DescribeSelection();
        Require(text.Contains("AJUSTE P: "+ElevationVisualGeometry.FormatHeight(mountains.GetAdjustment(peak))) &&
            text.Contains("ALTURA PREVIA B+T+M+D: "+ElevationVisualGeometry.FormatHeight(mountains.GetPreviousHeight(peak))) &&
            text.Contains("ALTURA FINAL ENTERA: "+session.Elevation!.GetElevation(peak)) && text.Contains("CUMBRE EXCEPCIONAL #1"), "Mountain inspection does not read the real contributions/published byte.");
        int[] starts=new int[14],counts=new int[14];for(int i=0;i<session.Grid!.CellCount;i++)counts[session.Tectonics!.GetPlateId(i)]+=18;
        for(int p=1;p<14;p++)starts[p]=starts[p-1]+counts[p-1];
        var colors=TectonicReliefDisplay.Colors(session.Relief!,TectonicReliefView.ExceptionalMountains,session.Tectonics!,starts,terrain,session.Elevation);
        int peakOffset=starts[session.Tectonics!.GetPlateId(peak)]+18*Enumerable.Range(0,peak).Count(i=>session.Tectonics.GetPlateId(i)==session.Tectonics.GetPlateId(peak));
        Require(colors[peakOffset]==TectonicReliefDisplay.Pack(new(1f,.15f,.8f)), "Selected exceptional summit marker missing.");
        Require(session.SelectViewOption(LaboratorySession.FinalElevationOption)&&session.SelectViewOption(option),"View switching failed.");viewport.Synchronize(session,1280,720,0,1);
        Require(camera==(viewport.Camera.CenterX,viewport.Camera.CenterY,viewport.Camera.Scale)&&session.SelectedCell==peak&&ReferenceEquals(mountains,terrain.ExceptionalMountains),"Viewing regenerated P or reset camera/selection.");
        var runner=(WorldGenerationOrchestrator)typeof(LaboratorySession).GetField("orchestrator",System.Reflection.BindingFlags.Instance|System.Reflection.BindingFlags.NonPublic)!.GetValue(session)!;
        runner.RebuildFrom(session.Context,GenerationStage.Elevation);session.RefreshPublishedData();
        Require(!session.CanSelectViewOption(option)&&!session.ShowingRelief&&publication.SequenceEqual(bytes),"Invalidation retained P capability or mutated history.");
        Require(session.RunNextStage()&&session.SelectViewOption(option)&&bytes.SequenceEqual((LayerData<byte>)session.Context.GetLayerData(GenerationStage.Elevation)!),"P rebuild changed deterministic bytes.");
    }

    // Test signed/midpoint formatting separately from independent integration checks on actual inspector text.
    internal static void DisplayRounding()
    {
        (double Value, string Text)[] cases =
        [
            (0, "0"), (-0d, "0"), (.49, "0"), (-.49, "0"), (.5, "1"), (-.5, "-1"),
            (2.49, "2"), (-2.49, "-2"), (2.5, "3"), (-2.5, "-3"),
            (2.51, "3"), (-2.51, "-3"), (3.5, "4"), (-3.5, "-4"),
            (Math.BitDecrement(2.5), "2"), (Math.BitIncrement(-2.5), "-2"), (99, "99")
        ];
        var culture = System.Globalization.CultureInfo.CurrentCulture;
        try
        {
            foreach (string locale in new[] { "en-US", "es-ES", "ar-EG" })
            {
                System.Globalization.CultureInfo.CurrentCulture = System.Globalization.CultureInfo.GetCultureInfo(locale);
                foreach (var item in cases)
                    Require(ElevationVisualGeometry.FormatHeight(item.Value) == item.Text, "Signed/midpoint rounding or invariant formatting changed.");

                var baseSample = new ContinentalBaseSample(7, 1, 3, .12345, .123456789, -.987654321,
                    2.5, -2.5, 3.49, -3.51, 15.5, 16.5, 0);
                Lines(ContinentalBaseDisplay.Describe(baseSample),
                    ("L0", "3"), ("C", "-3"), ("G", "3"), ("R", "-4"), ("PRECLAMP", "16"), ("FINAL", "17"),
                    ("PRIMARY", Number(baseSample.Primary)), ("SECONDARY", Number(baseSample.Secondary)));
                var reliefSample = new TectonicReliefSample(7, 0, 1, 15.5, 1.25f, 2.25f, 3.25f, 0, 0, 0, 0,
                    2.5, -2.5, .49, -.5, -3.51, -3.49, 12.5);
                Lines(TectonicReliefDisplay.Describe(reliefSample),
                    ("BASE", "16"), ("LEVANTAMIENTO", "3"), ("DEPRESION", "-3"), ("FLANCOS", "0"),
                    ("APORTE CIZALLA", "-1"), ("RELIEVE BRUTO", "-4"), ("RELIEVE APLICADO", "-3"),
                    ("ALTURA PROVISIONAL", "13"), ("COMPRESION", "1.25"), ("EXTENSION", "2.25"));
            }
        }
        finally { System.Globalization.CultureInfo.CurrentCulture = culture; }

        var session = new LaboratorySession(); session.SetSize(MapSize.Small); session.SetWorldType(WorldType.Pangea); session.SetSeedText("0");
        Require(session.CreateSession(), "Formatting session failed.");
        for (int stage = 0; stage < 4; stage++) Require(session.RunNextStage(), "Formatting world failed.");
        var publication = (LayerData<byte>)session.Context!.GetLayerData(GenerationStage.Elevation)!;
        var bytes = publication.ToArray();
        var mantle = session.Relief!.CreateMantleAdjustment();
        foreach (int cell in Enumerable.Range(0, session.Grid!.CellCount).Where(i => session.Landmass!.IsLand(i)).Take(32))
        {
            var relief = session.Relief.GetSample(cell); var m = mantle.GetSample(cell); var sample = session.Terrain!.GetSample(cell);
            string mantleText = TectonicReliefDisplay.DescribeMantle(relief, session.Relief, cell);
            Heights(mantleText, ("BASE", relief.ContinentalBase), ("RELIEVE", relief.Applied), ("B+T", m.Previous),
                ("M BASE", m.Base), ("M ESCALADO", m.Scaled), ("M BRUTO", m.Raw), ("M APLICADO", m.Applied), ("B+T+M", m.Provisional));
            Lines(mantleText, ("NORMALIZADO", Number(m.Normalized)));
            string detailText = TerrainDetailDisplay.Describe(relief, session.Relief, session.Terrain, cell, session.Elevation!.GetElevation(cell));
            Heights(detailText, ("BASE", relief.ContinentalBase), ("RELIEVE", relief.Applied), ("MANTO", m.Applied),
                ("H PREVIO B+T+M", sample.Previous), ("D REGIONAL", sample.Regional), ("D INTERMEDIO", sample.Intermediate),
                ("D LOCAL", sample.Local), ("D BRUTO", sample.Raw), ("D APLICADO", sample.Applied), ("DIAGNOSTICO DOUBLE B+T+M+D", sample.Provisional));
            Lines(detailText, ("RMS", Number(sample.Roughness)), ("N REGIONAL", Number(sample.Fields.Regional)),
                ("N INTERMEDIO", Number(sample.Fields.Intermediate)), ("N LOCAL", Number(sample.Fields.Local)),
                ("h", Number(sample.Response.Height)), ("r", Number(sample.Response.Roughness)), ("t", Number(sample.Response.Tectonics)),
                ("c", Number(sample.Response.Coast)), ("Fr", Number(sample.Response.Regional)),
                ("Fi", Number(sample.Response.Intermediate)), ("Fl", Number(sample.Response.Local)),
                ("AMP. EFECTIVA R", Number(sample.RegionalAmplitude)), ("AMP. EFECTIVA I", Number(sample.IntermediateAmplitude)),
                ("AMP. EFECTIVA L", Number(sample.LocalAmplitude)), ("ALTURA FINAL ENTERA", session.Elevation.GetElevation(cell).ToString(System.Globalization.CultureInfo.InvariantCulture)));
            Require(sample == session.Terrain.GetSample(cell) && m == mantle.GetSample(cell) && relief == session.Relief.GetSample(cell), "Formatting changed internal double results.");
            // An intentionally different test-only argument proves the formatter uses the published-byte input, not rounded diagnostics.
            Lines(TerrainDetailDisplay.Describe(relief, session.Relief, session.Terrain, cell, 99), ("ALTURA FINAL ENTERA", "99"));
            Lines(TerrainDetailDisplay.Describe(relief, session.Relief, session.Terrain, cell), ("ALTURA FINAL ENTERA", "NO PUBLICADA"));
        }
        Require(ReferenceEquals(publication, session.Context.GetLayerData(GenerationStage.Elevation)) && bytes.SequenceEqual(publication), "Inspection replaced or changed the published payload.");

        static string Number(double value) => value.ToString("G17", System.Globalization.CultureInfo.InvariantCulture);
        static void Lines(string text, params (string Label, string Value)[] expected)
        {
            var lines = text.Split('\n').ToHashSet(StringComparer.Ordinal);
            foreach (var item in expected) Require(lines.Contains(item.Label + ": " + item.Value), "Wrong displayed field: " + item.Label);
        }
        static void Heights(string text, params (string Label, double Value)[] expected)
        {
            // Independent oracle: split integral/fractional parts rather than calling the production rounding method.
            Lines(text, expected.Select(item =>
            {
                double integer = Math.Truncate(item.Value);
                if (Math.Abs(item.Value - integer) >= .5) integer += Math.Sign(item.Value);
                return (item.Label, ((long)integer).ToString(System.Globalization.CultureInfo.InvariantCulture));
            }).ToArray());
        }
    }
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
            for(int view=12;view<LaboratorySession.ViewOptionCount;view++)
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
        byte[] historical=ElevationData.CreateCandidate(session.Context.Request,grid,landmass,Enumerable.Range(0,grid.CellCount).Select(i=>landmass.IsOcean(i)?(byte)0:(byte)Math.Floor(Math.Clamp(session.Terrain!.GetSample(i).Provisional,1,99)+.5))).ToArray();
        System.Buffers.Binary.BinaryPrimitives.WriteUInt32LittleEndian(historical.AsSpan(8,4),1);
        string historicalHash=Convert.ToHexString(System.Security.Cryptography.SHA256.HashData(historical));
        Require(historicalHash=="8529F244EB853925D3016082D2A755849E31FB4992DD5A77E8B8A71D589B5572","Accepted E3 Small/Pangea/0 Elevation bytes changed.");
        Console.WriteLine("ARCH-E3-01 original E3 Elevation SHA256="+historicalHash);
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
        Require(LaboratorySession.ViewOptionCount==25&&LaboratorySession.ViewOptionName(LaboratorySession.FinalElevationOption)=="ELEVATION","Wrong consolidated selector.");
        Require(!Enum.GetNames<LaboratoryAction>().Contains("TerrainProfile")&&!Enum.GetNames<TectonicReliefView>().Contains("DetailDifference")&&typeof(LaboratorySession).GetMethod("SelectTerrainVariant")is null,"Retired controls remain public.");
        Require(typeof(TerrainDetailDiagnostics).GetMethod("WithVariant")is null&&typeof(TerrainDetailDiagnostics).GetProperty("Variant")is null,"Historical selection escaped engine tests.");
        foreach(var view in new[]{TectonicReliefView.TerrainDetail,TectonicReliefView.RegionalDetail,TectonicReliefView.IntermediateDetail,TectonicReliefView.LocalDetail,TectonicReliefView.TerrainAdaptation})
            Require(TectonicReliefDisplay.TerrainColor(view,default)==ElevationVisualGeometry.Ocean,"Ocean looks like zero detail land.");
    }
}
