using NUnit.Framework;
using Wacton.Unicolour.Tests.Utils;
using static Wacton.Unicolour.Utils;

namespace Wacton.Unicolour.Tests;

public class KnownOkhwbTests
{
    private const double Tolerance = 0.0000005;
    
    [Test]
    public void Red()
    {
        TestUtils.AssertColour(StandardRgb.Red, new Okhwb(0.0812052366453962 * 360, 0.000478031, 0.000000000), Tolerance);
    }
    
    [Test]
    public void Green()
    {
        TestUtils.AssertColour(StandardRgb.Green, new Okhwb(0.3958203857994721 * 360, 0.000000279, 0.000000012), Tolerance);
    }
    
    [Test]
    public void Blue()
    {
        TestUtils.AssertColour(StandardRgb.Blue, new Okhwb(0.7334778351057084 * 360, 0.000008909, 0.000000035), Tolerance);
    }
    
    [Test]
    public void Black()
    {
        TestUtils.AssertColour(StandardRgb.Black, new Okhwb(0, 0, 1), Tolerance);
    }
    
    [Test]
    public void White()
    {
        TestUtils.AssertColour(StandardRgb.White, new Okhwb(0.2496543419330623 * 360, 0.999999924, -0.000000027), Tolerance);
    }
    
    [Test]
    public void Grey()
    {
        TestUtils.AssertColour(StandardRgb.Grey, new Okhwb(0.24965434119047608 * 360, 0.533759786, 0.466240158), Tolerance);
    }
    
    [Test]
    public void Achromatic()
    {
        var grey = StandardRgb.Grey;
        Assert.That(grey.Okhwb.ToString().Contains(NoHue));
    }
}