// Projects published Elevation and its existing diagnostics into a readable, presentation-only cell summary.
// Caches technical text wrapping without changing generation, quantization or the map's cell labels.
using System.Globalization;

namespace Evolve.Game;

internal sealed class ElevationCellInspection
{
    public const int CollapsedHeight = LaboratoryLayout.ElevationInformationHeight;
    public const int TechnicalLineHeight = LaboratoryLayout.TechnicalLineHeight;
    internal readonly record struct Item(string Name, string Continuation, string Value, int Height, string Unit = "");
    public byte FinalHeight { get; }
    public string HeightText { get; }
    public string ConceptualMeters { get; }
    public string PreviousHeightText { get; }
    public IReadOnlyList<Item> Composition { get; }
    public IReadOnlyList<Item> General { get; }
    public string TechnicalText { get; }
    private int wrappedColumns;
    private IReadOnlyList<string> wrappedTechnical = Array.Empty<string>();

    private ElevationCellInspection(LaboratorySession session, int cell)
    {
        var relief = session.Relief!.GetSample(cell);
        var terrain = session.Terrain!.Read(cell).Sample;
        var mantle = session.Relief.CreateMantleAdjustment().GetSample(cell);
        // Initialize C first so its facade can reuse P's temporary sampled cohort before it is discarded.
        double coastal = session.Elevation!.GenerationRevision >= 3 ? session.Terrain.CoastalTransition.GetAdjustment(cell) : 0;
        double mountain = session.Elevation!.GenerationRevision >= 2 ? session.Terrain.ExceptionalMountains.GetAdjustment(cell) : 0;
        // Read the published byte independently of the rounded contribution strings.
        FinalHeight = session.Elevation.GetElevation(cell);
        HeightText = FinalHeight.ToString(CultureInfo.InvariantCulture);
        ConceptualMeters = (FinalHeight * 40).ToString(CultureInfo.InvariantCulture) + " M";
        double previousHeight = terrain.Provisional + mountain;
        PreviousHeightText = ElevationVisualGeometry.FormatHeight(previousHeight);
        Composition = Array.AsReadOnly<Item>([
            new("BASE", "CONTINENTAL", SignedHeight(relief.ContinentalBase), 38),
            new("RELIEVE", "TECTONICO", SignedHeight(relief.Applied), 38),
            new("AJUSTE DEL", "MANTO", SignedHeight(mantle.Applied), 38),
            new("DETALLE DEL", "TERRENO", SignedHeight(terrain.Applied), 38),
            new("MONTANAS", "EXCEPCIONALES", SignedHeight(mountain), 38),
            new("AJUSTE", "COSTERO C", SignedHeight(coastal), 38)]);
        General = Array.AsReadOnly<Item>([
            new("CELLID", "", cell.ToString(CultureInfo.InvariantCulture), 24),
            new("PLATEID", "", relief.PlateId.ToString(CultureInfo.InvariantCulture), 24),
            new("LANDMASSID", "", relief.LandmassId.ToString(CultureInfo.InvariantCulture), 24),
            new("DISTANCIA", "COSTERA", terrain.CoastalDistance.ToString(CultureInfo.InvariantCulture), 38, "PASOS"),
            new("PERFIL", "", "BALANCED", 24)]);
        // Preserve every existing diagnostic and its G9/G17 precision verbatim.
        TechnicalText = session.DescribeSelection();
    }

    public static bool IsAvailable(LaboratorySession session) => ElevationCellLabels.IsVisible(session) &&
        session.SelectedCell is not null && session.Relief is not null && session.Terrain is not null;

    public static ElevationCellInspection Create(LaboratorySession session) => IsAvailable(session)
        ? new(session, session.SelectedCell!.Value) : throw new InvalidOperationException("No published Elevation cell is selected.");

    public static string SignedHeight(double value)
    {
        string rounded = ElevationVisualGeometry.FormatHeight(value);
        return rounded == "0" || rounded.StartsWith('-') ? rounded : "+" + rounded;
    }

    public static int TechnicalColumns(double logicalWidth) => LaboratoryLayout.TechnicalColumns(logicalWidth);

    // Rewrap only when width changes; the layout reserves enough scrollable space for every character.
    public IReadOnlyList<string> TechnicalLines(int columns)
    {
        if (columns <= 0) throw new ArgumentOutOfRangeException(nameof(columns));
        if (columns == wrappedColumns) return wrappedTechnical;
        var lines = new List<string>();
        foreach (string paragraph in TechnicalText.Split('\n'))
        {
            if (paragraph.Length == 0) lines.Add("");
            for (int start = 0; start < paragraph.Length; start += columns)
                lines.Add(paragraph.Substring(start, Math.Min(columns, paragraph.Length - start)));
        }
        wrappedColumns = columns; wrappedTechnical = lines.AsReadOnly();
        return wrappedTechnical;
    }
}
