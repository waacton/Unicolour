using NUnit.Framework;
using Wacton.Unicolour.Tests.Utils;

namespace Wacton.Unicolour.Tests;

public class GamutMapChromaReductionTests
{
    private const double Tolerance = 0.00000000001;
    
    [Test] // https://www.w3.org/TR/css-color-4/#GM-chroma
    public void YellowOutOfGamut()
    {
        var displayP3 = new Unicolour(new Configuration(RgbConfiguration.DisplayP3), ColourSpace.Rgb, 1, 1, 0);
        Assert.That(displayP3.IsInRgbGamut, Is.True);
        TestUtils.AssertColour(displayP3, new Rgb(1, 1, 0), 0.00005);
        TestUtils.AssertColour(displayP3, new Oklch(0.96476, 0.24503, 110.23), 0.00005);
        
        var gamutMappedDisplayP3 = displayP3.MapToRgbGamut();
        Assert.That(gamutMappedDisplayP3, Is.EqualTo(displayP3));
        Assert.That(gamutMappedDisplayP3.IsInRgbGamut, Is.True);
        
        var standardRgb = displayP3.ConvertToConfiguration(new Configuration(RgbConfiguration.StandardRgb));
        Assert.That(standardRgb.IsInRgbGamut, Is.False);
        TestUtils.AssertColour(standardRgb, new Rgb(1, 1, -0.3463), 0.00005);
        TestUtils.AssertColour(standardRgb, new Oklch(0.96476, 0.24503, 110.23), 0.00005);
        Assert.That(standardRgb.Oklch.C, Is.EqualTo(0.245).Within(0.005));
        
        var gamutMappedStandardRgb = standardRgb.MapToRgbGamut();
        Assert.That(gamutMappedStandardRgb.IsInRgbGamut, Is.True);
        Assert.That(gamutMappedStandardRgb.Oklch.C, Is.EqualTo(0.210).Within(0.005));
    }
    
    [Test] // https://www.w3.org/TR/css-color-4/#css-gamut-mapping
    public void OrangeOutOfGamut1()
    {
        var displayP3 = new Unicolour(new Configuration(RgbConfiguration.DisplayP3), ColourSpace.Rgb, 1.1, 0.4, 0.2);
        Assert.That(displayP3.IsInRgbGamut, Is.False);
        
        var displayP3Mapped = displayP3.MapToRgbGamut();
        Assert.That(displayP3Mapped.IsInRgbGamut, Is.True);
        TestUtils.AssertColour(displayP3Mapped, new Rgb(1, 0.473, 0.314), 0.0005);
    }
    
    [Test] // https://www.w3.org/TR/css-color-4/#css-gamut-mapping
    public void OrangeOutOfGamut2()
    {
        var displayP3 = new Unicolour(new Configuration(RgbConfiguration.DisplayP3), ColourSpace.Oklch, 0.76, 0.27, 60);
        Assert.That(displayP3.IsInRgbGamut, Is.False);
        TestUtils.AssertColour(displayP3, new Rgb(1.062, 0.4954, -0.3115), 0.0005);
        
        var displayP3Mapped = displayP3.MapToRgbGamut();
        Assert.That(displayP3Mapped.IsInRgbGamut, Is.True);
        TestUtils.AssertColour(displayP3Mapped, new Rgb(1, 0.546, 0), 0.0005);
    }
    
    [TestCase(1.0, 0, 0)]
    [TestCase(1.00000000001, 0, 0)]
    public void MaxLightness(double l, double c, double h)
    {
        var white = new Unicolour(ColourSpace.Oklch, l, c, h);
        var gamutMapped = white.MapToRgbGamut();
        TestUtils.AssertColour(gamutMapped, new Rgb(1, 1, 1), Tolerance);
    }
    
    [TestCase(0, 0, 0)]
    [TestCase(-0.00000000001, 0, 0)]
    public void MinLightness(double l, double c, double h)
    {
        var white = new Unicolour(ColourSpace.Oklch, l, c, h);
        var gamutMapped = white.MapToRgbGamut();
        TestUtils.AssertColour(gamutMapped, new Rgb(0, 0, 0), Tolerance);
    }

    [TestCase]
    public void NoChromaInGamut()
    {
        // OKLCH without chroma isn't processed by the gamut mapping algorithm (chroma is already considered to be converged, can't go lower)
        // OKLCH (0.5, 0, 0) corresponds to an in-gamut sRGB (0.39, 0.39, 0.39), so make sure that original RGB is returned
        var original = new Unicolour(ColourSpace.Oklch, 0.5, 0, 0);
        var gamutMapped = original.MapToRgbGamut();
        Assert.That(original.IsInRgbGamut, Is.True);
        Assert.That(gamutMapped.IsInRgbGamut, Is.True);
        TestUtils.AssertTriplet(gamutMapped.Rgb, original.Rgb, Tolerance);
    }
    
    [TestCase]
    public void NoChromaOutOfGamut()
    {
        // OKLCH without chroma isn't processed by the gamut mapping algorithm (chroma is already considered to be converged, can't go lower)
        // OKLCH (0.99999999, 0, 0) corresponds to an out-of-gamut RGB (0.999999956, 0.999999995, 1.000000102)
        // so make sure RGB is brought into gamut anyway
        var original = new Unicolour(ColourSpace.Oklch, 0.99999999, 0, 0);
        var gamutMapped = original.MapToRgbGamut();
        Assert.That(original.IsInRgbGamut, Is.False);
        Assert.That(gamutMapped.IsInRgbGamut, Is.True);
    }
    
    [Test]
    public void NegativeChroma()
    {
        var original = new Unicolour(ColourSpace.Oklch, 0.5, -0.5, 180);
        var gamutMapped = original.MapToRgbGamut();
        Assert.That(gamutMapped.Rgb.IsInGamut, Is.True);
        TestUtils.AssertTriplet(gamutMapped.Rgb, original.Rgb.Clipped, Tolerance);
    }

    [TestCase(double.PositiveInfinity)]
    [TestCase(double.NaN)]
    public void ChromaCannotConverge(double chroma)
    {
        var original = new Unicolour(ColourSpace.Oklch, 0.5, chroma, 180);
        Assert.DoesNotThrow(() => original.MapToRgbGamut());
    }
    
    [Test]
    public void NegativeHue()
    {
        var original = new Unicolour(ColourSpace.Oklch, 0.5, 0.1, -180);
        var gamutMapped = original.MapToRgbGamut();
        Assert.That(gamutMapped.Rgb.IsInGamut, Is.True);
        TestUtils.AssertTriplet(gamutMapped.Rgb, original.Rgb.Clipped, 0.0001);
    }
    
    /* search result that is in gamut before being clipped is hard to come by */
    [TestCase(ColourSpace.Oklch, 0.495275659305237, 0.23728554321306156, 320.367400932029)]
    [TestCase(ColourSpace.Rgb, 0.5981, -0.0003, 0.6961)]
    public void ResultInGamutNotClipped(ColourSpace colourSpace, double first, double second, double third)
    {
        var original = new Unicolour(colourSpace, first, second, third);
        var gamutMapped = original.MapToRgbGamut();
        Assert.That(gamutMapped.IsInRgbGamut, Is.True);
    }
}