using System.Collections.Generic;
using NUnit.Framework;
using Wacton.Unicolour.Tests.Utils;

namespace Wacton.Unicolour.Tests;

public class DifferenceTests
{
    private const double Tolerance = 0.00005;
    
    // test data for Ictcp and Jzazbz calculated with white luminance of 100 cd/m², which is used in predefined SDR config
    private static readonly Configuration SdrConfig = new(dynamicRange: DynamicRange.Standard);
    
    // ReSharper disable CollectionNeverQueried.Local - used in test case sources by name
    private static readonly List<(Unicolour reference, Unicolour sample)> ReferenceSamplePairs = [];
    // ReSharper restore CollectionNeverQueried.Local
    
    static DifferenceTests()
    {
        for (var i = 0; i < 100; i++)
        {
            var reference = Rng.Unicolour(ColourSpace.Rgb);
            var sample = Rng.Unicolour(ColourSpace.Rgb);
            ReferenceSamplePairs.Add((reference, sample));
        }
    }
    
    private static readonly TestCaseData[] Cie76TestData =
    [
        new TestCaseData(StandardRgb.Black, StandardRgb.White, 100.000000).SetName("Black · White"),
        new TestCaseData(StandardRgb.Red, StandardRgb.Green, 170.565257).SetName("Red · Green"),
        new TestCaseData(StandardRgb.Green, StandardRgb.Blue, 258.682686).SetName("Green · Blue"),
        new TestCaseData(StandardRgb.Blue, StandardRgb.Red, 176.314083).SetName("Blue · Red"),
        new TestCaseData(StandardRgb.White, StandardRgb.Black, 100.000000).SetName("White · Black"),
        new TestCaseData(StandardRgb.Green, StandardRgb.Red, 170.565257).SetName("Green · Red"),
        new TestCaseData(StandardRgb.Blue, StandardRgb.Green, 258.682686).SetName("Blue · Green"),
        new TestCaseData(StandardRgb.Red, StandardRgb.Blue, 176.314083).SetName("Red · Blue"),
        new TestCaseData(StandardRgb.DeepPink, StandardRgb.DeepPink, 0).SetName("Deep Pink · Deep Pink")
    ];
    
    [TestCaseSource(nameof(Cie76TestData))]
    public void Cie76(Unicolour reference, Unicolour sample, double expectedDelta)
    {
        var delta = reference.Difference(sample, DeltaE.Cie76);
        Assert.That(delta, Is.EqualTo(expectedDelta).Within(Tolerance));
    }

    // ΔE94 is not symmetric
    private static readonly TestCaseData[] Cie94GraphicsTestData =
    [
        new TestCaseData(StandardRgb.Black, StandardRgb.White, 100.000000).SetName("Black · White"),
        new TestCaseData(StandardRgb.Red, StandardRgb.Green, 73.430410).SetName("Red · Green"),
        new TestCaseData(StandardRgb.Green, StandardRgb.Blue, 105.90500).SetName("Green · Blue"),
        new TestCaseData(StandardRgb.Blue, StandardRgb.Red, 61.242091).SetName("Blue · Red"),
        new TestCaseData(StandardRgb.White, StandardRgb.Black, 100.000000).SetName("White · Black"),
        new TestCaseData(StandardRgb.Green, StandardRgb.Red, 68.800069).SetName("Green · Red"),
        new TestCaseData(StandardRgb.Blue, StandardRgb.Green, 100.577051).SetName("Blue · Green"),
        new TestCaseData(StandardRgb.Red, StandardRgb.Blue, 70.580743).SetName("Red · Blue"),
        new TestCaseData(StandardRgb.DeepPink, StandardRgb.DeepPink, 0).SetName("Deep Pink · Deep Pink")
    ];
    
    [TestCaseSource(nameof(Cie94GraphicsTestData))]
    public void Cie94Graphics(Unicolour reference, Unicolour sample, double expectedDelta)
    {
        var delta = reference.Difference(sample, DeltaE.Cie94);
        Assert.That(delta, Is.EqualTo(expectedDelta).Within(0.0005));
    }
    
    // ΔE94 is not symmetric
    private static readonly TestCaseData[] Cie94TextilesTestData =
    [
        new TestCaseData(StandardRgb.Black, StandardRgb.White, 50.000000).SetName("Black · White"),
        new TestCaseData(StandardRgb.Red, StandardRgb.Green, 69.731867).SetName("Red · Green"),
        new TestCaseData(StandardRgb.Green, StandardRgb.Blue, 98.259347).SetName("Green · Blue"),
        new TestCaseData(StandardRgb.Blue, StandardRgb.Red, 61.104684).SetName("Blue · Red"),
        new TestCaseData(StandardRgb.White, StandardRgb.Black, 50.000000).SetName("White · Black"),
        new TestCaseData(StandardRgb.Green, StandardRgb.Red, 64.530477).SetName("Green · Red"),
        new TestCaseData(StandardRgb.Blue, StandardRgb.Green, 92.093048).SetName("Blue · Green"),
        new TestCaseData(StandardRgb.Red, StandardRgb.Blue, 71.003011).SetName("Red · Blue"),
        new TestCaseData(StandardRgb.DeepPink, StandardRgb.DeepPink, 0).SetName("Deep Pink · Deep Pink")
    ];
    
    [TestCaseSource(nameof(Cie94TextilesTestData))]
    public void Cie94Textiles(Unicolour reference, Unicolour sample, double expectedDelta)
    {
        var delta = reference.Difference(sample, DeltaE.Cie94Textiles);
        Assert.That(delta, Is.EqualTo(expectedDelta).Within(Tolerance));
    }

    // apparently not symmetric, according to http://www.brucelindbloom.com/ColorDifferenceCalcHelp.html
    // but I've not come across an asymmetric pair after testing millions of random colours
    private static readonly TestCaseData[] Ciede2000TestData =
    [
        new TestCaseData(StandardRgb.Black, StandardRgb.White, 100.000000).SetName("Black · White"),
        new TestCaseData(StandardRgb.Red, StandardRgb.Green, 86.608245).SetName("Red · Green"),
        new TestCaseData(StandardRgb.Green, StandardRgb.Blue, 83.185881).SetName("Green · Blue"),
        new TestCaseData(StandardRgb.Blue, StandardRgb.Red, 52.881375).SetName("Blue · Red"),
        new TestCaseData(StandardRgb.White, StandardRgb.Black, 100.000000).SetName("White · Black"),
        new TestCaseData(StandardRgb.Green, StandardRgb.Red, 86.608245).SetName("Green · Red"),
        new TestCaseData(StandardRgb.Blue, StandardRgb.Green, 83.185881).SetName("Blue · Green"),
        new TestCaseData(StandardRgb.Red, StandardRgb.Blue, 52.881375).SetName("Red · Blue"),
        new TestCaseData(StandardRgb.DeepPink, StandardRgb.DeepPink, 0).SetName("Deep Pink · Deep Pink"),
        
        // https://github.com/waacton/Unicolour/issues/14
        new TestCaseData(new Unicolour(ColourSpace.Lab, 50, 10, 0), new Unicolour(ColourSpace.Lab, 50, 12, 0), 1.702934).SetName("LAB small difference")
    ];

    [TestCaseSource(nameof(Ciede2000TestData))]
    public void Ciede2000(Unicolour reference, Unicolour sample, double expectedDelta)
    {
        var delta = reference.Difference(sample, DeltaE.Ciede2000);
        Assert.That(delta, Is.EqualTo(expectedDelta).Within(Tolerance));
    }
    
    // Cmc is not symmetric
    private static readonly TestCaseData[] CmcAcceptabilityTestData =
    [
        new TestCaseData(StandardRgb.Black, StandardRgb.White, 195.694716).SetName("Black · White"),
        new TestCaseData(StandardRgb.Red, StandardRgb.Green, 108.449110).SetName("Red · Green"),
        new TestCaseData(StandardRgb.Green, StandardRgb.Blue, 100.565250).SetName("Green · Blue"),
        new TestCaseData(StandardRgb.Blue, StandardRgb.Red, 76.450069).SetName("Blue · Red"),
        new TestCaseData(StandardRgb.White, StandardRgb.Black, 67.480171).SetName("White · Black"),
        new TestCaseData(StandardRgb.Green, StandardRgb.Red, 65.837219).SetName("Green · Red"),
        new TestCaseData(StandardRgb.Blue, StandardRgb.Green, 124.001222).SetName("Blue · Green"),
        new TestCaseData(StandardRgb.Red, StandardRgb.Blue, 109.761942).SetName("Red · Blue"),
        new TestCaseData(StandardRgb.DeepPink, StandardRgb.DeepPink, 0).SetName("Deep Pink · Deep Pink")
    ];
    
    [TestCaseSource(nameof(CmcAcceptabilityTestData))]
    public void CmcAcceptability(Unicolour reference, Unicolour sample, double expectedDelta)
    {
        var delta = reference.Difference(sample, DeltaE.CmcAcceptability);
        Assert.That(delta, Is.EqualTo(expectedDelta).Within(Tolerance));
    }
    
    // Cmc is not symmetric
    private static readonly TestCaseData[] CmcPerceptibilityTestData =
    [
        new TestCaseData(StandardRgb.Black, StandardRgb.White, 97.847358).SetName("Black · White"),
        new TestCaseData(StandardRgb.Red, StandardRgb.Green, 105.146203).SetName("Red · Green"),
        new TestCaseData(StandardRgb.Green, StandardRgb.Blue, 94.630593).SetName("Green · Blue"),
        new TestCaseData(StandardRgb.Blue, StandardRgb.Red, 73.359104).SetName("Blue · Red"),
        new TestCaseData(StandardRgb.White, StandardRgb.Black, 33.740085).SetName("White · Black"),
        new TestCaseData(StandardRgb.Green, StandardRgb.Red, 62.338288).SetName("Green · Red"),
        new TestCaseData(StandardRgb.Blue, StandardRgb.Green, 110.145001).SetName("Blue · Green"),
        new TestCaseData(StandardRgb.Red, StandardRgb.Blue, 108.570712).SetName("Red · Blue"),
        new TestCaseData(StandardRgb.DeepPink, StandardRgb.DeepPink, 0).SetName("Deep Pink · Deep Pink")
    ];
    
    [TestCaseSource(nameof(CmcPerceptibilityTestData))]
    public void CmcPerceptibility(Unicolour reference, Unicolour sample, double expectedDelta)
    {
        var delta = reference.Difference(sample, DeltaE.CmcPerceptibility);
        Assert.That(delta, Is.EqualTo(expectedDelta).Within(Tolerance));
    }
    
    // assumes white luminance of 100
    private static readonly TestCaseData[] ItpTestData =
    [
        new TestCaseData(StandardRgb.Black, StandardRgb.White, 365.816926).SetName("Black · White"),
        new TestCaseData(StandardRgb.Red, StandardRgb.Green, 239.982435).SetName("Red · Green"),
        new TestCaseData(StandardRgb.Green, StandardRgb.Blue, 234.838743).SetName("Green · Blue"),
        new TestCaseData(StandardRgb.Blue, StandardRgb.Red, 322.659678).SetName("Blue · Red"),
        new TestCaseData(StandardRgb.White, StandardRgb.Black, 365.816926).SetName("White · Black"),
        new TestCaseData(StandardRgb.Green, StandardRgb.Red, 239.982435).SetName("Green · Red"),
        new TestCaseData(StandardRgb.Blue, StandardRgb.Green, 234.838743).SetName("Blue · Green"),
        new TestCaseData(StandardRgb.Red, StandardRgb.Blue, 322.659678).SetName("Red · Blue"),
        new TestCaseData(StandardRgb.DeepPink, StandardRgb.DeepPink, 0).SetName("Deep Pink · Deep Pink")
    ];
    
    [TestCaseSource(nameof(ItpTestData))]
    public void Itp(Unicolour reference, Unicolour sample, double expectedDelta)
    {
        reference = reference.ConvertToConfiguration(SdrConfig);
        sample = sample.ConvertToConfiguration(SdrConfig);
        var delta = reference.Difference(sample, DeltaE.Itp);
        Assert.That(delta, Is.EqualTo(expectedDelta).Within(Tolerance));
    }
    
    // assumes white luminance of 100
    private static readonly TestCaseData[] ZTestData =
    [
        new TestCaseData(StandardRgb.Black, StandardRgb.White, 0.167174).SetName("Black · White"),
        new TestCaseData(StandardRgb.Red, StandardRgb.Green, 0.195524).SetName("Red · Green"),
        new TestCaseData(StandardRgb.Green, StandardRgb.Blue, 0.271571).SetName("Green · Blue"),
        new TestCaseData(StandardRgb.Blue, StandardRgb.Red, 0.281457).SetName("Blue · Red"),
        new TestCaseData(StandardRgb.White, StandardRgb.Black, 0.167174).SetName("White · Black"),
        new TestCaseData(StandardRgb.Green, StandardRgb.Red, 0.195524).SetName("Green · Red"),
        new TestCaseData(StandardRgb.Blue, StandardRgb.Green, 0.271571).SetName("Blue · Green"),
        new TestCaseData(StandardRgb.Red, StandardRgb.Blue, 0.281457).SetName("Red · Blue"),
        new TestCaseData(StandardRgb.DeepPink, StandardRgb.DeepPink, 0).SetName("Deep Pink · Deep Pink")
    ];
    
    [TestCaseSource(nameof(ZTestData))]
    public void Z(Unicolour reference, Unicolour sample, double expectedDelta)
    {
        reference = reference.ConvertToConfiguration(SdrConfig);
        sample = sample.ConvertToConfiguration(SdrConfig);
        var delta = reference.Difference(sample, DeltaE.Z);
        Assert.That(delta, Is.EqualTo(expectedDelta).Within(Tolerance));
    }

    private static readonly TestCaseData[] HyabTestData =
    [
        new TestCaseData(StandardRgb.Black, StandardRgb.White, 100.000000).SetName("Black · White"),
        new TestCaseData(StandardRgb.Red, StandardRgb.Green, 201.534889).SetName("Red · Green"),
        new TestCaseData(StandardRgb.Green, StandardRgb.Blue, 308.110214).SetName("Green · Blue"),
        new TestCaseData(StandardRgb.Blue, StandardRgb.Red, 196.009473).SetName("Blue · Red"),
        new TestCaseData(StandardRgb.White, StandardRgb.Black, 100.000000).SetName("White · Black"),
        new TestCaseData(StandardRgb.Green, StandardRgb.Red, 201.534889).SetName("Green · Red"),
        new TestCaseData(StandardRgb.Blue, StandardRgb.Green, 308.110214).SetName("Blue · Green"),
        new TestCaseData(StandardRgb.Red, StandardRgb.Blue, 196.009473).SetName("Red · Blue"),
        new TestCaseData(StandardRgb.DeepPink, StandardRgb.DeepPink, 0).SetName("Deep Pink · Deep Pink")
    ];
    
    [TestCaseSource(nameof(HyabTestData))]
    public void Hyab(Unicolour reference, Unicolour sample, double expectedDelta)
    {
        var delta = reference.Difference(sample, DeltaE.Hyab);
        Assert.That(delta, Is.EqualTo(expectedDelta).Within(Tolerance));
    }
    
    private static readonly TestCaseData[] OkTestData =
    [
        new TestCaseData(StandardRgb.Black, StandardRgb.White, 1.000000).SetName("Black · White"),
        new TestCaseData(StandardRgb.Red, StandardRgb.Green, 0.519813).SetName("Red · Green"),
        new TestCaseData(StandardRgb.Green, StandardRgb.Blue, 0.673372).SetName("Green · Blue"),
        new TestCaseData(StandardRgb.Blue, StandardRgb.Red, 0.537090).SetName("Blue · Red"),
        new TestCaseData(StandardRgb.White, StandardRgb.Black, 1.000000).SetName("White · Black"),
        new TestCaseData(StandardRgb.Green, StandardRgb.Red, 0.519813).SetName("Green · Red"),
        new TestCaseData(StandardRgb.Blue, StandardRgb.Green, 0.673372).SetName("Blue · Green"),
        new TestCaseData(StandardRgb.Red, StandardRgb.Blue, 0.537090).SetName("Red · Blue"),
        new TestCaseData(StandardRgb.DeepPink, StandardRgb.DeepPink, 0).SetName("Deep Pink · Deep Pink")
    ];
    
    [TestCaseSource(nameof(OkTestData))]
    public void Ok(Unicolour reference, Unicolour sample, double expectedDelta)
    {
        var delta = reference.Difference(sample, DeltaE.Ok);
        Assert.That(delta, Is.EqualTo(expectedDelta).Within(Tolerance));
    }
    
    private static readonly TestCaseData[] Ok2TestData =
    [
        new TestCaseData(StandardRgb.Black, StandardRgb.White, 1.000000).SetName("Black · White"),
        new TestCaseData(StandardRgb.Red, StandardRgb.Green, 0.954043).SetName("Red · Green"),
        new TestCaseData(StandardRgb.Green, StandardRgb.Blue, 1.139506).SetName("Green · Blue"),
        new TestCaseData(StandardRgb.Blue, StandardRgb.Red, 1.030046).SetName("Blue · Red"),
        new TestCaseData(StandardRgb.White, StandardRgb.Black, 1.000000).SetName("White · Black"),
        new TestCaseData(StandardRgb.Green, StandardRgb.Red, 0.954043).SetName("Green · Red"),
        new TestCaseData(StandardRgb.Blue, StandardRgb.Green, 1.139506).SetName("Blue · Green"),
        new TestCaseData(StandardRgb.Red, StandardRgb.Blue, 1.030046).SetName("Red · Blue"),
        new TestCaseData(StandardRgb.DeepPink, StandardRgb.DeepPink, 0).SetName("Deep Pink · Deep Pink")
    ];
    
    [TestCaseSource(nameof(Ok2TestData))]
    public void Ok2(Unicolour reference, Unicolour sample, double expectedDelta)
    {
        var delta = reference.Difference(sample, DeltaE.Ok2);
        Assert.That(delta, Is.EqualTo(expectedDelta).Within(Tolerance));
    }
    
    private static readonly TestCaseData[] Okr2TestData =
    [
        new TestCaseData(StandardRgb.Black, StandardRgb.White, 1.000000).SetName("Black · White"),
        new TestCaseData(StandardRgb.Red, StandardRgb.Green, 0.964234).SetName("Red · Green"),
        new TestCaseData(StandardRgb.Green, StandardRgb.Blue, 1.164118).SetName("Green · Blue"),
        new TestCaseData(StandardRgb.Blue, StandardRgb.Red, 1.03472).SetName("Blue · Red"),
        new TestCaseData(StandardRgb.White, StandardRgb.Black, 1.000000).SetName("White · Black"),
        new TestCaseData(StandardRgb.Green, StandardRgb.Red, 0.964234).SetName("Green · Red"),
        new TestCaseData(StandardRgb.Blue, StandardRgb.Green, 1.164118).SetName("Blue · Green"),
        new TestCaseData(StandardRgb.Red, StandardRgb.Blue, 1.03472).SetName("Red · Blue"),
        new TestCaseData(StandardRgb.DeepPink, StandardRgb.DeepPink, 0).SetName("Deep Pink · Deep Pink")
    ];
    
    [TestCaseSource(nameof(Okr2TestData))]
    public void Okr2(Unicolour reference, Unicolour sample, double expectedDelta)
    {
        var delta = reference.Difference(sample, DeltaE.Okr2);
        Assert.That(delta, Is.EqualTo(expectedDelta).Within(Tolerance));
    }
    
    private static readonly TestCaseData[] Cam02TestData =
    [
        new TestCaseData(StandardRgb.Black, StandardRgb.White, 100.024844).SetName("Black · White"),
        new TestCaseData(StandardRgb.Red, StandardRgb.Green, 76.105436).SetName("Red · Green"),
        new TestCaseData(StandardRgb.Green, StandardRgb.Blue, 92.321874).SetName("Green · Blue"),
        new TestCaseData(StandardRgb.Blue, StandardRgb.Red, 84.119853).SetName("Blue · Red"),
        new TestCaseData(StandardRgb.White, StandardRgb.Black, 100.024844).SetName("White · Black"),
        new TestCaseData(StandardRgb.Green, StandardRgb.Red, 76.105436).SetName("Green · Red"),
        new TestCaseData(StandardRgb.Blue, StandardRgb.Green, 92.321874).SetName("Blue · Green"),
        new TestCaseData(StandardRgb.Red, StandardRgb.Blue, 84.119853).SetName("Red · Blue"),
        new TestCaseData(StandardRgb.DeepPink, StandardRgb.DeepPink, 0).SetName("Deep Pink · Deep Pink")
    ];
    
    [TestCaseSource(nameof(Cam02TestData))]
    public void Cam02(Unicolour reference, Unicolour sample, double expectedDelta)
    {
        var delta = reference.Difference(sample, DeltaE.Cam02);
        Assert.That(delta, Is.EqualTo(expectedDelta).Within(Tolerance));
    }
    
    private static readonly TestCaseData[] Cam16TestData =
    [
        new TestCaseData(StandardRgb.Black, StandardRgb.White, 25.661622).SetName("Black · White"),
        new TestCaseData(StandardRgb.Red, StandardRgb.Green, 22.523082).SetName("Red · Green"),
        new TestCaseData(StandardRgb.Green, StandardRgb.Blue, 24.596320).SetName("Green · Blue"),
        new TestCaseData(StandardRgb.Blue, StandardRgb.Red, 20.689226).SetName("Blue · Red"),
        new TestCaseData(StandardRgb.White, StandardRgb.Black, 25.661622).SetName("White · Black"),
        new TestCaseData(StandardRgb.Green, StandardRgb.Red, 22.523082).SetName("Green · Red"),
        new TestCaseData(StandardRgb.Blue, StandardRgb.Green, 24.596320).SetName("Blue · Green"),
        new TestCaseData(StandardRgb.Red, StandardRgb.Blue, 20.689226).SetName("Red · Blue"),
        new TestCaseData(StandardRgb.DeepPink, StandardRgb.DeepPink, 0).SetName("Deep Pink · Deep Pink")
    ];
    
    [TestCaseSource(nameof(Cam16TestData))]
    public void Cam16(Unicolour reference, Unicolour sample, double expectedDelta)
    {
        var delta = reference.Difference(sample, DeltaE.Cam16);
        Assert.That(delta, Is.EqualTo(expectedDelta).Within(Tolerance));
    }
    
    [Test, Combinatorial]
    public void RandomSymmetric(
        [Values(DeltaE.Cie76, DeltaE.Ciede2000, DeltaE.Itp, DeltaE.Z, DeltaE.Hyab, DeltaE.Ok, DeltaE.Ok2, DeltaE.Okr2, DeltaE.Cam02, DeltaE.Cam16)] DeltaE deltaE, 
        [ValueSource(nameof(ReferenceSamplePairs))] (Unicolour reference, Unicolour sample) pair)
    {
        var reference = pair.reference;
        var sample = pair.sample;
        Assert.That(reference.Difference(sample, deltaE), Is.EqualTo(sample.Difference(reference, deltaE)));
    }

    [Test]
    public void DifferentConfigs()
    {
        var redD65 = new Unicolour(TestUtils.D65Config, ColourSpace.Rgb, 1, 0, 0);
        var redD50 = new Unicolour(TestUtils.D50Config, ColourSpace.Rgb, 1, 0, 0);
        var difference = redD65.Difference(redD50, DeltaE.Ciede2000);
        Assert.That(difference, Is.Zero);
    }
    
    [TestCase(DeltaE.Cie76, ColourSpace.Lab)]
    [TestCase(DeltaE.Cie94, ColourSpace.Lab)]
    [TestCase(DeltaE.Cie94Textiles, ColourSpace.Lab)]
    [TestCase(DeltaE.Ciede2000, ColourSpace.Lab)]
    [TestCase(DeltaE.CmcAcceptability, ColourSpace.Lab)]
    [TestCase(DeltaE.CmcPerceptibility, ColourSpace.Lab)]
    [TestCase(DeltaE.Itp, ColourSpace.Ictcp)]
    [TestCase(DeltaE.Z, ColourSpace.Jzczhz)]
    [TestCase(DeltaE.Hyab, ColourSpace.Lab)]
    [TestCase(DeltaE.Ok, ColourSpace.Oklab)]
    [TestCase(DeltaE.Ok2, ColourSpace.Oklab)]
    [TestCase(DeltaE.Okr2, ColourSpace.Oklrab)]
    [TestCase(DeltaE.Cam02, ColourSpace.Cam02Ucs)]
    [TestCase(DeltaE.Cam16, ColourSpace.Cam16Ucs)]
    public void AssertNotNumberDeltas(DeltaE deltaE, ColourSpace colourSpace)
    {
        var colour = new Unicolour(colourSpace, double.NaN, double.NaN, double.NaN);
        var delta = colour.Difference(colour, deltaE);
        Assert.That(delta, Is.NaN);
    }
}