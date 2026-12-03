using NUnit.Framework;
using Wacton.Unicolour.Tests.Utils;
using static Wacton.Unicolour.Utils;

namespace Wacton.Unicolour.Tests;

public class KnownHpluvTests
{
    private const double Tolerance = 0.075;

    [Test]
    public void Red()
    {
        TestUtils.AssertColour(StandardRgb.Red, new Hpluv(12.177, 426.75, 53.237), Tolerance);
    }
    
    [Test]
    public void Green()
    {
        TestUtils.AssertColour(StandardRgb.Green, new Hpluv(127.72, 490.15, 87.736), Tolerance);
    }
    
    [Test]
    public void Blue()
    {
        TestUtils.AssertColour(StandardRgb.Blue, new Hpluv(265.87, 513.41, 32.301), Tolerance);
    }
    
    [Test]
    public void Black()
    {
        TestUtils.AssertColour(StandardRgb.Black, new Hpluv(0.0, 0.0, 0.0), Tolerance);
    }
    
    [Test]
    public void White()
    {
        TestUtils.AssertColour(StandardRgb.White, new Hpluv(180.0, 0.0, 100.0), Tolerance);
    }
    
    [Test]
    public void Achromatic()
    {
        var grey = StandardRgb.Grey;
        Assert.That(grey.Hpluv.ToString().Contains(NoHue));
    }
}