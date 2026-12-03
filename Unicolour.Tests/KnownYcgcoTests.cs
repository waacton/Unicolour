using NUnit.Framework;
using Wacton.Unicolour.Tests.Utils;

namespace Wacton.Unicolour.Tests;

public class KnownYcgcoTests
{
    private const double Tolerance = 0.0000005; 
    
    [Test]
    public void Red()
    {
        TestUtils.AssertColour(StandardRgb.Red, new Ycgco(0.25, -0.25, 0.5), Tolerance);
    }
    
    [Test]
    public void Green()
    {
        TestUtils.AssertColour(StandardRgb.Green, new Ycgco(0.5, 0.5, 0), Tolerance);
    }
    
    [Test]
    public void Blue()
    {
        TestUtils.AssertColour(StandardRgb.Blue, new Ycgco(0.25, -0.25, -0.5), Tolerance);
    }
    
    [Test]
    public void Black()
    {
        TestUtils.AssertColour(StandardRgb.Black, new Ycgco(0.0, 0.0, 0.0), Tolerance);
    }
    
    [Test]
    public void White()
    {
        TestUtils.AssertColour(StandardRgb.White, new Ycgco(1.0, 0.0, 0.0), Tolerance);
    }
}