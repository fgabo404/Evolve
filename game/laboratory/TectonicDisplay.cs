// Maps immutable published values to display-only ranges and colors, without recomputing geophysical fields.
// Caches eight small scale records per result; all cell values remain direct TectonicData queries.
using System.Numerics;
using Evolve.Engine.WorldGeneration.Layers.Tectonics;

namespace Evolve.Game;

internal readonly record struct TectonicScale(double Minimum, double Maximum, string Unit)
{
    public double Fraction(double value) => Maximum > Minimum ? Math.Clamp((value - Minimum) / (Maximum - Minimum), 0, 1) : .5;
}

internal sealed class TectonicDisplay
{
    private readonly TectonicScale[] scales = new TectonicScale[8];
    public TectonicData Data { get; }
    public const int OptionCount = 9;
    public static readonly Vector3 Low = new(.20f, .28f, .36f);
    public static readonly Vector3 Neutral = new(.38f, .43f, .49f);
    public static readonly Vector3 Negative = new(.22f, .52f, .89f);
    public static readonly Vector3 Positive = new(.94f, .56f, .25f);

    public TectonicDisplay(TectonicData data)
    {
        Data = data;
        double speed = 0, compression = 0, extension = 0, shear = 0, potential = 0, magnitude = 0, vertical = 0;
        if (data.HasMotion)
            for (byte plate = 0; plate < data.PlateCount; plate++) speed = Math.Max(speed, data.GetMotion(plate).SpeedCmPerYear);
        for (int cell = 0; cell < data.CellCount; cell++)
        {
            if (data.HasInfluence)
            {
                var value = data.GetInfluence(cell);
                compression = Math.Max(compression, value.Compression); extension = Math.Max(extension, value.Extension); shear = Math.Max(shear, value.Shear);
            }
            if (data.HasMantle)
            {
                var value = data.GetMantle(cell);
                potential = Math.Max(potential, Math.Abs(value.Potential)); magnitude = Math.Max(magnitude, value.Magnitude);
                vertical = Math.Max(vertical, Math.Abs(value.SignedVertical));
            }
        }
        scales[(int)TectonicView.Plates] = new(0, 13, "PLATEID");
        scales[(int)TectonicView.Motion] = new(0, speed, "CM/ANO");
        scales[(int)TectonicView.Compression] = new(0, compression, "CM/ANO EQUIV.");
        scales[(int)TectonicView.Extension] = new(0, extension, "CM/ANO EQUIV.");
        scales[(int)TectonicView.Shear] = new(0, shear, "CM/ANO EQUIV.");
        scales[(int)TectonicView.MantlePotential] = new(-potential, potential, "ADIMENSIONAL");
        scales[(int)TectonicView.MantleFlow] = new(0, magnitude, "ADIMENSIONAL");
        scales[(int)TectonicView.VerticalMotion] = new(-vertical, vertical, "ADIMENSIONAL");
    }

    public static string Name(TectonicView view) => view switch
    {
        TectonicView.Plates => "PLACAS TECTONICAS", TectonicView.Motion => "MOVIMIENTO",
        TectonicView.Compression => "COMPRESION", TectonicView.Extension => "EXTENSION", TectonicView.Shear => "CIZALLA",
        TectonicView.MantlePotential => "POTENCIAL MANTLE", TectonicView.MantleFlow => "FLUJO MANTLE",
        TectonicView.VerticalMotion => "MOVIMIENTO VERTICAL", _ => throw new ArgumentOutOfRangeException(nameof(view))
    };
    public static string OptionName(int index) => index == 0 ? "GRID" : Name((TectonicView)(index - 1));
    public bool IsAvailable(TectonicView view) => view switch
    {
        TectonicView.Plates => true, TectonicView.Motion => Data.HasMotion,
        TectonicView.Compression or TectonicView.Extension or TectonicView.Shear => Data.HasInfluence,
        TectonicView.MantlePotential or TectonicView.MantleFlow or TectonicView.VerticalMotion => Data.HasMantle,
        _ => false
    };
    public TectonicScale Scale(TectonicView view) => IsAvailable(view) ? scales[(int)view] : throw new InvalidOperationException("View data is unavailable.");
    public double Value(TectonicView view, int cell) => view switch
    {
        TectonicView.Plates => Data.GetPlateId(cell),
        TectonicView.Motion => Data.GetMotion(Data.GetPlateId(cell)).SpeedCmPerYear,
        TectonicView.Compression => Data.GetInfluence(cell).Compression, TectonicView.Extension => Data.GetInfluence(cell).Extension,
        TectonicView.Shear => Data.GetInfluence(cell).Shear, TectonicView.MantlePotential => Data.GetMantle(cell).Potential,
        TectonicView.MantleFlow => Data.GetMantle(cell).Magnitude, TectonicView.VerticalMotion => Data.GetMantle(cell).SignedVertical,
        _ => throw new ArgumentOutOfRangeException(nameof(view))
    };

    // Symmetric signed scales preserve neutral zero. Only color, never data, is normalized to an observed range.
    public Vector3 ColorAt(TectonicView view, double value)
    {
        if (view == TectonicView.Plates) return TectonicVisualGeometry.Color(checked((byte)value));
        var scale = Scale(view);
        if (view is TectonicView.MantlePotential or TectonicView.VerticalMotion)
            return scale.Maximum == 0 ? Neutral : Vector3.Lerp(Neutral, value < 0 ? Negative : Positive, (float)Math.Clamp(Math.Abs(value) / scale.Maximum, 0, 1));
        Vector3 high = view switch
        {
            TectonicView.Compression => new(.94f,.51f,.26f), TectonicView.Extension => new(.22f,.78f,.83f),
            TectonicView.Shear => new(.74f,.47f,.88f), TectonicView.MantleFlow => new(.28f,.78f,.60f), _ => new(.26f,.62f,.87f)
        };
        return scale.Maximum == 0 ? Low : Vector3.Lerp(Low, high, (float)scale.Fraction(value));
    }
    public uint CellColor(TectonicView view, int cell) => Pack(ColorAt(view, Value(view, cell)));
    public static uint Pack(Vector3 color)
    {
        uint Byte(float value) => (uint)Math.Clamp((int)MathF.Round(value * 255), 0, 255);
        return Byte(color.X) | Byte(color.Y) << 8 | Byte(color.Z) << 16 | 0xFF000000;
    }
    public static string Format(double value) => (value == 0 ? 0 : value).ToString("G6", System.Globalization.CultureInfo.InvariantCulture);
}
