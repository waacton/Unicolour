using NUnit.Framework;
using Wacton.Unicolour.Tests.Utils;

namespace Wacton.Unicolour.Tests;

public class KnownYuvTests
{
    private const double Tolerance = 0.0000005; 
    
    [Test]
    public void Red()
    {
        TestUtils.AssertColour(StandardRgb.Red, new Yuv(0.299, -0.147138, 0.614), Tolerance);
    }
    
    [Test]
    public void Green()
    {
        TestUtils.AssertColour(StandardRgb.Green, new Yuv(0.587, -0.288862, -0.514148), Tolerance);
    }
    
    [Test]
    public void Blue()
    {
        TestUtils.AssertColour(StandardRgb.Blue, new Yuv(0.114, 0.436, -0.099852), Tolerance);
    }
    
    [Test]
    public void Black()
    {
        TestUtils.AssertColour(StandardRgb.Black, new Yuv(0.0, 0.0, 0.0), Tolerance);
    }
    
    [Test]
    public void White()
    {
        TestUtils.AssertColour(StandardRgb.White, new Yuv(1.0, 0.0, 0.0), Tolerance);
    }
}