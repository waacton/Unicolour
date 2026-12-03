using NUnit.Framework;
using Wacton.Unicolour.Tests.Utils;
using static Wacton.Unicolour.Utils;

namespace Wacton.Unicolour.Tests;

public class KnownHsiTests
{
    private const double Tolerance = 0.00000000001;
    
    [Test]
    public void Red()
    {
        TestUtils.AssertColour(StandardRgb.Red, new Hsi(0, 1.0, 1 / 3.0), Tolerance);
    }
    
    [Test]
    public void Green()
    {
        TestUtils.AssertColour(StandardRgb.Green, new Hsi(120, 1.0, 1 / 3.0), Tolerance);
    }
    
    [Test]
    public void Blue()
    {
        TestUtils.AssertColour(StandardRgb.Blue, new Hsi(240, 1.0, 1 / 3.0), Tolerance);
    }
    
    [Test]
    public void Black()
    {
        TestUtils.AssertColour(StandardRgb.Black, new Hsi(0, 0.0, 0.0), Tolerance);
    }
    
    [Test]
    public void White()
    {
        TestUtils.AssertColour(StandardRgb.White, new Hsi(0, 0.0, 1.0), Tolerance);
    }
    
    [Test]
    public void Achromatic()
    {
        var grey = StandardRgb.Grey;
        Assert.That(grey.Hsi.ToString().Contains(NoHue));
    }
}