// Formats the selected Laboratory cell from already published immutable Grid and Tectonics data.
// Keeps the approved player-facing text and invariant numeric formats separate from session state.
using Evolve.Engine.WorldGeneration;
using Evolve.Engine.WorldGeneration.Layers.Grid;
using Evolve.Engine.WorldGeneration.Layers.Tectonics;

namespace Evolve.Game;

internal static class LaboratorySelectionText
{
    // Formatting reads values only; it never changes selection, session state or generation results.
    internal static string Format(int? selectedCell, HexGridData? selectedGrid,
        GenerationStage? selectedView, TectonicData? tectonicData)
    {
        if (selectedCell is not int id || selectedGrid is not { } grid) return "SELECCIONE UN HEXAGONO EN EL MAPA.";
        var offset = grid.GetOffset(id); var geo = grid.GetGeographicCenter(id);
        string text = FormattableString.Invariant($"CELLID: {id}\nCOLUMNA: {offset.Column}  FILA: {offset.Row}\nLONGITUD: {geo.Longitude:F3}\nLATITUD: {geo.Latitude:F3}");
        if (selectedView == GenerationStage.Tectonics && tectonicData is { } tectonics)
        {
            byte owner = tectonics.GetPlateId(id);
            var plate = tectonics.GetPlate(owner);
            text += FormattableString.Invariant($"\nPLATEID: {owner}\nCELDAS: {plate.CellCount} ({100d * plate.CellCount / grid.CellCount:F2}%)");
            if (tectonics.HasMotion)
            {
                var motion = tectonics.GetMotion(owner);
                text += FormattableString.Invariant($"\nDIRECCION: {motion.DirectionDegrees:G17} GRADOS\nVELOCIDAD: {motion.SpeedCmPerYear:G17} CM/ANO");
            }
            else text += "\nMOVIMIENTO: NO DISPONIBLE";
            if (tectonics.HasInfluence)
            {
                var value = tectonics.GetInfluence(id);
                text += FormattableString.Invariant($"\nDIST. LIMITE: {value.DistanceToBoundary} PASOS\nC: {value.Compression:G9}\nE: {value.Extension:G9}\nCIZALLA: {value.Shear:G9}\nC/E/S: CM/ANO EQUIVALENTES");
            }
            else text += "\nINFLUENCIAS: NO DISPONIBLES";
            if (tectonics.HasMantle)
            {
                var value = tectonics.GetMantle(id);
                text += FormattableString.Invariant($"\nPOTENCIAL: {value.Potential:G9}\nFLUJO X: {value.FlowX:G9}\nFLUJO Y: {value.FlowY:G9}\nMAGNITUD: {value.Magnitude:G17}\nVERTICAL: {value.SignedVertical:G9}\nASCENSO: {value.Upwelling:G9}\nDESCENSO: {value.Downwelling:G9}\nMANTLE: ADIMENSIONAL");
            }
            else text += "\nMANTLE: NO DISPONIBLE";
        }
        return text;
    }
}
