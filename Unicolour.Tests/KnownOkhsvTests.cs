using NUnit.Framework;
using Wacton.Unicolour.Tests.Utils;
using static Wacton.Unicolour.Utils;

namespace Wacton.Unicolour.Tests;

// matches values produced by https://github.com/bottosson/bottosson.github.io/blob/master/misc/colorpicker/colorconversion.js
public class KnownOkhsvTests
{
    private const double Tolerance = 0.0005;
    private const double ToleranceFourDigit = 0.00005;
    
    [Test]
    public void Red()
    {
        var expected = new Okhsv(0.0812052366453962 * 360, 1, 1);
        TestUtils.AssertColour(StandardRgb.Red, expected, Tolerance);
        TestUtils.AssertColour(StandardRgbFourDigit.Red, expected, ToleranceFourDigit);
    }
    
    [Test]
    public void Green()
    {
        var expected = new Okhsv(0.3958203857994721 * 360, 1, 1);
        TestUtils.AssertColour(StandardRgb.Green, expected, Tolerance);
        TestUtils.AssertColour(StandardRgbFourDigit.Green, expected, ToleranceFourDigit);
    }
    
    [Test]
    public void Blue()
    {
        // ASTM-white adapted to 4-digit-white shifts blue primary ever so slightly
        // but because pure blue is at the tip of a very thin spike, this tiny shift has a notable difference for the saturation value
        var expected = new Okhsv(0.7334778351057084 * 360, 1, 1);
        var expectedFromAstm = new Okhsv(0.7334778351057084 * 360, 1.08764, 1);
        TestUtils.AssertColour(StandardRgb.Blue, expectedFromAstm, Tolerance);
        TestUtils.AssertColour(StandardRgbFourDigit.Blue, expected, ToleranceFourDigit);
    }
    
    [Test]
    public void Black()
    {
        var expected = new Okhsv(0, 0, 0);
        TestUtils.AssertColour(StandardRgb.Black, expected, Tolerance);
        TestUtils.AssertColour(StandardRgbFourDigit.Black, expected, ToleranceFourDigit);
    }
    
    [Test]
    public void White()
    {
        var expected = new Okhsv(90, 0, 1);
        TestUtils.AssertColour(StandardRgb.White, expected, Tolerance);
        TestUtils.AssertColour(StandardRgbFourDigit.White, expected, ToleranceFourDigit);
    }
    
    [Test]
    public void Grey()
    {
        var expected = new Okhsv(90, 0, 0.5337598416065157);
        TestUtils.AssertColour(StandardRgb.Grey, expected, Tolerance);
        TestUtils.AssertColour(StandardRgbFourDigit.Grey, expected, ToleranceFourDigit);
    }
    
    [Test]
    public void Achromatic()
    {
        var grey = StandardRgb.Grey;
        Assert.That(grey.Okhsv.ToString().Contains(NoHue));
    }
    
    private static readonly TestCaseData[] OklabData =
    [
        new(new Oklab(0.5, -0.5, 0.0), new Okhsv(0.5 * 360, -1.4104445419929168, 0.631481023598059)),
        new(new Oklab(0.5, +0.5, 0.0), new Okhsv(0.0 * 360, 1.7822882983359132, 1.049263654851725)),
        new(new Oklab(0.5, 0.0, -0.5), new Okhsv(0.75 * 360, 1.1627893841865418, 1.4956630881154662)),
        new(new Oklab(0.5, 0.0, +0.5), new Okhsv(0.25 * 360, -2.4740585901001264, 0.7862268119428452)),
        new(new Oklab(0.0, 0.0, 0.0), new Okhsv(0.0, 0.0, 0.0)), // Toe(0.0)
        new(new Oklab(0.5, 0.0, 0.0), new Okhsv(0.0, 0.0, 0.42114056260896976)), // Toe(0.5)
        new(new Oklab(1.0, 0.0, 0.0), new Okhsv(0.0, 0.0, 1.0))
    ];

    [TestCaseSource(nameof(OklabData))]
    public void FromOklab(Oklab oklab, Okhsv expected)
    {
        var colour = new Unicolour(ColourSpace.Oklab, oklab.Tuple);
        TestUtils.AssertColour(colour, expected, Tolerance);
    }
}