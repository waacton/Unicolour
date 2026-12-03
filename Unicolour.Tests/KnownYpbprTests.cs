using NUnit.Framework;
using Wacton.Unicolour.Tests.Utils;

namespace Wacton.Unicolour.Tests;

public class KnownYpbprTests
{
    private const double Tolerance = 0.0000005; 
    
    [Test]
    public void Red()
    {
        TestUtils.AssertColour(StandardRgb.Red, new Ypbpr(0.299, -0.168736, 0.5), Tolerance);
    }
    
    [Test]
    public void Green()
    {
        TestUtils.AssertColour(StandardRgb.Green, new Ypbpr(0.587, -0.331264, -0.418688), Tolerance);
    }
    
    [Test]
    public void Blue()
    {
        TestUtils.AssertColour(StandardRgb.Blue, new Ypbpr(0.114, 0.5, -0.081312), Tolerance);
    }
    
    [Test]
    public void Black()
    {
        TestUtils.AssertColour(StandardRgb.Black, new Ypbpr(0.0, 0.0, 0.0), Tolerance);
    }
    
    [Test]
    public void White()
    {
        TestUtils.AssertColour(StandardRgb.White, new Ypbpr(1.0, 0.0, 0.0), Tolerance);
    }
}