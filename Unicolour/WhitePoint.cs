namespace Wacton.Unicolour;

public record WhitePoint : ColourTriplet
{
    public double X => this[0];
    public double Y => this[1];
    public double Z => this[2];
    public Chromaticity Chromaticity { get; } = null!;

    // white point by definition is white...
    protected override bool HasAchromaticValues => true;
    
     /*
     * as far as I'm aware, this is ASTM standard practice https://doi.org/10.1520/E0308-18 (Tables 5, 10 nm)
     * and the 2 degree observers are an exact match with calculations on the calculator at http://www.brucelindbloom.com/
     * ----------
     * ⚠️ NOTE: some other colour libraries have chosen the four-digit chromaticity values to represent white points, i.e. D65 = 0.3127, 0.3290
     * since no one can agree on white points (see also https://ninedegreesbelow.com/photography/well-behaved-profiles-quest.html#white-point-values)
     * so if there was a desire to align even more closely with other libraries, instead of ASTM standards
     * would need to be make these non-static and configurable: { (D65, Observer.Degree2), new WhitePoint(0.3127, 0.3290) }
     * ----------
     * more likely: users can just create custom XYZ and RGB configs using desired chromaticity-based white point
     * might want to consider allowing configuration of D65 illuminant used by other spaces (e.g. Ictcp, Jzazbz, Oklab, Hct)
     * which cannot currently be overriden (because they must be D65!)
     * but the impact is minimal, with no agreed correct answer, so unlikely to happen
     */
    internal static readonly Dictionary<(string, string), WhitePoint> Predefined = new()
    {
        { (Illuminant.NameA, Observer.NameDegree2), FromAstm(109.850, 100.000, 35.585) },
        { (Illuminant.NameC, Observer.NameDegree2), FromAstm(98.074, 100.000, 118.232) },
        { (Illuminant.NameD50, Observer.NameDegree2), FromAstm(96.422, 100.000, 82.521) },
        { (Illuminant.NameD55, Observer.NameDegree2), FromAstm(95.682, 100.000, 92.149) },
        { (Illuminant.NameD65, Observer.NameDegree2), FromAstm(95.047, 100.000, 108.883) },
        { (Illuminant.NameD75, Observer.NameDegree2), FromAstm(94.972, 100.000, 122.638) },
        { (Illuminant.NameE, Observer.NameDegree2), FromAstm(100.000, 100.000, 100.000) },
        { (Illuminant.NameF2, Observer.NameDegree2), FromAstm(99.186, 100.000, 67.393) },
        { (Illuminant.NameF7, Observer.NameDegree2), FromAstm(95.041, 100.000, 108.747) },
        { (Illuminant.NameF11, Observer.NameDegree2), FromAstm(100.962, 100.000, 64.350) },
        
        { (Illuminant.NameA, Observer.NameDegree10), FromAstm(111.144, 100.000, 35.200) },
        { (Illuminant.NameC, Observer.NameDegree10), FromAstm(97.285, 100.000, 116.145) },
        { (Illuminant.NameD50, Observer.NameDegree10), FromAstm(96.720, 100.000, 81.427) },
        { (Illuminant.NameD55, Observer.NameDegree10), FromAstm(95.799, 100.000, 90.926) },
        { (Illuminant.NameD65, Observer.NameDegree10), FromAstm(94.811, 100.000, 107.304) },
        { (Illuminant.NameD75, Observer.NameDegree10), FromAstm(94.416, 100.000, 120.641) },
        { (Illuminant.NameE, Observer.NameDegree10), FromAstm(100.000, 100.000, 100.000) },
        { (Illuminant.NameF2, Observer.NameDegree10), FromAstm(103.279, 100.000, 69.027) },
        { (Illuminant.NameF7, Observer.NameDegree10), FromAstm(95.792, 100.000, 107.686) },
        { (Illuminant.NameF11, Observer.NameDegree10), FromAstm(103.863, 100.000, 65.607) }
    }; // TODO: test that all predefined illuminant and observer combinations are captured in white points cache
    
    internal static WhitePoint FromAstm(double x, double y, double z) => new(x / 100, y / 100, z / 100);
    
    public WhitePoint(double x, double y, double z) : this(new ColourTriplet(x, y, z))
    {
        // usually when converting Xyz -> Xyy, the fallback value is the contextual white point
        // (e.g. X, Y, Z = 0 which implies black, convert to D65 white with 0 luminance)
        // however, this IS the white point definition, and a white point of X, Y, Z = 0 does not make sense - so use NaN as fallback
        var fallback = new Chromaticity(double.NaN, double.NaN);
        (Chromaticity, _) = Xyy.FromXyz(X, Y, Z, fallback);
    }
    
    public WhitePoint(double x, double y) : this(Xyy.ToXyz(new Chromaticity(x, y), 1.0))
    {
        Chromaticity = new(x, y);
    }

    private WhitePoint(ColourTriplet xyz) : base(xyz.First, xyz.Second, xyz.Third) {}
    
    // deconstruct for XYZ triplet is handled by the colour base
    public void Deconstruct(out double x, out double y)
    {
        (x, y) = (Chromaticity.X, Chromaticity.Y);
    }

    public override string ToString() => $"({X:F4}, {Y:F4}, {Z:F4}) · {Chromaticity}";
}