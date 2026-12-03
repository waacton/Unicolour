using NUnit.Framework;
using Wacton.Unicolour.Tests.Utils;
using static Wacton.Unicolour.Utils;

namespace Wacton.Unicolour.Tests;

public class KnownOklchTests
{
    private const double Tolerance = 0.00005;
    
    [Test]
    public void Red()
    {
        TestUtils.AssertColour(StandardRgb.Red, new Oklch(0.62796, 0.25768, 29.23), Tolerance);
    }
    
    [Test]
    public void Green()
    {
        TestUtils.AssertColour(StandardRgb.Green, new Oklch(0.86644, 0.29483, 142.50), Tolerance);
    }
    
    [Test]
    public void Blue()
    {
        TestUtils.AssertColour(StandardRgb.Blue, new Oklch(0.45201, 0.31321, 264.05), Tolerance);
    }
    
    [Test]
    public void Black()
    {
        TestUtils.AssertColour(StandardRgb.Black, new Oklch(0.0, 0.0, 0.0), Tolerance);
    }
    
    [Test]
    public void White()
    {
        var white = StandardRgb.White;
        Assert.That(white.Oklch.L, Is.EqualTo(1.0).Within(Tolerance));
        Assert.That(white.Oklch.C, Is.EqualTo(0.0).Within(Tolerance));
    }
    
    [Test]
    public void Achromatic()
    {
        var grey = StandardRgb.Grey;
        Assert.That(grey.Oklch.ToString().Contains(NoHue));
    }
}