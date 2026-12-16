using static Wacton.Unicolour.Utils;

namespace Wacton.Unicolour;

public record Oklab : ColourTriplet
{
    public double L => this[0];
    public double A => this[1];
    public double B => this[2];
    
    protected override bool HasAchromaticValues => A == 0.0 && B == 0.0;
    
    public Oklab(double l, double a, double b) : this(l, a, b, Limitation.None) {}
    public Oklab(double l) : this(l, 0, 0, Limitation.Achromatic) {}
    internal Oklab(ColourTriplet triplet, Limitation limitation) : this(triplet.First, triplet.Second, triplet.Third, limitation) {}
    internal Oklab(double l, double a, double b, Limitation limitation) : base(l, a, b, limitation) {}
    
    protected override string String => $"{L:F2} {A:+0.00;-0.00;0.00} {B:+0.00;-0.00;0.00}";
    public override string ToString() => base.ToString();
    
    /*
     * OKLAB is a transform of XYZ 
     * Forward: https://bottosson.github.io/posts/oklab/#converting-from-xyz-to-oklab
     * Reverse: https://bottosson.github.io/posts/oklab/#converting-from-xyz-to-oklab
     *
     * ⚠️
     * this colour space is potentially defined relative to sRGB, but Unicolour does not currently enforce sRGB
     * (using other RGB configs may lead to unexpected results, though it may be desirable to explore non-sRGB behaviour)
     */
    
    /*
     * NOTE: this definition of M1 is no longer used
     * internal static readonly Matrix M1 = new(new[,]
     * {
     *     { +0.8189330101, +0.3618667424, -0.1288597137 },
     *     { +0.0329845436, +0.9293118715, +0.0361456387 },
     *     { +0.0482003018, +0.2643662691, +0.6338517070 }
     * });
     * 
     * article defines XYZ -> OKLAB transform but source code performs direct RGB -> OKLAB transform (https://github.com/bottosson/bottosson.github.io/blob/f6f08b7fde9436be1f20f66cebbc739d660898fd/misc/colorpicker/colorconversion.js#L163)
     * RGB -> OKLAB behaviour only matches XYZ -> OKLAB when white point values are the ones that were used to derive M1
     * M1 is assumed to be ASTM-derived, which is what Unicolour uses by default, so should be suitable (https://lists.w3.org/Archives/Public/public-css-archive/2022Sep/0134.html)
     * however, deriving M1 manually from ASTM white point returns a slightly different matrix, so it cannot be used (was original M1 using 1.0883 instead of 1.08883?)
     * --------------------
     * 💩💩💩 the derivation of M1 from M0 is hidden in some random GitHub thread, instead of in any Oklab documentation
     * https://github.com/w3c/csswg-drafts/issues/6642#issuecomment-945714988
     * modern colour spaces seem to make it hard to implement things accurately (see also: XYB)
     * --------------------
     * in general there is no agreement on white point values 😒 (https://ninedegreesbelow.com/photography/well-behaved-profiles-quest.html#white-point-values)
     * see also: https://github.com/w3c/csswg-drafts/issues/6642#issuecomment-943521484
     */

    internal static readonly WhitePoint D65FourDigit = new(0.3127, 0.3290);
    
    private static readonly Matrix M0 = new(new[,]
    {
        { +0.77849780, +0.34399940, -0.12249720 },
        { +0.03303601, +0.93076195, +0.03620204 },
        { +0.05092917, +0.27933344, +0.66973739 }
    });

    private static Matrix M1 => field ??= GetM1();
    private static Matrix GetM1()
    {
        var data = new double[3, 3];
        for (var row = 0; row < 3; row++)
        {
            var scale = M0[row, 0] * D65FourDigit[0] + M0[row, 1] * D65FourDigit[1] + M0[row, 2] * D65FourDigit[2];
            data[row, 0] = M0[row, 0] / scale;
            data[row, 1] = M0[row, 1] / scale;
            data[row, 2] = M0[row, 2] / scale;
        }
        
        return new Matrix(data);
    }
    
    private static readonly Matrix M2 = new(new[,]
    {
        { +0.2104542553, +0.7936177850, -0.0040720468 },
        { +1.9779984951, -2.4285922050, +0.4505937099 },
        { +0.0259040371, +0.7827717662, -0.8086757660 }
    });
    
    internal static Oklab FromXyz(Xyz xyz, ChromaticAdaptor chromaticAdaptor)
    {
        var d65Xyz = chromaticAdaptor.AdaptTo(xyz, D65FourDigit);
        var d65Matrix = Matrix.From(d65Xyz);
        var lmsMatrix = M1.Multiply(d65Matrix);
        var lmsNonLinearMatrix = lmsMatrix.Select(CubeRoot);
        var labMatrix = M2.Multiply(lmsNonLinearMatrix);
        return new Oklab(labMatrix.ToTriplet(), xyz.Limitation);
    }
    
    internal static Xyz ToXyz(Oklab oklab, ChromaticAdaptor chromaticAdaptor)
    {
        var labMatrix = Matrix.From(oklab);
        var lmsNonLinearMatrix = M2.Inverse().Multiply(labMatrix);
        var lmsMatrix = lmsNonLinearMatrix.Select(x => Math.Pow(x, 3));
        var d65Matrix = M1.Inverse().Multiply(lmsMatrix);
        var d65Xyz = new Xyz(d65Matrix.ToTriplet(), D65FourDigit, oklab.Limitation);
        return chromaticAdaptor.AdaptFrom(d65Xyz);
    }
}