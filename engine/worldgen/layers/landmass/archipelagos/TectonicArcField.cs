// Reconstructs ordered real plate-boundary trajectories and integrates continuous anisotropic arc kernels.
// Every formation signal is sourced by actual convergence; no island seeds, patch growth or separation masks exist.
using Evolve.Engine.WorldGeneration.Layers.Grid;
using Evolve.Engine.WorldGeneration.Layers.Grid.Geometry;
using Evolve.Engine.WorldGeneration.Layers.Tectonics;

namespace Evolve.Engine.WorldGeneration.Layers.Landmass;

internal static class TectonicArcField
{
    internal readonly record struct Vertex(int X, int Y);
    internal sealed record Arc(int[] Edges, Vertex[] Vertices, bool Closed, double ConvergentLength, double MeanConvergence);
    internal sealed record Sample(int ArcId, double S, double X, double Y, double Tx, double Ty, double Width, double Amplitude);
    internal sealed record Formation(double[] Density, int[] ArcIds, double[] Along, double[] Across,
        double[] Widths, double[] TangentX, double[] TangentY, Arc[] Arcs, Sample[] Samples);
    private static readonly int[] CornerX = [2, 1, -1, -2, -1, 1];
    private static readonly int[] CornerY = [0, 1, 1, 0, -1, -1];
    private const double Support = 4;

    // Exact shared polygon corners provide trail vertices. Integer keys remove float/seam ambiguity;
    // their lattice is derived from the accepted unit-radius Grid centers, never a new cell topology.
    internal static Arc[] Trace(HexGridData grid, TectonicData data, ArchipelagosProfile profile)
    {
        var result = new List<Arc>();
        var pairs = Enumerable.Range(0, data.BoundaryCount).GroupBy(index =>
        { var edge = data.GetBoundary(index); return (Math.Min(edge.FirstPlateId, edge.SecondPlateId), Math.Max(edge.FirstPlateId, edge.SecondPlateId)); });
        foreach (var pair in pairs)
        {
            var endpoints = new Dictionary<int, Vertex[]>(); var incident = new Dictionary<Vertex, List<int>>();
            foreach (int index in pair)
            {
                var edge = data.GetBoundary(index);
                var shared = Corners(edge.FirstCellId).Intersect(Corners(edge.SecondCellId)).OrderBy(v => v.X).ThenBy(v => v.Y).ToArray();
                if (shared.Length != 2) throw new InvalidOperationException("Real tectonic neighbors do not share a hex side.");
                endpoints[index] = shared;
                foreach (var vertex in shared) { if (!incident.TryGetValue(vertex, out var list)) incident[vertex] = list = []; list.Add(index); }
            }
            var remaining = pair.ToHashSet();
            var starts = incident.Keys.OrderBy(v => incident[v].Count == 2 ? 1 : 0).ThenBy(v => v.X).ThenBy(v => v.Y).ToArray();
            foreach (var start in starts)
                foreach (int first in incident[start].Order())
                {
                    if (!remaining.Contains(first)) continue;
                    var vertices = new List<Vertex> { start }; var edges = new List<int>(); var current = start; int next = first;
                    while (remaining.Remove(next))
                    {
                        edges.Add(next); var ends = endpoints[next]; current = ends[0] == current ? ends[1] : ends[0]; vertices.Add(current);
                        if (current == start || incident[current].Count != 2) break;
                        next = incident[current].FirstOrDefault(remaining.Contains, -1); if (next < 0) break;
                    }
                    var convergent = edges.Select(data.GetBoundary).Where(edge => Qualifies(edge, profile)).ToArray();
                    if (convergent.Length >= Math.Max(2, Math.Ceiling(grid.Rows * profile.MinimumConvergentLength)))
                        result.Add(new(edges.ToArray(), vertices.ToArray(), current == start, convergent.Length, convergent.Average(edge => (double)edge.Convergence)));
                }
        }
        return result.ToArray();
        Vertex[] Corners(int cell)
        {
            var center = FlatHexGeometry.Center(grid.GetOffset(cell)); int x = (int)Math.Round(2 * center.X), y = (int)Math.Round(2 * center.Y / Math.Sqrt(3));
            return Enumerable.Range(0, 6).Select(corner => new Vertex(Mod(x + CornerX[corner], 3 * grid.Columns), y + CornerY[corner])).ToArray();
        }
    }

    internal static bool Qualifies(TectonicBoundary edge, ArchipelagosProfile profile) =>
        edge.Convergence >= profile.MinimumConvergence && edge.Kind is TectonicInteractionKind.Convergent or TectonicInteractionKind.Mixed;

    // Samples ordered trails as quadrature nodes and combines smooth fields before classifying any cell.
    internal static Formation Build(HexGridData grid, TectonicData data, ArchipelagosProfile profile, ulong seed)
    {
        var available = Trace(grid, data, profile); if (available.Length == 0) throw new InvalidOperationException("No real convergent trajectory supports an archipelago field.");
        double period = FlatHexGeometry.PeriodWidth(grid.Columns); var selected = new List<Arc>();
        while (selected.Count < Math.Min(profile.MaximumArcs, available.Length))
        {
            var next = available.Where(arc => !selected.Contains(arc)).Select(arc =>
            {
                var center = Position(arc.Vertices[arc.Vertices.Length / 2]);
                double separation = selected.Count == 0 ? grid.Rows : selected.Min(old => Distance(center, Position(old.Vertices[old.Vertices.Length / 2]), period));
                double score = profile.ArcSpreadWeight * separation / grid.Rows + profile.ArcLengthWeight * arc.ConvergentLength / available.Max(a => a.ConvergentLength) +
                    profile.ArcIntensityWeight * arc.MeanConvergence / available.Max(a => a.MeanConvergence);
                return (Arc: arc, Score: score);
            }).OrderByDescending(item => item.Score).ThenBy(item => item.Arc.Edges[0]).First().Arc;
            selected.Add(next);
        }
        var samples = new List<Sample>();
        for (int arcId = 0; arcId < selected.Count; arcId++)
        {
            var arc = selected[arcId]; int length = arc.Edges.Length;
            var points = arc.Vertices.Select(Position).ToArray();
            for (int index = 1; index < points.Length; index++) points[index].X = points[index - 1].X + WrapDelta(points[index].X - points[index - 1].X, period);
            int smoothing = Math.Max(1, (int)Math.Round(grid.Rows * profile.ConvergenceSmoothingFraction));
            int tangentWindow = Math.Max(1, (int)Math.Round(grid.Rows * profile.TangentSmoothingFraction));
            int stride = Math.Max(1, (int)Math.Round(grid.Rows * profile.SamplingFraction));
            int frequency = Math.Max(1, (int)Math.Round(length / (grid.Rows * profile.LongitudinalScale)));
            ulong arcSeed = unchecked(seed + (ulong)(arcId + 1) * 0xD6E8FEB86659FD93UL);
            double strongest = Enumerable.Range(0, data.BoundaryCount).Max(i => (double)data.GetBoundary(i).Convergence);
            for (int index = 0; index < length; index += stride)
            {
                double convergence = 0, weight = 0;
                for (int offset = -3 * smoothing; offset <= 3 * smoothing; offset++)
                {
                    int edgeIndex = index + offset; if (!arc.Closed && (edgeIndex < 0 || edgeIndex >= length)) continue;
                    edgeIndex = Mod(edgeIndex, length); double w = Math.Exp(-.5 * offset * offset / (smoothing * (double)smoothing));
                    var edge = data.GetBoundary(arc.Edges[edgeIndex]);
                    convergence += w * (Qualifies(edge, profile) ? 1 - profile.ConvergenceContrast + profile.ConvergenceContrast * edge.Convergence / strongest : 0); weight += w;
                }
                convergence /= weight;
                if (convergence == 0) continue;
                // Closed trails need periodic tangents too; clamping would introduce an artificial join.
                var before = PointAt(index - tangentWindow);
                var after = PointAt(index + 1 + tangentWindow);
                double tx = after.X - before.X, ty = after.Y - before.Y;
                double norm = Math.Sqrt(tx * tx + ty * ty); if (norm < 1e-9) { tx = points[index + 1].X - points[index].X; ty = points[index + 1].Y - points[index].Y; norm = 1; }
                tx /= norm; ty /= norm;
                double along = index + .5;
                double widthNoise = PeriodicTectonicNoise.Sample(along, length * .37, length, length, Math.Max(1, frequency / 2), arcSeed ^ 0x573FUL);
                var local = data.GetBoundary(arc.Edges[index]);
                double bend = 1 - Math.Abs(tx * -local.Normal.Y + ty * local.Normal.X);
                double width = grid.Rows * profile.WidthFraction * (1 + profile.WidthVariation * widthNoise) * (1 + profile.CurvatureWidthWeight * bend);
                double amplitude = convergence;
                // One integral along the ordered arc: overlapping samples are quadrature nodes, not island nuclei.
                double alongSigma = grid.Rows * profile.KernelAlongFraction;
                amplitude *= Math.Min(stride, length - index) / (Math.Sqrt(2 * Math.PI) * alongSigma);
                samples.Add(new(arcId, along, (points[index].X + points[index + 1].X) / 2, (points[index].Y + points[index + 1].Y) / 2, tx, ty, width, amplitude));
            }
            (double X, double Y) PointAt(int index)
            {
                if (!arc.Closed) return points[Math.Clamp(index, 0, length)];
                int wrapped = Mod(index, length), cycles = (index - wrapped) / length;
                return (points[wrapped].X + cycles * (points[length].X - points[0].X), points[wrapped].Y);
            }
        }
        var bins = new Dictionary<(int X, int Y), List<int>>(); double binSize = Math.Max(1, grid.Rows * profile.WidthFraction);
        int columns = (int)Math.Ceiling(period / binSize); binSize = period / columns;
        for (int index = 0; index < samples.Count; index++)
        {
            var sample = samples[index]; double radius = Support * Math.Max(sample.Width, grid.Rows * profile.KernelAlongFraction);
            var memberships = new HashSet<(int, int)>();
            for (int x = (int)Math.Floor((sample.X - radius) / binSize); x <= (int)Math.Floor((sample.X + radius) / binSize); x++)
                for (int y = (int)Math.Floor((sample.Y - radius) / binSize); y <= (int)Math.Floor((sample.Y + radius) / binSize); y++)
                {
                    var key = (Mod(x, columns), y); if (!memberships.Add(key)) continue;
                    if (!bins.TryGetValue(key, out var list)) bins[key] = list = []; list.Add(index);
                }
        }
        var density = new double[grid.CellCount]; var owners = Enumerable.Repeat(-1, grid.CellCount).ToArray();
        var alongs = new double[grid.CellCount]; var across = new double[grid.CellCount]; var widths = new double[grid.CellCount]; var tangentX = new double[grid.CellCount]; var tangentY = new double[grid.CellCount];
        var maxima = ChannelMaxima(grid, data);
        var geometryMass = new double[selected.Count]; var signalMass = new double[selected.Count];
        var sourceMass = new double[selected.Count]; var sourceNode = new int[selected.Count];
        for (int cell = 0; cell < density.Length; cell++)
        {
            var center = FlatHexGeometry.Center(grid.GetOffset(cell)); var deformation = LandmassNoise.ArcDeformation(grid, cell, seed, profile);
            double x = center.X + deformation.X, y = center.Y + deformation.Y; x -= Math.Floor(x / period) * period;
            if (!bins.TryGetValue(((int)Math.Floor(x / binSize) % columns, (int)Math.Floor(y / binSize)), out var near)) continue;
            Array.Clear(geometryMass); Array.Clear(signalMass); Array.Clear(sourceMass); Array.Fill(sourceNode, -1);
            foreach (int index in near)
            {
                var sample = samples[index]; double dx = WrapDelta(x - sample.X, period), dy = y - sample.Y;
                double u = dx * sample.Tx + dy * sample.Ty, v = -dx * sample.Ty + dy * sample.Tx;
                double radius = Math.Sqrt(u * u / Math.Pow(grid.Rows * profile.KernelAlongFraction, 2) + v * v / (sample.Width * sample.Width));
                if (radius >= Support) continue;
                int length = selected[sample.ArcId].Edges.Length;
                ulong arcSeed = unchecked(seed + (ulong)(sample.ArcId + 1) * 0xD6E8FEB86659FD93UL);
                double s = sample.S;
                int broadFrequency = Math.Max(1, (int)Math.Round(length / (grid.Rows * profile.LongitudinalScale)));
                int regionalFrequency = Math.Max(1, (int)Math.Round(length / (grid.Rows * profile.RegionalScale)));
                double broad = PeriodicTectonicNoise.Sample(s, 0, length, length, broadFrequency, arcSeed);
                double regional = PeriodicTectonicNoise.Sample(s, v * profile.TransverseFrequencyRatio, length, length, regionalFrequency, arcSeed ^ 0x83D7UL);
                double signal = profile.FormationBias + profile.LongitudinalContrast * ((1 - profile.RegionalWeight) * broad + profile.RegionalWeight * regional);
                double taper = radius <= Support - 1 ? 1 : Math.Pow(Support - radius, 2) * (3 - 2 * (Support - radius));
                // One shared two-dimensional (along, across) formation field, integrated over the real arc.
                // Smooth natural depressions are evaluated before thresholding; no land is cut afterwards.
                double contribution = sample.Amplitude * Math.Exp(-.5 * radius * radius) * taper;
                geometryMass[sample.ArcId] += contribution; signalMass[sample.ArcId] += contribution * signal;
                if (contribution > sourceMass[sample.ArcId]) { sourceMass[sample.ArcId] = contribution; sourceNode[sample.ArcId] = index; }
            }
            // Integrate signed concentrations/depressions for the WHOLE arc before positive formation.
            // Rectifying every quadrature node separately would turn cancellation into a positive floor.
            double sum = 0, strongestContribution = 0;
            for (int arcId = 0; arcId < selected.Count; arcId++)
            {
                if (geometryMass[arcId] <= 0) continue;
                double mean = signalMass[arcId] / geometryMass[arcId];
                double contribution = geometryMass[arcId] * Math.Pow(Math.Max(0, mean), 2); sum += contribution;
                if (contribution <= strongestContribution) continue;
                strongestContribution = contribution; var sample = samples[sourceNode[arcId]];
                double dx = WrapDelta(x - sample.X, period), dy = y - sample.Y;
                owners[cell] = arcId; alongs[cell] = sample.S + dx * sample.Tx + dy * sample.Ty;
                across[cell] = -dx * sample.Ty + dy * sample.Tx; widths[cell] = sample.Width;
                tangentX[cell] = sample.Tx; tangentY[cell] = sample.Ty;
            }
            var influence = data.GetInfluence(cell); var mantle = data.GetMantle(cell);
            double Norm(double value, double max) => max == 0 ? 0 : value / max;
            double favor = profile.CompressionWeight * Norm(influence.Compression, maxima[0]) - profile.ExtensionWeight * Norm(influence.Extension, maxima[1]) +
                profile.ShearWeight * Norm(influence.Shear, maxima[2]) + profile.PotentialWeight * Norm(mantle.Potential, maxima[3]) +
                profile.FlowWeight * Norm(mantle.Magnitude, maxima[4]) + profile.VerticalWeight * Norm(mantle.SignedVertical, maxima[5]);
            var motion = data.GetMotion(data.GetPlateId(cell)).Velocity;
            favor += profile.MotionWeight * Norm(motion.X * tangentX[cell] + motion.Y * tangentY[cell], maxima[6]);
            // A common smooth coastal depression remains a field operation before thresholding.
            // Sharing it across overlapping arcs prevents one arc from filling every other arc's strait.
            double coast = Math.Pow(Math.Max(0, profile.CoastBias + profile.CoastWeight * deformation.Coast), 2);
            density[cell] = sum * Math.Exp(favor) * coast;
            if (!double.IsFinite(density[cell])) throw new InvalidOperationException("Nonfinite continuous arc formation field.");
        }
        return new(density, owners, alongs, across, widths, tangentX, tangentY, selected.ToArray(), samples.ToArray());
    }

    // Normalize unlike physical channels independently; a missing zero channel contributes no bias.
    private static double[] ChannelMaxima(HexGridData grid, TectonicData data)
    {
        var result = new double[7];
        for (int cell = 0; cell < grid.CellCount; cell++)
        {
            var influence = data.GetInfluence(cell); var mantle = data.GetMantle(cell);
            result[0] = Math.Max(result[0], influence.Compression);
            result[1] = Math.Max(result[1], influence.Extension);
            result[2] = Math.Max(result[2], influence.Shear);
            result[3] = Math.Max(result[3], Math.Abs(mantle.Potential));
            result[4] = Math.Max(result[4], mantle.Magnitude);
            result[5] = Math.Max(result[5], Math.Abs(mantle.SignedVertical));
            var velocity = data.GetMotion(data.GetPlateId(cell)).Velocity;
            result[6] = Math.Max(result[6], Math.Sqrt(velocity.X * velocity.X + velocity.Y * velocity.Y));
        }
        return result;
    }
    private static (double X, double Y) Position(Vertex v) => (v.X / 2d, v.Y * Math.Sqrt(3) / 2);
    private static int Mod(int value, int period) => (value % period + period) % period;
    private static double WrapDelta(double value, double period) => value - Math.Round(value / period) * period;
    private static double Distance((double X, double Y) a, (double X, double Y) b, double period) => Math.Sqrt(Math.Pow(WrapDelta(a.X - b.X, period), 2) + Math.Pow(a.Y - b.Y, 2));
}
