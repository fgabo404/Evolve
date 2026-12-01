// Identifies presentation modes over one published Tectonics result, independently of generation stages.
// Grid remains a separate view; selecting a mode never executes or alters a generation layer.
namespace Evolve.Game;

internal enum TectonicView
{
    Plates,
    Motion,
    Compression,
    Extension,
    Shear,
    MantlePotential,
    MantleFlow,
    VerticalMotion
}
