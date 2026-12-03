namespace Wacton.Unicolour;

public class RgbConfiguration
{
    public static RgbConfiguration StandardRgb => field ??= RgbModels.StandardRgb.RgbConfiguration;
    public static RgbConfiguration DisplayP3 => field ??= RgbModels.DisplayP3.RgbConfiguration;
    public static RgbConfiguration Rec2020 => field ??= RgbModels.Rec2020.RgbConfiguration;
    public static RgbConfiguration Rec2100Pq => field ??= RgbModels.Rec2100Pq.RgbConfiguration;
    public static RgbConfiguration Rec2100Hlg => field ??= RgbModels.Rec2100Hlg.RgbConfiguration;
    public static RgbConfiguration A98 => field ??= RgbModels.A98.RgbConfiguration;
    public static RgbConfiguration ProPhoto => field ??= RgbModels.ProPhoto.RgbConfiguration;
    public static RgbConfiguration Aces20651 => field ??= RgbModels.Aces20651.RgbConfiguration;
    public static RgbConfiguration Acescg => field ??= RgbModels.Acescg.RgbConfiguration;
    public static RgbConfiguration Acescct => field ??= RgbModels.Acescct.RgbConfiguration;
    public static RgbConfiguration Acescc => field ??= RgbModels.Acescc.RgbConfiguration;
    public static RgbConfiguration Rec601Line625 => field ??= RgbModels.Rec601Line625.RgbConfiguration;
    public static RgbConfiguration Rec601Line525 => field ??= RgbModels.Rec601Line525.RgbConfiguration;
    public static RgbConfiguration Rec709 => field ??= RgbModels.Rec709.RgbConfiguration;
    public static RgbConfiguration XvYcc => field ??= RgbModels.XvYcc.RgbConfiguration;
    public static RgbConfiguration Pal => field ??= RgbModels.Pal.RgbConfiguration;
    public static RgbConfiguration PalM => field ??= RgbModels.PalM.RgbConfiguration;
    public static RgbConfiguration Pal625 => field ??= RgbModels.Pal625.RgbConfiguration;
    public static RgbConfiguration Pal525 => field ??= RgbModels.Pal525.RgbConfiguration;
    public static RgbConfiguration Ntsc => field ??= RgbModels.Ntsc.RgbConfiguration;
    public static RgbConfiguration NtscSmpteC => field ??= RgbModels.NtscSmpteC.RgbConfiguration;
    public static RgbConfiguration Ntsc525 => field ??= RgbModels.Ntsc525.RgbConfiguration;
    public static RgbConfiguration Secam => field ??= RgbModels.Secam.RgbConfiguration;
    public static RgbConfiguration Secam625 => field ??= RgbModels.Secam625.RgbConfiguration;
    
    public Chromaticity ChromaticityR { get; }
    public Chromaticity ChromaticityG { get; }
    public Chromaticity ChromaticityB { get; }
    public WhitePoint WhitePoint { get; }
    public Func<double, DynamicRange, double> FromLinear { get; }
    public Func<double, DynamicRange, double> ToLinear { get; }
    internal Matrix RgbToXyzMatrix => field ??= GetRgbToXyzMatrix();
    
    public string Name { get; }

    public RgbConfiguration(
        Chromaticity chromaticityR, 
        Chromaticity chromaticityG, 
        Chromaticity chromaticityB,
        WhitePoint whitePoint,
        Func<double, double> fromLinear, 
        Func<double, double> toLinear,
        string name = Utils.Unnamed) 
        : this(chromaticityR, chromaticityG, chromaticityB, whitePoint, (x, _) => fromLinear(x), (x, _) => toLinear(x), name)
    {
    }
    
    internal RgbConfiguration(
        Chromaticity chromaticityR, 
        Chromaticity chromaticityG, 
        Chromaticity chromaticityB,
        WhitePoint whitePoint,
        Func<double, DynamicRange, double> fromLinear, 
        Func<double, DynamicRange, double> toLinear,
        string name = Utils.Unnamed)
    {
        ChromaticityR = chromaticityR;
        ChromaticityG = chromaticityG;
        ChromaticityB = chromaticityB;
        WhitePoint = whitePoint;
        FromLinear = fromLinear;
        ToLinear = toLinear;
        Name = name;
    }
    
    // http://www.brucelindbloom.com/index.html?Eqn_RGB_XYZ_Matrix.html
    private Matrix GetRgbToXyzMatrix()
    {
        var cr = ChromaticityR;
        var cg = ChromaticityG;
        var cb = ChromaticityB;

        double X(Chromaticity c) => c.X / c.Y;
        double Y(Chromaticity c) => 1;
        double Z(Chromaticity c) => (1 - c.X - c.Y) / c.Y;

        var (xr, yr, zr) = (X(cr), Y(cr), Z(cr));
        var (xg, yg, zg) = (X(cg), Y(cg), Z(cg));
        var (xb, yb, zb) = (X(cb), Y(cb), Z(cb));

        var fromPrimaries = new Matrix(new[,]
        {
            { xr, xg, xb },
            { yr, yg, yb },
            { zr, zg, zb }
        });
        
        var xyzWhite = Matrix.From(WhitePoint);
        var (sr, sg, sb) = fromPrimaries.Inverse().Multiply(xyzWhite).ToTriplet();

        return new Matrix(new[,]
        {
            { sr * xr, sg * xg, sb * xb },
            { sr * yr, sg * yg, sb * yb },
            { sr * zr, sg * zg, sb * zb }
        });
    }

    public override string ToString() => $"{Name} · R {ChromaticityR} · G {ChromaticityG} · B {ChromaticityB} · white point {WhitePoint}";
}