namespace Wacton.Unicolour;

public class Illuminant
{
    internal const string NameA = "Illuminant A";
    internal const string NameC = "Illuminant C";
    internal const string NameD50 = "Illuminant D50";
    internal const string NameD55 = "Illuminant D55";
    internal const string NameD65 = "Illuminant D65";
    internal const string NameD75 = "Illuminant D75";
    internal const string NameE = "Illuminant E";
    internal const string NameF2 = "Illuminant F2";
    internal const string NameF7 = "Illuminant F7";
    internal const string NameF11 = "Illuminant F11";
    
    public static Illuminant A => field ??= new(Spd.A, NameA, isPredefined: true);
    public static Illuminant C => field ??= new(Spd.C, NameC, isPredefined: true);
    public static Illuminant D50 => field ??= new(Spd.D50, NameD50, isPredefined: true);
    public static Illuminant D55 => field ??= new(Spd.D55, NameD55, isPredefined: true);
    public static Illuminant D65 => field ??= new(Spd.D65, NameD65, isPredefined: true);
    public static Illuminant D75 => field ??= new(Spd.D75, NameD75, isPredefined: true);
    public static Illuminant E => field ??= new(Spd.E, NameE, isPredefined: true);
    public static Illuminant F2 => field ??= new(Spd.F2, NameF2, isPredefined: true);
    public static Illuminant F7 => field ??= new(Spd.F7, NameF7, isPredefined: true);
    public static Illuminant F11 => field ??= new(Spd.F11, NameF11, isPredefined: true);
    
    public string Name { get; }
    internal bool IsPredefined { get; }

    internal Spd? Spd { get; }
    public Illuminant(Spd spd, string name = Utils.Unnamed) : this(spd, name, isPredefined: false) { }
    private Illuminant(Spd spd, string name, bool isPredefined = false)
    {
        Spd = spd;
        Name = name;
        IsPredefined = isPredefined;
    }
    
    // allows white point to be defined explicitly, not relative to an observer
    private readonly WhitePoint? whitePoint;
    public Illuminant(WhitePoint whitePoint, string name = Utils.Unnamed)
    {
        this.whitePoint = whitePoint;
        Name = name;
        IsPredefined = false;
    }
    
    public WhitePoint GetWhitePoint(Observer observer)
    {
        // if white point is defined explicitly, observer is not relevant
        if (whitePoint != null) return whitePoint;

        // if white point for illuminant/observer pair is predefined, use that, no need to calculate
        if (IsPredefined && observer.IsPredefined)
        {
            var lookupKey = (Name, observer.Name);
            return WhitePoint.Predefined[lookupKey];
        }
        
        // if either illuminant or observer is not predefined, white point needs to be calculated
        var (x, y, z) = Xyz.FromSpd(Spd!, observer);
        return new WhitePoint(x, y, z);
    }
    
    public override string ToString() => Name;
}