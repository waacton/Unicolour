using NUnit.Framework;
using Wacton.Unicolour.Tests.Utils;
using static Wacton.Unicolour.Utils;

namespace Wacton.Unicolour.Tests;

public class KnownOkhwbTests
{
    private const double Tolerance = 0.0005;
    private const double ToleranceFourDigit = 0.00005;
    
    [Test]
    public void Red()
    {
        var expected = new Okhwb(0.0812052366453962 * 360, 0, 0);
        TestUtils.AssertColour(StandardRgb.Red, expected, Tolerance);
        TestUtils.AssertColour(StandardRgbFourDigit.Red, expected, ToleranceFourDigit);
    }
    
    [Test]
    public void Green()
    {
        var expected = new Okhwb(0.3958203857994721 * 360, 0, 0);
        TestUtils.AssertColour(StandardRgb.Green, expected, Tolerance);
        TestUtils.AssertColour(StandardRgbFourDigit.Green, expected, ToleranceFourDigit);
    }
    
    [Test]
    public void Blue()
    {
        // ASTM-white adapted to 4-digit-white shifts blue primary ever so slightly
        // but because pure blue is at the tip of a very thin spike, this tiny shift has a notable difference for the saturation value
        var expected = new Okhwb(0.7334778351057084 * 360, 0, 0);
        var expectedFromAstm = new Okhwb(0.7334778351057084 * 360, -0.08764, 0);
        TestUtils.AssertColour(StandardRgb.Blue, expectedFromAstm, Tolerance);
        TestUtils.AssertColour(StandardRgbFourDigit.Blue, expected, ToleranceFourDigit);
    }
    
    [Test]
    public void Black()
    {
        var expected = new Okhwb(0, 0, 1);
        TestUtils.AssertColour(StandardRgb.Black, expected, Tolerance);
        TestUtils.AssertColour(StandardRgbFourDigit.Black, expected, ToleranceFourDigit);
    }
    
    [Test]
    public void White()
    {
        var expected = new Okhwb(90, 1, 0);
        TestUtils.AssertColour(StandardRgb.White, expected, Tolerance);
        TestUtils.AssertColour(StandardRgbFourDigit.White, expected, ToleranceFourDigit);
    }
    
    [Test]
    public void Grey()
    {
        var expected = new Okhwb(90, 0.533759786, 0.466240158);
        TestUtils.AssertColour(StandardRgb.Grey, expected, Tolerance);
        TestUtils.AssertColour(StandardRgbFourDigit.Grey, expected, ToleranceFourDigit);
    }
    
    [Test]
    public void Achromatic()
    {
        var grey = StandardRgb.Grey;
        Assert.That(grey.Okhwb.ToString().Contains(NoHue));
    }
}