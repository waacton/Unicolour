using NUnit.Framework;
using Wacton.Unicolour.Tests.Utils;

namespace Wacton.Unicolour.Tests;

public class KnownIctcpTests
{
    private const double Tolerance = 0.0005;
    
    [Test]
    public void Red()
    {
        TestUtils.AssertColour(StandardRgb.Red, new Ictcp(0.42785, -0.11574, 0.2788), Tolerance);
    }
    
    [Test]
    public void Green()
    {
        TestUtils.AssertColour(StandardRgb.Green, new Ictcp(0.53975, -0.28121, -0.04946), Tolerance);
    }
    
    [Test]
    public void Blue()
    {
        TestUtils.AssertColour(StandardRgb.Blue, new Ictcp(0.35607, 0.26914, -0.16143), Tolerance);
    }
    
    [Test]
    public void Black()
    {
        TestUtils.AssertColour(StandardRgb.Black, new Ictcp(0.00000, 0.00000, 0.00000), Tolerance);
    }
    
    [Test]
    public void White()
    {
        TestUtils.AssertColour(StandardRgb.White, new Ictcp(0.58069, 0.00000, 0.00000), Tolerance);
    }
}