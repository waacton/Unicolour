using NUnit.Framework;
using Wacton.Unicolour.Tests.Utils;

namespace Wacton.Unicolour.Tests;

public class KnownYcbcrTests
{
    private const double Tolerance = 0.0000005; 
    
    [Test]
    public void Red()
    {
        TestUtils.AssertColour(StandardRgb.Red, new Ycbcr(81.481, 90.20316, 240), Tolerance);
    }
    
    [Test]
    public void Green()
    {
        TestUtils.AssertColour(StandardRgb.Green, new Ycbcr(144.553, 53.79684, 34.21398), Tolerance);
    }
    
    [Test]
    public void Blue()
    {
        TestUtils.AssertColour(StandardRgb.Blue, new Ycbcr(40.966, 240, 109.78602), Tolerance);
    }
    
    [Test]
    public void Black()
    {
        TestUtils.AssertColour(StandardRgb.Black, new Ycbcr(16, 128, 128), Tolerance);
    }
    
    [Test]
    public void White()
    {
        TestUtils.AssertColour(StandardRgb.White, new Ycbcr(235, 128, 128), Tolerance);
    }
}