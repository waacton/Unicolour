using NUnit.Framework;
using Wacton.Unicolour.Tests.Utils;

namespace Wacton.Unicolour.Tests;

// matches values produced by https://github.com/bottosson/bottosson.github.io/blob/master/misc/colorpicker/colorconversion.js
public class KnownOklabTests
{
    private const double Tolerance = 0.00005;
    private const double ToleranceFourDigit = 0.00000005;
    
    [Test]
    public void Red()
    {
        var expected = new Oklab(0.6279553606145516, 0.22486306106597398, 0.12584629853073512);
        TestUtils.AssertColour(StandardRgb.Red, expected, Tolerance);
        TestUtils.AssertColour(StandardRgbFourDigit.Red, expected, ToleranceFourDigit);
    }
    
    [Test]
    public void Green()
    {
        var expected = new Oklab(0.8664396115356694, -0.23388757418790818, 0.17949847989672985);
        TestUtils.AssertColour(StandardRgb.Green, expected, Tolerance);
        TestUtils.AssertColour(StandardRgbFourDigit.Green, expected, ToleranceFourDigit);
    }
    
    [Test]
    public void Blue()
    {
        var expected = new Oklab(0.4520137183853429, -0.03245698416876397, -0.3115281476783751);
        TestUtils.AssertColour(StandardRgb.Blue, expected, Tolerance);
        TestUtils.AssertColour(StandardRgbFourDigit.Blue, expected, ToleranceFourDigit);
    }
    
    [Test]
    public void Black()
    {
        var expected = new Oklab(0.0, 0.0, 0.0);
        TestUtils.AssertColour(StandardRgb.Black, expected, Tolerance);
        TestUtils.AssertColour(StandardRgbFourDigit.Black, expected, ToleranceFourDigit);
    }
    
    [Test]
    public void White()
    {
        var expected = new Oklab(1.0, 0.0, 0.0);
        TestUtils.AssertColour(StandardRgb.White, expected, Tolerance);
        TestUtils.AssertColour(StandardRgbFourDigit.White, expected, ToleranceFourDigit);
    }
    
    [Test]
    public void Grey()
    {
        var expected = new Oklab(0.5981807266228486, 4.842454215392422e-11, 2.2296533230825588e-8);
        TestUtils.AssertColour(StandardRgb.Grey, expected, Tolerance);
        TestUtils.AssertColour(StandardRgbFourDigit.Grey, expected, ToleranceFourDigit);
    }
    
    // https://bottosson.github.io/posts/oklab/#table-of-example-xyz-and-oklab-pairs
    private static readonly TestCaseData[] TestData =
    [
        new(new ColourTriplet(0.950, 1.000, 1.089), new ColourTriplet(1.000, 0.000, 0.000)),
        new(new ColourTriplet(1.000, 0.000, 0.000), new ColourTriplet(0.450, 1.236, -0.019)),
        new(new ColourTriplet(0.000, 1.000, 0.000), new ColourTriplet(0.922, -0.671, 0.263)),
        new(new ColourTriplet(0.000, 0.000, 1.000), new ColourTriplet(0.153, -1.415, -0.449))
    ];
    
    [TestCaseSource(nameof(TestData))]
    public void FromXyz(ColourTriplet xyz, ColourTriplet expected)
    {
        AssertFromXyzD65(xyz, expected);
        AssertFromXyzD50(xyz, expected);
    }
    
    private static void AssertFromXyzD65(ColourTriplet xyz, ColourTriplet expected)
    {
        var (x, y, z) = xyz;
        var xyzConfig = XyzConfiguration.D65;
        var oklab = Oklab.FromXyz(new Xyz(x, y, z, xyzConfig.WhitePoint), xyzConfig.ChromaticAdaptor);
        TestUtils.AssertTriplet(oklab, expected, 0.0005);
    }

    private static void AssertFromXyzD50(ColourTriplet xyz, ColourTriplet expected)
    {
        // create unicolour from default D65 XYZ whitepoint
        var colourInD65 = new Unicolour(ColourSpace.Xyz, xyz.Tuple);
        var rgb = colourInD65.Rgb;
        
        // using the D65 RGB, create a unicolour based in D50 XYZ
        var configXyzD50 = new Configuration(RgbConfiguration.StandardRgb, XyzConfiguration.D50);
        var colourInD50 = new Unicolour(configXyzD50, ColourSpace.Rgb, rgb.Tuple);
        
        // since Oklab specifically uses a D65 whitepoint
        // ensure Oklab results are still as expected, despite starting in D50 XYZ
        TestUtils.AssertTriplet(colourInD50.Oklab, expected, 0.0005);
        Assert.That(colourInD65.Xyz, Is.Not.EqualTo(colourInD50.Xyz));
    }
}