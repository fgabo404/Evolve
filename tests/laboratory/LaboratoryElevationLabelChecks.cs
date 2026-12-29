// Checks the actual Elevation label layout against exhaustive independent viewport enumeration.
// Synthetic bytes stay inside tests; real session checks protect view gating and publication identity.
using Evolve.Game;
using Evolve.Definitions.WorldGeneration;
using Evolve.Engine.WorldGeneration;
using Evolve.Engine.WorldGeneration.Layers.Elevation;
using Evolve.Engine.WorldGeneration.Layers.Grid;
using Evolve.Engine.WorldGeneration.Layers.Grid.Geometry;
using Evolve.Engine.WorldGeneration.Layers.Landmass;

internal static class LaboratoryElevationLabelChecks
{
    private static long checksum;
    private static void Require(bool value, string message)
    {
        if (!value) throw new InvalidOperationException(message);
    }

    // Compare culling to a full-cell oracle at seams, poles, multiple visible copies and framebuffer sizes.
    internal static void Layout()
    {
        foreach (var size in Enum.GetValues<MapSize>())
        {
            var grid = new HexGridData(size);
            var landmass = LandmassData.FromLayerData(LaboratoryLandmassChecks.Fixture(grid), grid);
            var request = new GenerationRequest(17, new(WorldType.Pangea, size));
            byte[] heights = Enumerable.Range(0, grid.CellCount).Select(cell => landmass.IsLand(cell) ? (byte)(1 + cell % 99) : (byte)0).ToArray();
            var publication = ElevationData.CreateCandidate(request, grid, landmass, heights);
            var data = ElevationData.FromLayerData(publication, request, grid, landmass);
            var camera = new GridCamera();
            camera.SetViewport(new(280, 18, 1000, 684));
            camera.SetBounds(GridVisualGeometry.Bounds(grid), GridVisualGeometry.PeriodWidth(grid));
            Require(!ElevationCellLabels.Enumerate(grid, data, camera).MoveNext(), "Labels appear at fit zoom.");
            SetScale(camera, 18.01);
            Compare(grid, data, camera);
            camera.Pan(camera.CenterX * camera.Scale, 0);
            Compare(grid, data, camera);
            camera.Pan(12345 * camera.HorizontalPeriod * camera.Scale, -camera.CenterY * camera.Scale);
            Compare(grid, data, camera);
            camera.Pan(0, camera.CenterY * camera.Scale);
            Compare(grid, data, camera);
            SetScale(camera, 27.01);
            Compare(grid, data, camera);
            SetScale(camera, 36);
            camera.SetViewport(new(560, 36, 2000, 1368));
            Compare(grid, data, camera);
            SetScale(camera, 500);
            Compare(grid, data, camera);
            SetScale(camera, 18.01);
            camera.SetViewport(new(0, 0, camera.HorizontalPeriod * camera.Scale * 2.2, 200));
            Compare(grid, data, camera);
            camera.SetViewport(new(0, 0, 0, 0));
            Require(!ElevationCellLabels.Enumerate(grid, data, camera).MoveNext(), "Minimized viewport emits labels.");
            camera.SetViewport(new(280, 18, 1000, 684));
            camera.SetBounds(GridVisualGeometry.Bounds(grid));
            SetScale(camera, 36);
            Compare(grid, data, camera);
            Require(publication.Skip(ElevationData.HeaderByteCount).SequenceEqual(heights), "Labels changed published heights.");
        }
    }

    private static void SetScale(GridCamera camera, double target)
    {
        var view = camera.Viewport;
        while (Math.Abs(camera.Scale - target) > 1e-8)
            camera.Zoom(Math.Clamp(Math.Log(target / camera.Scale) / Math.Log(1.2), -10, 10), view.X + view.Width / 2, view.Y + view.Height / 2);
    }

    private static void Compare(HexGridData grid, ElevationData data, GridCamera camera)
    {
        var actual = new HashSet<(int Cell, double Left, double Top)>();
        foreach (var label in ElevationCellLabels.Enumerate(grid, data, camera))
        {
            Require(label.Height == data.GetElevation(label.CellId) && ElevationCellLabels.Text(label.Height) == label.Height.ToString(System.Globalization.CultureInfo.InvariantCulture), "Label does not use published byte.");
            Require(label.Left == Math.Round(label.Left) && label.Top == Math.Round(label.Top), "Blurred fractional glyph origin.");
            Require(actual.Add((label.CellId, label.Left, label.Top)), "Duplicate cylindrical label.");
        }
        var expected = new HashSet<(int, double, double)>();
        int pixel = Math.Clamp((int)(camera.Scale / 9), 2, 4);
        var view = camera.Viewport;
        var copies = camera.VisibleCopies(0, GridVisualGeometry.PeriodWidth(grid));
        for (int image = copies.First; image < copies.First + copies.Count; image++)
        for (int cell = 0; cell < grid.CellCount; cell++)
        {
            var center = FlatHexGeometry.Center(grid.GetOffset(cell));
            var screen = camera.ToScreen(center.X + image * camera.HorizontalPeriod, center.Y);
            int width = (data.GetElevation(cell) < 10 ? 5 : 11) * pixel;
            double left = Math.Round(screen.X - width / 2d), top = Math.Round(screen.Y - 7 * pixel / 2d);
            if (left - 1 < view.X + view.Width && left + width + 1 > view.X && top - 1 < view.Y + view.Height && top + 7 * pixel + 1 > view.Y)
                expected.Add((cell, left, top));
        }
        Require(actual.SetEquals(expected), $"Visible labels disagree with exhaustive oracle: {grid.CellCount} {camera.Scale} {actual.Count}/{expected.Count}.");
    }

    // No iterator boxing, per-frame number formatting or viewport-sized/world-sized label arrays.
    internal static void Allocations()
    {
        var grid = new HexGridData(MapSize.Large);
        var request = new GenerationRequest(0, new(WorldType.Pangea, MapSize.Large));
        var land = LandmassData.FromLayerData(LaboratoryLandmassChecks.Fixture(grid), grid);
        var data = ElevationData.FromLayerData(ElevationData.CreateCandidate(request, grid, land,
            Enumerable.Range(0, grid.CellCount).Select(cell => land.IsLand(cell) ? (byte)99 : (byte)0)), request, grid, land);
        var camera = new GridCamera(); camera.SetViewport(new(280, 0, 1000, 720));
        camera.SetBounds(GridVisualGeometry.Bounds(grid), GridVisualGeometry.PeriodWidth(grid)); SetScale(camera, 18.01);
        void Visit()
        {
            foreach (var label in ElevationCellLabels.Enumerate(grid, data, camera))
                checksum += label.CellId + ElevationCellLabels.Text(label.Height).Length + label.Width;
        }
        for (int i = 0; i < 20; i++) Visit();
        long before = GC.GetAllocatedBytesForCurrentThread();
        for (int i = 0; i < 100; i++) Visit();
        Require(GC.GetAllocatedBytesForCurrentThread() == before && checksum != 0, "Label enumeration allocates after warmup.");
        SetScale(camera, 17.99);
        Require(!ElevationCellLabels.Enumerate(grid, data, camera).MoveNext(), "Unreadable zoom emits labels.");
    }

    internal static void Views()
    {
        var session = new LaboratorySession(); session.SetSeedText("0");
        Require(!ElevationCellLabels.IsVisible(session), "Labels available without publication.");
        Require(session.CreateSession(), "Session creation failed.");
        for (int i = 0; i < 4; i++) Require(session.RunNextStage(), "Actual Elevation publication failed.");
        var publication = session.Context!.GetLayerData(GenerationStage.Elevation);
        for (int option = 0; option < LaboratorySession.ViewOptionCount; option++)
        {
            Require(session.SelectViewOption(option), "Published view missing.");
            Require(ElevationCellLabels.IsVisible(session) == (option == LaboratorySession.FinalElevationOption), "Labels leaked into a diagnostic or another layer.");
            Require(ReferenceEquals(publication, session.Context.GetLayerData(GenerationStage.Elevation)), "View switching regenerated data.");
        }
    }
}
