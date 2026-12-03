using NUnit.Framework;
using Wacton.Unicolour.Tests.Utils;

namespace Wacton.Unicolour.Tests;

public class KnownYiqTests
{
    private const double Tolerance = 0.0000005; 
    
    [Test]
    public void Red()
    {
        TestUtils.AssertColour(StandardRgb.Red, new Yiq(0.299, 0.595081, 0.211008), Tolerance);
    }
    
    [Test]
    public void Green()
    {
        TestUtils.AssertColour(StandardRgb.Green, new Yiq(0.587, -0.273875, -0.522286), Tolerance);
    }
    
    [Test]
    public void Blue()
    {
        TestUtils.AssertColour(StandardRgb.Blue, new Yiq(0.114, -0.321205, 0.311277), Tolerance);
    }
    
    [Test]
    public void Black()
    {
        TestUtils.AssertColour(StandardRgb.Black, new Yiq(0.0, 0.0, 0.0), Tolerance);
    }
    
    [Test]
    public void White()
    {
        TestUtils.AssertColour(StandardRgb.White, new Yiq(1.0, 0.0, 0.0), Tolerance);
    }
}