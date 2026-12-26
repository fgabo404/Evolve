// Exercises the actual eight-view display, geometry, selection and popup models without OpenTK.
// All numerical expectations come from real published schema-2 data or unchanged legacy M fixtures.
using System.Buffers.Binary;
using System.Numerics;
using Evolve.Game;
using Evolve.Definitions.WorldGeneration;
using Evolve.Engine.WorldGeneration;
using Evolve.Engine.WorldGeneration.Layers.Grid;
using Evolve.Engine.WorldGeneration.Layers.Grid.Geometry;
using Evolve.Engine.WorldGeneration.Layers.Tectonics;

internal static class LaboratoryDynamicsChecks
{
    private static void Require(bool value,string message) { if(!value)throw new InvalidOperationException(message); }
    private static LaboratorySession Generated(MapSize size,long seed=0)
    {
        var session=new LaboratorySession();session.SetSize(size);session.SetSeedText(seed.ToString(System.Globalization.CultureInfo.InvariantCulture));
        Require(session.CreateSession() && session.RunNextStage() && session.RunNextStage(),"Real Grid/Tectonics setup failed.");return session;
    }
    internal static void Views()
    {
        Require(Enum.GetValues<TectonicView>().Length==8 && TectonicDisplay.OptionCount==9,"Eight views plus Grid required.");
        foreach(var size in Enum.GetValues<MapSize>())foreach(long seed in new[]{0L,-1L})
        {
            var session=Generated(size,seed);var context=session.Context!;var grid=session.Grid!;var data=session.Tectonics!;var display=session.Display!;
            var publication=(LayerData<uint>)context.GetLayerData(GenerationStage.Tectonics)!;uint[] before=publication.ToArray();
            var mesh=TectonicVisualGeometry.Build(grid,data);
            var camera=new GridCamera();camera.SetViewport(new LaboratoryLayout(1280,720).Viewport);camera.SetBounds(GridVisualGeometry.Bounds(grid));camera.Pan(23,-17);camera.Zoom(2,500,400);
            var point=camera.ToScreen(100,50);session.Select(grid.CellCount-1);
            foreach(var view in Enum.GetValues<TectonicView>())
            {
                Require(session.SelectViewOption(1+(int)view) && session.TectonicView==view && session.ViewName==TectonicDisplay.Name(view),"Wrong selected field.");
                var scale=display.Scale(view);double maximum=0;
                uint[] colors=TectonicFieldGeometry.Colors(display,view,mesh.Starts);var cursor=mesh.Starts.ToArray();
                for(int cell=0;cell<grid.CellCount;cell++)
                {
                    double expected=view switch
                    {
                        TectonicView.Plates=>data.GetPlateId(cell),TectonicView.Motion=>data.GetMotion(data.GetPlateId(cell)).SpeedCmPerYear,
                        TectonicView.Compression=>data.GetInfluence(cell).Compression,TectonicView.Extension=>data.GetInfluence(cell).Extension,
                        TectonicView.Shear=>data.GetInfluence(cell).Shear,TectonicView.MantlePotential=>data.GetMantle(cell).Potential,
                        TectonicView.MantleFlow=>data.GetMantle(cell).Magnitude,_=>data.GetMantle(cell).SignedVertical
                    };
                    Require(BitConverter.DoubleToInt64Bits(display.Value(view,cell))==BitConverter.DoubleToInt64Bits(expected),"Display changed a published number.");
                    maximum=Math.Max(maximum,Math.Abs(expected));byte owner=data.GetPlateId(cell);uint color=display.CellColor(view,cell);
                    for(int vertex=0;vertex<18;vertex++)Require(colors[cursor[owner]++]==color,"Color belongs to a different grouped hex.");
                    Require((color>>24)==255,"Unexpected transparency.");
                }
                Require(scale.Maximum==maximum && scale.Minimum==(view is TectonicView.MantlePotential or TectonicView.VerticalMotion?-maximum:0),"Scale is not the actual result range.");
                if(view is TectonicView.MantlePotential or TectonicView.VerticalMotion)
                    Require(display.ColorAt(view,0)==TectonicDisplay.Neutral,"Signed neutral zero is misleading.");
                Require(ReferenceEquals(context,session.Context)&&ReferenceEquals(data,session.Tectonics)&&ReferenceEquals(grid,session.Grid)&&
                    ReferenceEquals(display,session.Display)&&ReferenceEquals(publication,context.GetLayerData(GenerationStage.Tectonics))&&publication.SequenceEqual(before)&&
                    session.SelectedCell==grid.CellCount-1&&camera.ToScreen(100,50)==point,"View switch regenerated, mutated or displaced inspection.");
                var i=data.GetInfluence(grid.CellCount-1);var m=data.GetMantle(grid.CellCount-1);string text=session.DescribeSelection();
                Require(text.Contains(FormattableString.Invariant($"C: {i.Compression:G9}"))&&text.Contains(FormattableString.Invariant($"E: {i.Extension:G9}"))&&
                    text.Contains(FormattableString.Invariant($"CIZALLA: {i.Shear:G9}"))&&text.Contains(FormattableString.Invariant($"POTENCIAL: {m.Potential:G9}"))&&
                    text.Contains(FormattableString.Invariant($"FLUJO X: {m.FlowX:G9}"))&&text.Contains(FormattableString.Invariant($"FLUJO Y: {m.FlowY:G9}"))&&
                    text.Contains(FormattableString.Invariant($"VERTICAL: {m.SignedVertical:G9}")),"Cell card does not show actual values.");
                var motion=data.GetMotion(data.GetPlateId(grid.CellCount-1));
                Require(text.Contains(FormattableString.Invariant($"DIRECCION: {motion.DirectionDegrees:G17} GRADOS"))&&
                    text.Contains(FormattableString.Invariant($"VELOCIDAD: {motion.SpeedCmPerYear:G17} CM/ANO"))&&
                    text.Contains(FormattableString.Invariant($"MAGNITUD: {m.Magnitude:G17}"))&&
                    text.Contains(FormattableString.Invariant($"ASCENSO: {m.Upwelling:G9}"))&&
                    text.Contains(FormattableString.Invariant($"DESCENSO: {m.Downwelling:G9}")),"Selection formatting lost approved precision or labels.");
                // A locale change must not alter the existing invariant player-facing text.
                var previousCulture=System.Globalization.CultureInfo.CurrentCulture;
                try
                {
                    System.Globalization.CultureInfo.CurrentCulture=System.Globalization.CultureInfo.GetCultureInfo("es-ES");
                    Require(session.DescribeSelection()==text,"Selection text depends on the system culture.");
                }
                finally { System.Globalization.CultureInfo.CurrentCulture=previousCulture; }
                session.ReturnToMenu();session.OpenFromMenu(MainMenuButton.Laboratory);
                Require(session.TectonicView==view&&session.SelectedCell==grid.CellCount-1,"LAB reopening lost field/selection.");
            }
            Require(new TectonicScale(0,0,"zero").Fraction(0)==.5,"Zero-range visual scale is not bounded.");
            Require(session.SelectViewOption(0)&&session.SelectedView==GenerationStage.Grid,"Grid view lost.");
            Console.WriteLine($"E4-02 VIEWS {size}/{seed}: eight exhaustive values/color mappings and unchanged publication/camera/selection passed.");
        }
    }

    internal static void Arrows()
    {
        foreach(var size in Enum.GetValues<MapSize>())
        {
            var session=Generated(size);var grid=session.Grid!;var display=session.Display!;var data=session.Tectonics!;
            var motion=TectonicFieldGeometry.Arrows(grid,display,TectonicView.Motion);Require(motion.Length==14*12,"Missing real plate arrows.");
            for(byte plate=0;plate<14;plate++)
            {
                var value=data.GetMotion(plate);var origin=FlatHexGeometry.Center(grid.GetOffset(data.GetPlate(plate).SeedCellId));
                Check(motion,plate*12,origin,value.Velocity.X,value.Velocity.Y,grid.Rows*.07*value.SpeedCmPerYear/display.Scale(TectonicView.Motion).Maximum);
            }
            int[] samples=TectonicFieldGeometry.FlowSamples(grid).ToArray();
            Require(samples.Length<=1200 && samples.Distinct().Count()==samples.Length,"Unbounded or duplicated flow sampling.");
            var flow=TectonicFieldGeometry.Arrows(grid,display,TectonicView.MantleFlow);int offset=0;
            foreach(int cell in samples)
            {
                var value=data.GetMantle(cell);if(value.Magnitude==0)continue;
                var origin=FlatHexGeometry.Center(grid.GetOffset(cell));
                Check(flow,offset,origin,value.FlowX,value.FlowY,TectonicFieldGeometry.FlowStride(grid)*.85*value.Magnitude/display.Scale(TectonicView.MantleFlow).Maximum);offset+=12;
            }
            Require(offset==flow.Length,"Glyph is not bound to a published sample.");
            Console.WriteLine($"E4-02 GLYPHS {size}: 14 motion arrows and {samples.Length} real-cell flow samples passed.");
        }
        static void Check(float[] vertices,int offset,Vector2 origin,double x,double y,double length)
        {
            Require(vertices[offset]==origin.X&&vertices[offset+1]==origin.Y,"Glyph origin is not an engine center.");
            double dx=vertices[offset+2]-origin.X,dy=vertices[offset+3]-origin.Y;
            // Presentation endpoints round to float world coordinates; this is a screen-geometry guard, not a numerical model tolerance.
            Require(dx*x+dy*y>=0 && Math.Abs(dx*y-dy*x)<=.0002*Math.Max(1,Math.Sqrt(x*x+y*y)) && Math.Abs(Math.Sqrt(dx*dx+dy*dy)-length)<=.0002,
                "Glyph direction/relative length differs from the published vector.");
            for(int index=offset;index<offset+12;index++)Require(float.IsFinite(vertices[index]),"Nonfinite display glyph.");
        }
    }

    internal static void Popups()
    {
        foreach(var size in new[]{(400,300,1),(800,600,2),(1200,900,3),(400,240,3),(2560,1440,2)})
        {
            var layout=new LaboratoryLayout(size.Item1,size.Item2,0,size.Item3,true);var ui=new LaboratoryUiState();ui.Toggle(LaboratoryAction.View);
            var reached=new HashSet<int>();
            for(int index=0;index<LaboratorySession.ViewOptionCount;index++)
            {
                ui.EnsureVisible(layout);int selected=ui.HighlightedOption;
                var bounds=layout.DropdownOption(LaboratoryAction.View,selected,ui.OptionCount,ui.FirstOption);
                double x=bounds.X+bounds.Width/2,y=bounds.Y+bounds.Height/2;
                Require(layout.SidebarClip.Contains(x,y)&&ui.HitTest(layout,x,y)==new LaboratoryHit(LaboratoryAction.Option,selected),"Keyboard popup option is clipped or misaligned.");
                reached.Add(selected);ui.MoveOption(1,layout);
            }
            Require(reached.Count==LaboratorySession.ViewOptionCount&&ui.HighlightedOption==0,"View choices do not wrap.");
            for(int count=0;count<ui.OptionCount;count++)ui.ScrollOptions(1,layout);
            Require(ui.FirstOption==Math.Max(0,ui.OptionCount-layout.VisibleOptions(ui.OptionCount))&&ui.Dropdown==LaboratoryAction.View,"Wheel lost popup or last option.");
            ui.CloseTransient();Require(ui.FirstOption==0&&ui.Dropdown is null,"Focus/resize cancellation retained popup state.");
        }
    }

    internal static void Lifecycle()
    {
        int invocations=0;
        var real=new TectonicPlatesLayer();var session=new LaboratorySession([new HexGridLayer(),new Probe(inputs=>
        { if(invocations++==0)throw new InvalidOperationException("test-only failure");return real.Execute(inputs); })]);
        session.CreateSession();Require(session.RunNextStage(),"Grid setup failed.");var grid=session.Grid;session.Select(0);
        Require(!session.RunNextStage()&&session.Tectonics is null&&session.Display is null&&session.SelectedView==GenerationStage.Grid,"Failure displayed fabricated fields.");
        for(int option=1;option<9;option++)Require(!session.SelectViewOption(option),"Failed/pending field selected.");
        Require(session.RunNextStage()&&invocations==2,"Manual retry failed.");
        session.SelectTectonicView(TectonicView.VerticalMotion);var old=session.Tectonics!;var selected=old.GetMantle(0);
        foreach(var view in Enum.GetValues<TectonicView>())session.SelectTectonicView(view);
        Require(invocations==2,"View switch executed a layer.");
        var registry=new WorldGenerationLayerRegistry(Enum.GetValues<GenerationStage>().Select(stage=>stage switch
        { GenerationStage.Grid=>(IWorldGenerationLayer)new HexGridLayer(),GenerationStage.Tectonics=>real,_=>new Guard(stage) }));
        var coordinator=new WorldGenerationOrchestrator(registry);coordinator.RebuildFrom(session.Context!,GenerationStage.Tectonics);session.RefreshPublishedData();
        Require(session.Tectonics is null&&session.Display is null&&ReferenceEquals(grid,session.Grid)&&session.SelectedCell==0&&session.SelectedView==GenerationStage.Grid,"Rebuild retained stale image or discarded Grid selection.");
        Require(session.RunNextStage()&&invocations==3&&old.GetMantle(0)==selected&&session.Tectonics!.GetMantle(0)==selected&&!ReferenceEquals(old,session.Tectonics),"Rebuild/retry changed historical data.");
        coordinator.RebuildFrom(session.Context!,GenerationStage.Grid);session.RefreshPublishedData();
        Require(session.Grid is null&&session.Tectonics is null&&session.Display is null&&session.SelectedCell is null&&session.SelectedView is null,"Grid invalidation retained stale rendering.");
        Require(session.TectonicView==TectonicView.VerticalMotion,"Grid invalidation reset the retained field preference.");
        Require(session.RunNextStage(),"Manual Grid rebuild failed.");var rebuilt=session.Grid;session.Select(0);
        coordinator.RebuildFrom(session.Context!,GenerationStage.Grid);coordinator.RunNext(session.Context!);session.RefreshPublishedData();
        Require(session.Grid is not null&&!ReferenceEquals(rebuilt,session.Grid)&&session.SelectedCell is null&&session.Display is null,
            "A completed Grid replacement between frames retained stale references.");
        // Creating a context and clearing it share view cleanup but retain their distinct context/notice policies.
        Require(session.RunNextStage()&&session.SelectTectonicView(TectonicView.VerticalMotion),"Replacement Tectonics setup failed.");
        session.Select(0);session.ToggleBoundaries();session.ToggleMotion();var previous=session.Context!;
        Require(session.CreateSession()&&!ReferenceEquals(previous,session.Context)&&session.Grid is null&&session.Tectonics is null&&
            session.Display is null&&session.SelectedCell is null&&session.SelectedView is null&&session.TectonicView==TectonicView.Plates&&
            !session.ShowBoundaries&&!session.ShowMotion&&session.Notice=="SESION CREADA. GRID PENDIENTE.","New session retained old views or changed overlays/notices.");
        Require(previous.GetProgress().GetStatus(GenerationStage.Tectonics)==GenerationStageStatus.Completed&&old.GetMantle(0)==selected,
            "View cleanup changed the previous context or historical data.");
        Require(session.RunNextStage(),"Fresh manual Grid failed.");session.Select(0);session.ClearSession();
        Require(session.Context is null&&session.Grid is null&&session.Tectonics is null&&session.Display is null&&session.SelectedCell is null&&
            session.SelectedView is null&&session.TectonicView==TectonicView.Plates&&!session.ShowBoundaries&&!session.ShowMotion&&
            session.Notice=="CONFIGURE Y CREE UNA NUEVA SESION."&&session.DescribeSelection()=="SELECCIONE UN HEXAGONO EN EL MAPA.",
            "ClearSession retained data or changed the existing empty selection text.");
    }

    internal static void Legacy()
    {
        byte[] raw=File.ReadAllBytes(Path.Combine(AppContext.BaseDirectory,"legacy-m.words"));uint[] words=new uint[raw.Length/4];
        for(int index=0;index<words.Length;index++)words[index]=BinaryPrimitives.ReadUInt32LittleEndian(raw.AsSpan(index*4));
        var session=new LaboratorySession([new HexGridLayer(),new Probe(_=>LayerExecutionResult.Success(new LayerData<uint>(GenerationStage.Tectonics,words)))]);
        session.CreateSession();Require(session.RunNextStage()&&session.RunNextStage(),"Real legacy M fixture rejected.");
        Require(session.CanSelectViewOption(1)&&session.CanSelectViewOption(2),"Legacy real plate/motion views lost.");
        for(int option=3;option<9;option++)Require(!session.CanSelectViewOption(option)&&!session.SelectViewOption(option),"Missing legacy field was invented.");
        session.Select(0);Require(session.DescribeSelection().Contains("INFLUENCIAS: NO DISPONIBLES")&&session.DescribeSelection().Contains("MANTLE: NO DISPONIBLE"),"Legacy absence not disclosed.");
    }
    private sealed class Probe(Func<GenerationLayerInputs,LayerExecutionResult> execute):IWorldGenerationLayer
    { public GenerationStage Stage=>GenerationStage.Tectonics;public LayerExecutionResult Execute(GenerationLayerInputs inputs)=>execute(inputs); }
    private sealed class Guard(GenerationStage stage):IWorldGenerationLayer
    { public GenerationStage Stage=>stage;public LayerExecutionResult Execute(GenerationLayerInputs inputs)=>throw new NotSupportedException("Test registry unavailable stage"); }
}
