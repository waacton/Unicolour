namespace Wacton.Unicolour;

public class Observer
{
    internal const string NameDegree2 = "1931 2\u00b0 Observer";
    internal const string NameDegree10 = "1964 10\u00b0 Observer";
    
    public static Observer Degree2 => field ??= new(Cmf.Degree2, NameDegree2, isPredefined: true);
    public static Observer Degree10 => field ??= new(Cmf.Degree10, NameDegree10, isPredefined: true);
    
    public string Name { get; }
    internal bool IsPredefined { get; }

    private readonly Cmf cmf;
    public Observer(Cmf cmf, string name = Utils.Unnamed) : this(cmf, name, isPredefined: false) {}
    private Observer(Cmf cmf, string name = Utils.Unnamed, bool isPredefined = false)
    {
        this.cmf = cmf;
        Name = name;
        IsPredefined = isPredefined;
    }
    
    internal double ColourMatchX(int wavelength) => cmf[wavelength].x;
    internal double ColourMatchY(int wavelength) => cmf[wavelength].y;
    internal double ColourMatchZ(int wavelength) => cmf[wavelength].z;
    
    public override string ToString() => Name;
}