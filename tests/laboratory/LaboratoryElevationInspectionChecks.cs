// Verifies the real Elevation summary, published-byte ownership and expandable technical-card layout.
// Exercises production UI/cache/lifecycle code independently of OpenGL and preserves complete legacy diagnostics.
using System.Globalization;
using System.Reflection;
using Evolve.Game;
using Evolve.Engine.WorldGeneration;

internal static class LaboratoryElevationInspectionChecks
{
    private static void Require(bool value, string message)
    {
        if (!value) throw new InvalidOperationException(message);
    }

    private static LaboratorySession Generate()
    {
        var session = new LaboratorySession(); session.SetSeedText("0"); session.Open();
        Require(session.CreateSession(), "Session failed.");
        for (int stage = 0; stage < 4; stage++) Require(session.RunNextStage(), "Real Elevation failed.");
        return session;
    }

    internal static void Values()
    {
        Require(LegacyBitmapFont.Rows('+').Length == 7 && LegacyBitmapFont.Rows('+')[3] == 31, "Positive contribution signs have no visible bitmap glyph.");
        Require(ElevationCellInspection.SignedHeight(2.5) == "+3" && ElevationCellInspection.SignedHeight(-2.5) == "-3" &&
            ElevationCellInspection.SignedHeight(.49) == "0" && ElevationCellInspection.SignedHeight(-.49) == "0", "Signed display rounding changed.");
        var session = Generate(); var ui = new LaboratoryUiState();
        var publication = (LayerData<byte>)session.Context!.GetLayerData(GenerationStage.Elevation)!;
        var bytes = publication.ToArray();
        bool independentFinal = false;
        int ocean = Enumerable.Range(0, session.Grid!.CellCount).First(cell => session.Elevation!.IsOcean(cell));
        int peak = session.Terrain!.ExceptionalMountains.Summits[0].CellId;
        var cells = new[] { ocean, peak }.Concat(Enumerable.Range(0, 100));
        foreach (int cell in cells)
        {
            session.Select(cell); string technical = session.DescribeSelection();
            var summary = ui.InspectElevation(session)!;
            Require(summary.FinalHeight == session.Elevation!.GetElevation(cell) && summary.HeightText == summary.FinalHeight.ToString(CultureInfo.InvariantCulture) &&
                summary.ConceptualMeters == (summary.FinalHeight * 40).ToString(CultureInfo.InvariantCulture) + " M", "Final height/meters not derived from published byte.");
            var relief = session.Relief!.GetSample(cell); var terrain = session.Terrain.Read(cell).Sample;
            double[] actual = [relief.ContinentalBase, relief.Applied, session.Relief.CreateMantleAdjustment().GetSample(cell).Applied,
                terrain.Applied, session.Terrain.ExceptionalMountains.GetAdjustment(cell)];
            for (int term = 0; term < 5; term++)
                Require(summary.Composition[term].Value == ElevationCellInspection.SignedHeight(actual[term]), "Summary contribution differs from real diagnostics.");
            independentFinal |= summary.Composition.Sum(item => int.Parse(item.Value, CultureInfo.InvariantCulture)) != summary.FinalHeight;
            Require(summary.TechnicalText == technical && summary.TechnicalText.Contains(terrain.Roughness.ToString("G17", CultureInfo.InvariantCulture)), "Existing diagnostics/precision were lost.");
            Require(summary.General[0].Value == cell.ToString(CultureInfo.InvariantCulture) && summary.General[1].Value == session.Tectonics!.GetPlateId(cell).ToString(CultureInfo.InvariantCulture) &&
                summary.General[2].Value == relief.LandmassId.ToString(CultureInfo.InvariantCulture) && summary.General[3].Value == terrain.CoastalDistance.ToString(CultureInfo.InvariantCulture), "General identifiers/coast changed.");
            foreach (int columns in new[] { 1, 17, 40, 80 })
                Require(string.Concat(summary.TechnicalLines(columns)) == technical.Replace("\n", ""), "Technical wrapping drops characters.");
        }
        Require(independentFinal, "Fixture did not distinguish the published byte from rounded summary addition.");
        Require(bytes.SequenceEqual(publication), "Inspection changed Elevation bytes.");
        var cached = ui.InspectElevation(session); _ = cached!.TechnicalLines(40);
        long allocated = GC.GetAllocatedBytesForCurrentThread();
        for (int i = 0; i < 1000; i++) { _ = ui.InspectElevation(session); _ = cached.TechnicalLines(40); }
        Require(GC.GetAllocatedBytesForCurrentThread() == allocated, "Stable inspection reformats or allocates.");
        var culture = CultureInfo.CurrentCulture;
        try { CultureInfo.CurrentCulture = CultureInfo.GetCultureInfo("es-ES"); Require(ReferenceEquals(cached, ui.InspectElevation(session)), "Locale changed the cached summary."); }
        finally { CultureInfo.CurrentCulture = culture; }
    }

    internal static void LayoutAndLifecycle()
    {
        var session = Generate(); session.Select(session.Grid!.CellCount / 2);
        var ui = new LaboratoryUiState(); var viewport = new LaboratoryViewport();
        foreach (var size in new[] { (400, 300, 1d), (1280, 720, 1d), (1600, 1000, 2d), (2400, 1800, 3d) })
        {
            ui.Reset(); var collapsed = viewport.Synchronize(session, size.Item1, size.Item2, double.MaxValue, size.Item3, ui);
            Require(!ui.TechnicalDetailsExpanded && collapsed.InformationHeight == ElevationCellInspection.CollapsedHeight, "Inspection is not initially collapsed.");
            var hit = collapsed.Control(LaboratoryAction.TechnicalDetails);
            Require(ui.HitTest(collapsed, hit.X + 2, hit.Y + 2)?.Action == LaboratoryAction.TechnicalDetails, "Toggle hit bounds are unreachable after scroll/DPI.");
            var camera = (viewport.Camera.CenterX, viewport.Camera.CenterY, viewport.Camera.Scale);
            var summary = ui.InspectElevation(session)!;
            ui.ToggleTechnicalDetails(); var expanded = viewport.Synchronize(session, size.Item1, size.Item2, double.MaxValue, size.Item3, ui);
            int lines = summary.TechnicalLines(ElevationCellInspection.TechnicalColumns(expanded.SidebarClip.Width / expanded.Scale)).Count;
            Require(expanded.InformationHeight == collapsed.InformationHeight + lines * 12 + 16 && expanded.MaximumScroll > collapsed.MaximumScroll, "Expanded diagnostics cannot all be scrolled into view.");
            Require(camera == (viewport.Camera.CenterX, viewport.Camera.CenterY, viewport.Camera.Scale), "Inspection expansion changed the map camera.");
            ui.ScrollBy(0, expanded); ui.ToggleTechnicalDetails();
            var restored = viewport.Synchronize(session, size.Item1, size.Item2, ui.Scroll, size.Item3, ui); ui.ScrollBy(0, restored);
            Require(ui.Scroll <= restored.MaximumScroll && restored.InformationHeight == collapsed.InformationHeight, "Collapse retains invalid scroll bounds.");
        }
        var context = session.Context!; var publication = context.GetLayerData(GenerationStage.Elevation);
        for (int option = 0; option < LaboratorySession.ViewOptionCount; option++)
        {
            session.SelectViewOption(option);
            Require((ui.InspectElevation(session) is not null) == (option == LaboratorySession.FinalElevationOption), "Summary leaked into another view.");
        }
        session.SelectViewOption(LaboratorySession.FinalElevationOption); _ = ui.InspectElevation(session); ui.ToggleTechnicalDetails();
        session.Select(0); _ = ui.InspectElevation(session);
        Require(ui.TechnicalDetailsExpanded && ReferenceEquals(publication, context.GetLayerData(GenerationStage.Elevation)), "Selection changed UI preference or publication.");
        var runner = (WorldGenerationOrchestrator)typeof(LaboratorySession).GetField("orchestrator", BindingFlags.Instance | BindingFlags.NonPublic)!.GetValue(session)!;
        runner.RebuildFrom(context, GenerationStage.Elevation); viewport.Synchronize(session, 1280, 720, 0, 1, ui);
        Require(ui.InspectElevation(session) is null && !ui.TechnicalDetailsExpanded, "Rebuild kept stale summary/expansion.");
        Require(session.RunNextStage(), "Elevation rebuild failed.");
        Require(ui.InspectElevation(session) is not null && !ui.TechnicalDetailsExpanded, "New publication is not collapsed.");
    }
}
