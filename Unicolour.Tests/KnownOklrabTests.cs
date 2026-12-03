using NUnit.Framework;
using Wacton.Unicolour.Tests.Utils;

namespace Wacton.Unicolour.Tests;

public class KnownOkrlabTests
{
    private const double Tolerance = 0.000005;
    
    [Test]
    public void Red()
    {
        TestUtils.AssertColour(StandardRgb.Red, new Oklrab(0.56808, 0.22486306106597398, 0.1258462985307351), Tolerance);
    }
    
    [Test]
    public void Green()
    {
        TestUtils.AssertColour(StandardRgb.Green, new Oklrab(0.84453, -0.23388757418790818, 0.17949847989672985), Tolerance);
    }
    
    [Test]
    public void Blue()
    {
        TestUtils.AssertColour(StandardRgb.Blue, new Oklrab(0.36657, -0.03245698416876397, -0.3115281476783751), Tolerance);
    }
    
    [Test]
    public void Black()
    {
        TestUtils.AssertColour(StandardRgb.Black, new Oklrab(0.0, 0.0, 0.0), Tolerance);
    }
    
    [Test]
    public void White()
    {
        TestUtils.AssertColour(StandardRgb.White, new Oklrab(1.0, 0.0, 0.0), Tolerance);
    }
    
    [Test]
    public void Grey()
    {
        TestUtils.AssertColour(StandardRgb.Grey, new Oklrab(0.53376, 4.842454215392422e-11, 2.2296533230825588e-8), Tolerance);
    }
}