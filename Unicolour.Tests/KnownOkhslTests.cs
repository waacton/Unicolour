using NUnit.Framework;
using Wacton.Unicolour.Tests.Utils;
using static Wacton.Unicolour.Utils;

namespace Wacton.Unicolour.Tests;

// matches values produced by https://github.com/bottosson/bottosson.github.io/blob/master/misc/colorpicker/colorconversion.js
public class KnownOkhslTests
{
    private const double Tolerance = 0.0005;
    private const double ToleranceFourDigit = 0.00005;
    
    [Test]
    public void Red()
    {
        var expected = new Okhsl(0.0812052366453962 * 360, 1, 0.5680846525040862);
        TestUtils.AssertColour(StandardRgb.Red, expected, Tolerance);
        TestUtils.AssertColour(StandardRgbFourDigit.Red, expected, ToleranceFourDigit);
    }
    
    [Test]
    public void Green()
    {
        var expected = new Okhsl(0.3958203857994721 * 360, 1, 0.8445289645307816);
        TestUtils.AssertColour(StandardRgb.Green, expected, Tolerance);
        TestUtils.AssertColour(StandardRgbFourDigit.Green, expected, ToleranceFourDigit);
    }
    
    [Test]
    public void Blue()
    {
        // ASTM-white adapted to 4-digit-white shifts blue primary ever so slightly
        // but because pure blue is at the tip of a very thin spike, this tiny shift has a notable difference for the saturation value
        var expected = new Okhsl(0.7334778351057084 * 360, 1, 0.3665653394260194);
        var expectedFromAstm = new Okhsl(0.7334778351057084 * 360, 1.02929, 0.3665653394260194);
        TestUtils.AssertColour(StandardRgb.Blue, expectedFromAstm, Tolerance);
        TestUtils.AssertColour(StandardRgbFourDigit.Blue, expected, ToleranceFourDigit);
    }
    
    [Test]
    public void Black()
    {
        var expected = new Okhsl(0, 0, 0);
        TestUtils.AssertColour(StandardRgb.Black, expected, Tolerance);
        TestUtils.AssertColour(StandardRgbFourDigit.Black, expected, ToleranceFourDigit);
    }
    
    [Test]
    public void White()
    {
        // reference implementation actually produces saturation of 0.5582831888483675, but the value is meaningless for white
        var expected = new Okhsl(90, 0.5550786857641706, 1);
        TestUtils.AssertColour(StandardRgb.White, expected, Tolerance);
        TestUtils.AssertColour(StandardRgbFourDigit.White, expected, ToleranceFourDigit);
    }
    
    [Test]
    public void Grey()
    {
        var expected = new Okhsl(90, 0, 0.5337598228073358);
        TestUtils.AssertColour(StandardRgb.Grey, expected, Tolerance);
        TestUtils.AssertColour(StandardRgbFourDigit.Grey, expected, ToleranceFourDigit);
    }
    
    [Test]
    public void Achromatic()
    {
        var grey = StandardRgb.Grey;
        Assert.That(grey.Okhsl.ToString().Contains(NoHue));
    }
    
    private static readonly TestCaseData[] OklabData =
    [
        new(new Oklab(0.5, -0.5, 0.0), new Okhsl(0.5 * 360, 3.377334888701067, 0.42114056260896976)),
        new(new Oklab(0.5, +0.5, 0.0), new Okhsl(0.0 * 360, 0.5241848002880121, 0.42114056260896976)),
        new(new Oklab(0.5, 0.0, -0.5), new Okhsl(0.75 * 360, 1.0959445594370765, 0.42114056260896976)),
        new(new Oklab(0.5, 0.0, +0.5), new Okhsl(0.25 * 360, -0.19759454578641367, 0.42114056260896976)),
        new(new Oklab(0.0, 0.0, 0.0), new Okhsl(0.0, 0.0, 0.0)), // Toe(0.0)
        new(new Oklab(0.5, 0.0, 0.0), new Okhsl(0.0, 0.0, 0.42114056260896976)), // Toe(0.5)
        new(new Oklab(1.0, 0.0, 0.0), new Okhsl(0.0, 0.0, 1.0))
    ];

    [TestCaseSource(nameof(OklabData))]
    public void FromOklab(Oklab oklab, Okhsl expected)
    {
        var colour = new Unicolour(ColourSpace.Oklab, oklab.Tuple);
        TestUtils.AssertColour(colour, expected, Tolerance);
    }
}