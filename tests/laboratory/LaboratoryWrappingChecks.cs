// Verifies cylindrical presentation, canonical picking and navigation using the real Laboratory models.
// Exercises production geometry and immutable publications without loading OpenGL or duplicating world data.
using Evolve.Game;
using Evolve.Definitions.WorldGeneration;
using Evolve.Engine.WorldGeneration;
using Evolve.Engine.WorldGeneration.Layers.Grid;
using Evolve.Engine.WorldGeneration.Layers.Grid.Geometry;

internal static class LaboratoryWrappingChecks
{
    private static void Require(bool condition, string message)
    { if (!condition) throw new InvalidOperationException(message); }

    private static bool Equivalent(double a, double b, double period, double tolerance = 1e-8) =>
        Math.Abs(Math.IEEERemainder(a - b, period)) < tolerance;

    private static GridCamera Camera(HexGridData grid, LaboratoryBounds? viewport = null)
    {
        var camera = new GridCamera();
        camera.SetViewport(viewport ?? new LaboratoryLayout(1280, 720).Viewport);
        camera.SetBounds(GridVisualGeometry.Bounds(grid), GridVisualGeometry.PeriodWidth(grid));
        return camera;
    }

    internal static void PeriodsAndInstances()
    {
        foreach (var size in Enum.GetValues<MapSize>())
        foreach (double dpi in new[] { 1d, 1.25d, 2d })
        {
            var grid = new HexGridData(size); var bounds = GridVisualGeometry.Bounds(grid);
            double period = FlatHexGeometry.PeriodWidth(grid.Columns);
            Require(GridVisualGeometry.PeriodWidth(grid) == period && Math.Abs(bounds.Width - period - .5) < 1e-5,
                "Cylinder period was confused with the polygon bounding box.");
            var viewport = new LaboratoryLayout((int)(1280 * dpi), (int)(720 * dpi), 0, dpi).Viewport;
            var camera = Camera(grid, viewport);
            foreach (double wheel in new[] { 0d, -1000d, -1000d, -1000d, -1000d, -1000d, -1000d, 1000d, 1000d, 1000d, 1000d, 1000d, 1000d })
            {
                camera.Zoom(wheel, viewport.X + viewport.Width / 2, viewport.Y + viewport.Height / 2);
                double minimum = bounds.X - 17, maximum = bounds.X + bounds.Width + 23;
                var copies = camera.VisibleCopies(minimum, maximum);
                double left = camera.ToWorld(viewport.X, viewport.Y).X;
                double right = camera.ToWorld(viewport.X + viewport.Width, viewport.Y).X;
                for (int image = copies.First - 2; image <= copies.First + copies.Count + 1; image++)
                {
                    bool intersects = maximum + image * period >= left && minimum + image * period <= right;
                    Require(intersects == (image >= copies.First && image < copies.First + copies.Count),
                        "Visible instances omit a footprint or retain a wholly invisible image.");
                }
                for (int sample = 0; sample <= 100; sample++)
                {
                    double x = left + (right - left) * sample / 100;
                    Require(Enumerable.Range(copies.First, copies.Count).Any(image =>
                        x >= bounds.X + image * period && x <= bounds.X + bounds.Width + image * period),
                        "Visible horizontal extent contains an empty image gap.");
                }
                if (camera.Scale == .01) Require(copies.Count > 10, "Minimum zoom did not expose multiple repetitions.");
            }
            camera.SetViewport(new(viewport.X, viewport.Y, 0, 0));
            Require(camera.VisibleCopies(0, period).Count == 0, "Minimized viewport retained visible instances.");
        }
    }

    internal static void Navigation()
    {
        foreach (var size in Enum.GetValues<MapSize>())
        {
            var grid = new HexGridData(size); var camera = Camera(grid); double period = camera.HorizontalPeriod;
            var view = camera.Viewport; double x = view.X + view.Width * .91, y = view.Y + view.Height / 2;
            for (int step = 0; step < 300; step++)
            {
                double dx = (step % 2 == 0 ? -1 : 1) * period * camera.Scale * 1.037;
                double before = camera.CenterX;
                camera.Pan(dx, 0);
                Require(Equivalent(camera.CenterX, before - dx / camera.Scale, period) &&
                    camera.CenterX >= 0 && camera.CenterX < period, "Periodic pan jumped or accumulated a large origin.");
                var anchor = camera.ToWorld(x, y);
                camera.Zoom(step % 2 == 0 ? 2 : -2, x, y);
                var after = camera.ToWorld(x, y);
                Require(Equivalent(after.X, anchor.X, period) && Math.Abs(after.Y - anchor.Y) < 1e-8,
                    "Zoom lost its cursor anchor across normalization.");
            }
            double originalX = camera.CenterX, originalY = camera.CenterY;
            foreach (double turns in new[] { -1d, 1d, -1000000d, 1000000d })
            {
                double pixels = period * camera.Scale * turns;
                camera.Pan(pixels, 0);
                Require(Equivalent(camera.CenterX, originalX, period, 1e-6), "Complete turns changed cylindrical position.");
            }
            camera.Pan(1e300, 17);
            Require(double.IsFinite(camera.CenterX) && camera.CenterX >= 0 && camera.CenterX < period &&
                Math.Abs(camera.CenterY - (originalY - 17 / camera.Scale)) < 1e-8, "Long pan corrupted X or changed existing Y navigation.");
            var saved = (camera.CenterX, camera.CenterY, camera.Scale);
            camera.SetViewport(new LaboratoryLayout(1920, 1080, 0, 2).Viewport);
            Require(saved == (camera.CenterX, camera.CenterY, camera.Scale), "DPI/resize reset normalized navigation.");
            for (int zoom = 0; zoom < 20; zoom++) camera.Zoom(-10, x, y);
            Require(camera.Scale == .01, "Minimum zoom changed.");
            for (int zoom = 0; zoom < 20; zoom++) camera.Zoom(10, x, y);
            Require(camera.Scale == 500, "Maximum zoom changed.");
        }
    }

    internal static void Picking()
    {
        foreach (var size in Enum.GetValues<MapSize>())
        {
            var grid = new HexGridData(size); double period = GridVisualGeometry.PeriodWidth(grid);
            int[] cells = [0, grid.Columns - 1, grid.CellCount / 2, grid.CellCount / 2 + grid.Columns - 1,
                grid.CellCount - grid.Columns, grid.CellCount - 1, grid.GetCellId(new(grid.Columns / 3, grid.Rows / 3))];
            foreach (int cell in cells)
            {
                var center = FlatHexGeometry.Center(grid.GetOffset(cell));
                foreach (int image in new[] { -1000000, -3, -1, 0, 1, 3, 1000000 })
                {
                    Require(GridVisualGeometry.Pick(grid, center.X + image * period, center.Y) == cell,
                        "Periodic image selected a noncanonical CellId.");
                    for (int edge = 0; edge < 6; edge++)
                    {
                        var midpoint = (GridVisualGeometry.Corner(edge) + GridVisualGeometry.Corner((edge + 1) % 6)) * .499f;
                        Require(GridVisualGeometry.Pick(grid, center.X + image * period + midpoint.X, center.Y + midpoint.Y) == cell,
                            "Picking failed near a translated edge, seam or pole.");
                    }
                }
            }
            var bounds = GridVisualGeometry.Bounds(grid);
            Require(GridVisualGeometry.Pick(grid, -100 * period, bounds.Y - 1) is null &&
                GridVisualGeometry.Pick(grid, 100 * period, bounds.Y + bounds.Height + 1) is null &&
                GridVisualGeometry.Pick(grid, double.NaN, 0) is null && GridVisualGeometry.Pick(grid, double.PositiveInfinity, 0) is null,
                "Polar/nonfinite input acquired a periodic cell.");
            var camera = Camera(grid);
            foreach (double dpi in new[] { 1d, 1.25d, 2d })
            {
                camera.SetViewport(new LaboratoryLayout((int)(1280 * dpi), (int)(720 * dpi), 0, dpi).Viewport);
                camera.Pan(739 * dpi, 0);
                var center = FlatHexGeometry.Center(grid.GetOffset(cells[2]));
                var screen = camera.ToScreen(center.X + period, center.Y);
                var physical = LaboratoryLayout.ToFramebuffer(screen.X / dpi, screen.Y / dpi, 1280, 720, (int)(1280 * dpi), (int)(720 * dpi));
                var world = camera.ToWorld(physical.X, physical.Y);
                Require(GridVisualGeometry.Pick(grid, world.X, world.Y) == cells[2], "DPI picking disagrees with repeated rendering.");
            }
        }
    }

    internal static void Boundaries()
    {
        foreach (var size in Enum.GetValues<MapSize>())
        {
            var session = new LaboratorySession(); session.SetSize(size);
            Require(session.CreateSession() && session.RunNextStage() && session.RunNextStage(), "Real prerequisites failed.");
            var grid = session.Grid!; var tectonics = session.Tectonics!;
            var mesh = TectonicVisualGeometry.Build(grid, tectonics); double period = GridVisualGeometry.PeriodWidth(grid);
            Require(mesh.Boundaries.Length == tectonics.BoundaryCount * 4, "Logical seam boundaries are duplicated.");
            var unique = new HashSet<(long, long, long, long)>(); int seams = 0;
            for (int index = 0; index < tectonics.BoundaryCount; index++)
            {
                var boundary = tectonics.GetBoundary(index);
                var first = FlatHexGeometry.Center(grid.GetOffset(boundary.FirstCellId));
                var second = FlatHexGeometry.Center(grid.GetOffset(boundary.SecondCellId));
                if (Math.Abs(first.X - second.X) > period / 2) seams++;
                double ax = mesh.Boundaries[index * 4], ay = mesh.Boundaries[index * 4 + 1];
                double bx = mesh.Boundaries[index * 4 + 2], by = mesh.Boundaries[index * 4 + 3];
                foreach (var center in new[] { first, second })
                foreach (var end in new[] { (ax, ay), (bx, by) })
                {
                    double dx = Math.IEEERemainder(end.Item1 - center.X, period), dy = end.Item2 - center.Y;
                    Require(Math.Abs(dx * dx + dy * dy - 1) < .0002, "Boundary is not shared by both periodic cell polygons.");
                }
                var a = ((long)Math.Round(GridVisualGeometry.NormalizeX(ax, period) * 10000), (long)Math.Round(ay * 10000));
                var b = ((long)Math.Round(GridVisualGeometry.NormalizeX(bx, period) * 10000), (long)Math.Round(by * 10000));
                if (a.CompareTo(b) > 0) (a, b) = (b, a);
                Require(unique.Add((a.Item1, a.Item2, b.Item1, b.Item2)), "Two stored boundaries describe the same periodic edge.");
            }
            Require(seams > 0, "Declared real fixture did not exercise seam boundaries.");
        }
    }

    internal static void Views()
    {
        foreach (var size in Enum.GetValues<MapSize>())
        {
            var session = new LaboratorySession(); session.SetSize(size);
            Require(session.CreateSession() && session.RunNextStage() && session.RunNextStage() && session.RunNextStage() && session.RunNextStage(), "Real world failed.");
            var context = session.Context!; var grid = session.Grid!; var camera = Camera(grid);
            var publications = Enum.GetValues<GenerationStage>().Select(context.GetLayerData).ToArray();
            int cell = grid.CellCount / 2; var center = FlatHexGeometry.Center(grid.GetOffset(cell));
            session.Select(cell);
            for (int view = 0; view < LaboratorySession.ViewOptionCount; view++)
            {
                var saved = (camera.CenterX, camera.CenterY, camera.Scale);
                Require(session.SelectViewOption(view), "Existing view became unavailable.");
                string information = session.DescribeSelection();
                foreach (int image in new[] { -3, 0, 3 })
                {
                    session.Select(GridVisualGeometry.Pick(grid, center.X + image * camera.HorizontalPeriod, center.Y));
                    Require(session.SelectedCell == cell && session.DescribeSelection() == information, "Repeated selection changed inspection data.");
                }
                Require(saved == (camera.CenterX, camera.CenterY, camera.Scale), "View selection changed cylindrical navigation.");
                foreach (var stage in Enum.GetValues<GenerationStage>())
                    Require(ReferenceEquals(publications[(int)stage], context.GetLayerData(stage)), "Navigation regenerated/replaced a publication.");
            }
        }
    }

    // Separates both conditions under repeatable load while logging outside strict measured intervals.
    internal static void DiagnosticRepetitions()
    {
        int failedMeasurements = 0;
        Console.WriteLine($"CAMERA ENV configuration={System.Reflection.CustomAttributeExtensions.GetCustomAttribute<System.Reflection.AssemblyConfigurationAttribute>(System.Reflection.Assembly.GetExecutingAssembly())?.Configuration} runtime={System.Runtime.InteropServices.RuntimeInformation.FrameworkDescription} os={System.Runtime.InteropServices.RuntimeInformation.OSDescription} arch={System.Runtime.InteropServices.RuntimeInformation.ProcessArchitecture} cpu={Environment.ProcessorCount} sdk=recorded-in-dotnet-environment.txt");
        foreach (bool loaded in new[] { false, true })
        {
            using var cancellation = new CancellationTokenSource();
            Task[] workers = loaded ? Enumerable.Range(0, Math.Max(1, Environment.ProcessorCount / 2)).Select(worker => Task.Run(() =>
            {
                double accumulator = worker + 1;
                while (!cancellation.IsCancellationRequested)
                    for (int i = 0; i < 10000; i++) accumulator = Math.Sqrt(accumulator + i + 1);
                GC.KeepAlive(accumulator);
            })).ToArray() : [];
            try
            {
                foreach (var size in Enum.GetValues<MapSize>())
                foreach (string operation in new[] { "Pan", "VisibleCopies", "Combined" })
                for (int repetition = 0; repetition < 12; repetition++)
                {
                    var grid = new HexGridData(size);
                    var camera = Camera(grid);
                    var bounds = GridVisualGeometry.Bounds(grid);
                    for (int warm = 0; warm < 100000; warm++)
                    {
                        camera.Pan(camera.HorizontalPeriod * camera.Scale + 31, 0);
                        _ = camera.VisibleCopies(bounds.X, bounds.X + bounds.Width);
                    }
                    long before = GC.GetAllocatedBytesForCurrentThread();
                    for (int turn = 0; turn < 100000; turn++)
                    {
                        if (operation != "VisibleCopies") camera.Pan(camera.HorizontalPeriod * camera.Scale + 31, 0);
                        if (operation != "Pan") _ = camera.VisibleCopies(bounds.X, bounds.X + bounds.Width);
                    }
                    long bytes = GC.GetAllocatedBytesForCurrentThread() - before;
                    double center = camera.CenterX, period = camera.HorizontalPeriod;
                    bool allocationPassed = bytes == 0, originPassed = center >= 0 && center < period;
                    if (!allocationPassed || !originPassed) failedMeasurements++;
                    Console.WriteLine(FormattableString.Invariant($"CAMERA loaded={loaded} size={size} operation={operation} repetition={repetition} turns=100000 bytes={bytes} center={center:G17} period={period:G17} allocations={allocationPassed} origin={originPassed}"));
                }
            }
            finally { cancellation.Cancel(); Task.WaitAll(workers); }
        }
        Require(failedMeasurements == 0, "Camera diagnostic assertions failed; inspect all raw rows.");
        Allocations();
    }

    internal static void Allocations()
    {
        foreach (var size in Enum.GetValues<MapSize>())
        {
            var grid = new HexGridData(size); var camera = Camera(grid); var bounds = GridVisualGeometry.Bounds(grid);
            for (int warmup = 0; warmup < 1000; warmup++) camera.Pan(31, 0);
            long allocated = GC.GetAllocatedBytesForCurrentThread();
            for (int turn = 0; turn < 100000; turn++)
            {
                camera.Pan(camera.HorizontalPeriod * camera.Scale + 31, 0);
                _ = camera.VisibleCopies(bounds.X, bounds.X + bounds.Width);
            }
            allocated = GC.GetAllocatedBytesForCurrentThread() - allocated;
            double capturedCenter = camera.CenterX, capturedPeriod = camera.HorizontalPeriod;
            bool allocationPassed = allocated == 0;
            bool originPassed = capturedCenter >= 0 && capturedCenter < capturedPeriod;
            Console.WriteLine(FormattableString.Invariant($"CAMERA ORIGINAL size={size} allocated={allocated} center={capturedCenter:G17} period={capturedPeriod:G17} allocations={allocationPassed} origin={originPassed} runtime={Environment.Version}"));
            Require(allocationPassed && originPassed,
                "Camera turns allocate persistent history or lose their bounded origin.");
            Console.WriteLine($"LAB-WRAP-01 {size}: 100000 turns; {allocated} managed bytes allocated by Pan/VisibleCopies.");
        }
    }
}
