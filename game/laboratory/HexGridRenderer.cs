// Owns shared Grid/tectonic meshes, field/Elevation colors, selection overlays and published cell labels.
// Repeats the same GPU buffers with cylindrical instances; camera navigation never rebuilds world meshes.
using Evolve.Engine.WorldGeneration.Layers.Grid;
using Evolve.Engine.WorldGeneration;
using Evolve.Engine.WorldGeneration.Layers.Tectonics;
using Evolve.Engine.WorldGeneration.Layers.Landmass;
using OpenTK.Graphics.OpenGL4;
using OpenTK.Mathematics;

namespace Evolve.Game;

internal sealed class HexGridRenderer : IDisposable
{
    private int vertexArray, vertexBuffer, overlayArray, overlayBuffer;
    private int vertexCount, overlayCount;
    private int fillArray, fillBuffer, boundaryArray, boundaryBuffer, arrowArray, arrowBuffer;
    private int boundaryCount, arrowCount;
    private int colorBuffer, boundaryColorBuffer;
    private Evolve.Engine.WorldGeneration.Layers.Elevation.TectonicReliefDiagnostics? coloredRelief;
    private TectonicReliefView? coloredReliefView;
    private Evolve.Engine.WorldGeneration.Layers.Elevation.ElevationData? coloredElevation;
    private TectonicView? coloredView;
    private LandmassData? coloredLandmass;
    private LandmassView? coloredLandmassView;
    private Evolve.Engine.WorldGeneration.Layers.Elevation.ContinentalBaseDiagnostics? coloredBase;
    private float[] plateArrows = [];
    private int[] starts = [], counts = [];
    private TectonicData? tectonics;
    private HexGridData? grid;
    private int? selection;
    private LaboratoryBounds gridBounds;
    private double arrowMinimumX = double.PositiveInfinity, arrowMaximumX = double.NegativeInfinity;

    public HexGridRenderer()
    {
        try
        {
            CreateBuffer(out vertexArray, out vertexBuffer);
            CreateBuffer(out overlayArray, out overlayBuffer);
            CreateBuffer(out fillArray, out fillBuffer);
            CreateBuffer(out boundaryArray, out boundaryBuffer);
            CreateBuffer(out arrowArray, out arrowBuffer);
            boundaryColorBuffer = GL.GenBuffer();
            GL.BindVertexArray(boundaryArray);
            GL.BindBuffer(BufferTarget.ArrayBuffer, boundaryColorBuffer);
            GL.VertexAttribPointer(1, 4, VertexAttribPointerType.UnsignedByte, true, sizeof(uint), 0);
            colorBuffer = GL.GenBuffer();
            GL.BindVertexArray(fillArray);
            GL.BindBuffer(BufferTarget.ArrayBuffer, colorBuffer);
            GL.VertexAttribPointer(1, 4, VertexAttribPointerType.UnsignedByte, true, sizeof(uint), 0);
        }
        catch { Dispose(); throw; }
    }

    private static void CreateBuffer(out int array, out int buffer)
    {
        array = GL.GenVertexArray();
        buffer = GL.GenBuffer();
        GL.BindVertexArray(array);
        GL.BindBuffer(BufferTarget.ArrayBuffer, buffer);
        GL.VertexAttribPointer(0, 2, VertexAttribPointerType.Float, false, 2 * sizeof(float), 0);
        GL.EnableVertexAttribArray(0);
        GL.DisableVertexAttribArray(1);
    }

    public void Synchronize(LaboratorySession session)
    {
        session.RefreshPublishedData();
        if (!ReferenceEquals(tectonics, session.Tectonics))
        {
            tectonics = session.Tectonics;
            boundaryCount = arrowCount = 0;
            arrowMinimumX = double.PositiveInfinity; arrowMaximumX = double.NegativeInfinity;
            starts = counts = [];
            coloredView = null; plateArrows = [];
            coloredLandmass = null; coloredLandmassView = null;
            if (tectonics is not null && session.Grid is { } publishedGrid)
            {
                var mesh = TectonicVisualGeometry.Build(publishedGrid, tectonics);
                Upload(fillBuffer, mesh.Positions);
                Upload(boundaryBuffer, mesh.Boundaries);
                uint[] boundaryColors = TectonicReliefDisplay.BoundaryColors(tectonics);
                GL.BindBuffer(BufferTarget.ArrayBuffer, boundaryColorBuffer);
                GL.BufferData(BufferTarget.ArrayBuffer, boundaryColors.Length * sizeof(uint), boundaryColors, BufferUsageHint.StaticDraw);
                UploadArrows(mesh.Arrows);
                plateArrows = mesh.Arrows;
                starts = mesh.Starts; counts = mesh.Counts;
                boundaryCount = mesh.Boundaries.Length / 2; arrowCount = mesh.Arrows.Length / 2;
            }
        }
        if (!session.ShowingContinentalBase && !session.ShowingRelief && session.SelectedView != GenerationStage.Landmasses && tectonics is not null && session.Display is { } display && session.Grid is { } map && coloredView != session.TectonicView)
        {
            coloredBase = null; coloredRelief = null;
            coloredLandmassView = null;
            coloredView = session.TectonicView;
            if (coloredView != TectonicView.Plates)
            {
                uint[] colors = TectonicFieldGeometry.Colors(display, coloredView.Value, starts);
                GL.BindBuffer(BufferTarget.ArrayBuffer, colorBuffer);
                GL.BufferData(BufferTarget.ArrayBuffer, colors.Length * sizeof(uint), colors, BufferUsageHint.DynamicDraw);
            }
            float[] arrows = coloredView == TectonicView.Plates ? plateArrows :
                coloredView is TectonicView.Motion or TectonicView.MantleFlow ? TectonicFieldGeometry.Arrows(map, display, coloredView.Value) : [];
            UploadArrows(arrows);
        }
        if (session.Landmass is null) { coloredLandmass = null; coloredLandmassView = null; }
        if (!session.ShowingContinentalBase && !session.ShowingRelief && session.SelectedView == GenerationStage.Landmasses && session.Landmass is { } landmass && tectonics is not null &&
            (!ReferenceEquals(coloredLandmass, landmass) || coloredLandmassView != session.LandmassView))
        {
            // Recolor the existing grouped mesh; no additional position or GPU buffer is created.
            uint[] colors = LandmassVisualGeometry.Colors(landmass, session.LandmassView, tectonics, starts);
            GL.BindBuffer(BufferTarget.ArrayBuffer, colorBuffer);
            GL.BufferData(BufferTarget.ArrayBuffer, colors.Length * sizeof(uint), colors, BufferUsageHint.DynamicDraw);
            coloredBase = null; coloredRelief = null;
            coloredLandmass = landmass; coloredLandmassView = session.LandmassView; coloredView = null;
        }
        if (session.ContinentalBase is null) { coloredBase = null; coloredRelief = null; }
        if (session.ShowingContinentalBase && session.ContinentalBase is { } diagnostic && tectonics is not null &&
            !ReferenceEquals(coloredBase, diagnostic))
        {
            uint[] colors = ContinentalBaseDisplay.Colors(diagnostic, ContinentalBaseView.Base, tectonics, starts);
            GL.BindBuffer(BufferTarget.ArrayBuffer, colorBuffer);
            GL.BufferData(BufferTarget.ArrayBuffer, colors.Length * sizeof(uint), colors, BufferUsageHint.DynamicDraw);
            coloredBase = diagnostic; coloredRelief = null;
            coloredView = null; coloredLandmassView = null;
        }
        if (session.Elevation is null) coloredElevation = null;
        if (session.Relief is null) { coloredRelief = null; coloredElevation = null; }
        if (session.ShowingRelief && session.Relief is { } relief && tectonics is not null &&
            (!ReferenceEquals(coloredRelief, relief) || coloredReliefView != session.ReliefView || (session.ReliefView == TectonicReliefView.Elevation && !ReferenceEquals(coloredElevation,session.Elevation))))
        {
            uint[] colors = TectonicReliefDisplay.Colors(relief, session.ReliefView, tectonics, starts, session.Terrain, session.Elevation);
            GL.BindBuffer(BufferTarget.ArrayBuffer, colorBuffer);
            GL.BufferData(BufferTarget.ArrayBuffer, colors.Length * sizeof(uint), colors, BufferUsageHint.DynamicDraw);
            coloredRelief = relief; coloredReliefView = session.ReliefView; coloredElevation=session.Elevation;
            coloredBase = null; coloredView = null; coloredLandmassView = null;
        }
        if (!ReferenceEquals(grid, session.Grid))
        {
            grid = session.Grid;
            selection = null;
            overlayCount = 0;
            vertexCount = 0;
            if (grid is not null)
            {
                gridBounds = GridVisualGeometry.Bounds(grid);
                var lines = GridVisualGeometry.BuildLines(grid);
                GL.BindBuffer(BufferTarget.ArrayBuffer, vertexBuffer);
                GL.BufferData(BufferTarget.ArrayBuffer, lines.Length * sizeof(float), lines, BufferUsageHint.StaticDraw);
                vertexCount = lines.Length / 2;
            }
        }
        if (grid is not null && selection != session.SelectedCell)
        {
            selection = session.SelectedCell;
            var lines = selection is int id
                ? GridVisualGeometry.BuildLines(grid, new[] { id }.Concat(grid.GetNeighbors(id))) : [];
            GL.BindBuffer(BufferTarget.ArrayBuffer, overlayBuffer);
            GL.BufferData(BufferTarget.ArrayBuffer, lines.Length * sizeof(float), lines, BufferUsageHint.DynamicDraw);
            overlayCount = lines.Length / 2;
        }
    }

    public void Draw(PixelMenuRenderer renderer, GridCamera camera, int width, int height, LaboratorySession session)
    {
        if (vertexCount == 0) return;
        var view = camera.Viewport;
        bool tectonicView = !session.ShowingContinentalBase && !session.ShowingRelief && session.SelectedView == GenerationStage.Tectonics && tectonics is not null;
        bool landmassView = session.ShowingRelief || session.ShowingContinentalBase || session.SelectedView == GenerationStage.Landmasses && session.Landmass is not null;
        bool motionVisible = tectonicView && session.ShowMotion && arrowCount > 0;
        var copies = camera.VisibleCopies(motionVisible ? Math.Min(gridBounds.X, arrowMinimumX) : gridBounds.X,
            motionVisible ? Math.Max(gridBounds.X + gridBounds.Width, arrowMaximumX) : gridBounds.X + gridBounds.Width);
        if (copies.Count == 0) return;
        renderer.UseWorldView(width, height, camera, copies.First * camera.HorizontalPeriod);
        GL.Enable(EnableCap.ScissorTest);
        try
        {
            GL.Scissor((int)view.X, (int)(height - view.Y - view.Height), (int)view.Width, (int)view.Height);
            GL.LineWidth(1);
            if (tectonicView || landmassView)
            {
                GL.BindVertexArray(fillArray);
                if (landmassView || session.TectonicView != TectonicView.Plates)
                {
                    GL.EnableVertexAttribArray(1);
                    GL.DrawArraysInstanced(PrimitiveType.Triangles, 0, counts.Sum(), copies.Count);
                }
                else
                {
                    GL.DisableVertexAttribArray(1);
                    for (byte plate = 0; plate < 14; plate++)
                    {
                        var color = TectonicVisualGeometry.Color(plate);
                        Tint(new Color4(color.X, color.Y, color.Z, 1));
                        GL.DrawArraysInstanced(PrimitiveType.Triangles, starts[plate], counts[plate], copies.Count);
                    }
                }
            }
            // Each pass draws all visible images before the next pass, so neighboring fills cannot
            // erase protruding glyphs or selection. Instance translations allocate no geometry or IDs.
            DrawLines(vertexArray, vertexCount, landmassView ? new Color4(.10f,.14f,.19f,1) : tectonicView
                ? session.TectonicView == TectonicView.Plates ? new Color4(.20f, .25f, .29f, 1) : new Color4(.10f,.14f,.19f,1)
                : new Color4(0.38f, 0.47f, 0.51f, 1), copies.Count);
            if (tectonicView)
            {
                if (session.ShowBoundaries) DrawLines(boundaryArray, boundaryCount, new Color4(.09f,.12f,.17f,1), copies.Count);
                if (session.ShowMotion) DrawLines(arrowArray, arrowCount, new Color4(1f,1f,1f,1), copies.Count);
            }
            if (session.ShowingRelief && session.ReliefView == TectonicReliefView.Alignment)
            {
                GL.BindVertexArray(boundaryArray); GL.EnableVertexAttribArray(1);
                GL.DrawArraysInstanced(PrimitiveType.Lines, 0, boundaryCount, copies.Count);
                GL.DisableVertexAttribArray(1);
            }
            if (overlayCount > 0)
            {
                GL.BindVertexArray(overlayArray);
                Tint(new Color4(0.35f, 0.8f, 1f, 1));
                GL.DrawArraysInstanced(PrimitiveType.Lines, 12, overlayCount - 12, copies.Count);
                Tint(new Color4(1f, 0.82f, 0.25f, 1));
                GL.DrawArraysInstanced(PrimitiveType.Lines, 0, 12, copies.Count);
            }
            DrawElevationLabels(renderer, camera, width, height, session);
        }
        finally { GL.Disable(EnableCap.ScissorTest); }
    }

    // Share the existing bitmap renderer and a bounded batch instead of retaining per-world text meshes.
    // Labels stay inside the map scissor and leave hex edges/selection outlines unobstructed.
    private static void DrawElevationLabels(PixelMenuRenderer renderer, GridCamera camera, int width, int height, LaboratorySession session)
    {
        if (!ElevationCellLabels.IsVisible(session) || session.Grid is null || camera.Scale < ElevationCellLabels.MinimumScale) return;
        int batch = 0;
        foreach (var label in ElevationCellLabels.Enumerate(session.Grid, session.Elevation!, camera))
        {
            if (batch == 0) renderer.Begin(width, height);
            renderer.Rectangle((float)label.Left - 1, (float)label.Top - 1, label.Width + 2, label.HeightPixels + 2,
                new Color4(.025f, .045f, .065f, .80f));
            renderer.CenteredText(ElevationCellLabels.Text(label.Height), (float)(label.Left + label.Width / 2d),
                (float)label.Top, label.Pixel, new Color4(1f, 1f, 1f, 1f));
            if (++batch == 256) { renderer.End(); batch = 0; }
        }
        if (batch != 0) renderer.End();
    }

    private static void Tint(Color4 color) => GL.VertexAttrib4(1, color.R, color.G, color.B, color.A);

    private static void Upload(int buffer, float[] data)
    {
        GL.BindBuffer(BufferTarget.ArrayBuffer, buffer);
        GL.BufferData(BufferTarget.ArrayBuffer, data.Length * sizeof(float), data, BufferUsageHint.StaticDraw);
    }
    private static void DrawLines(int array, int count, Color4 color, int copies)
    {
        GL.BindVertexArray(array); Tint(color);
        GL.DrawArraysInstanced(PrimitiveType.Lines, 0, count, copies);
    }

    // Track only the current glyph footprint, including arrows crossing the canonical strip edge.
    // Visible-instance culling must include those ends without retaining a second arrow array.
    private void UploadArrows(float[] data)
    {
        Upload(arrowBuffer, data); arrowCount = data.Length / 2;
        arrowMinimumX = double.PositiveInfinity; arrowMaximumX = double.NegativeInfinity;
        for (int index = 0; index < data.Length; index += 2)
        {
            arrowMinimumX = Math.Min(arrowMinimumX, data[index]);
            arrowMaximumX = Math.Max(arrowMaximumX, data[index]);
        }
    }

    // The owning EvolveWindow disposes these buffers before releasing its graphics context.
    public void Dispose()
    {
        if (vertexBuffer != 0) GL.DeleteBuffer(vertexBuffer);
        if (overlayBuffer != 0) GL.DeleteBuffer(overlayBuffer);
        if (vertexArray != 0) GL.DeleteVertexArray(vertexArray);
        if (overlayArray != 0) GL.DeleteVertexArray(overlayArray);
        if (fillBuffer != 0) GL.DeleteBuffer(fillBuffer);
        if (boundaryBuffer != 0) GL.DeleteBuffer(boundaryBuffer);
        if (arrowBuffer != 0) GL.DeleteBuffer(arrowBuffer);
        if (colorBuffer != 0) GL.DeleteBuffer(colorBuffer);
        if (boundaryColorBuffer != 0) GL.DeleteBuffer(boundaryColorBuffer);
        if (fillArray != 0) GL.DeleteVertexArray(fillArray);
        if (boundaryArray != 0) GL.DeleteVertexArray(boundaryArray);
        if (arrowArray != 0) GL.DeleteVertexArray(arrowArray);
        fillBuffer = boundaryBuffer = arrowBuffer = fillArray = boundaryArray = arrowArray = 0;
        colorBuffer = boundaryColorBuffer = 0;
        vertexBuffer = overlayBuffer = vertexArray = overlayArray = 0;
    }
}
