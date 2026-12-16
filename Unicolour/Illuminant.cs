namespace Wacton.Unicolour;

public class Illuminant
{
    public static readonly Illuminant A = new(Spd.A, $"Illuminant {nameof(A)}", isPredefined: true);
    public static readonly Illuminant C = new(Spd.C, $"Illuminant {nameof(C)}", isPredefined: true);
    public static readonly Illuminant D50 = new(Spd.D50, $"Illuminant {nameof(D50)}", isPredefined: true);
    public static readonly Illuminant D55 = new(Spd.D55, $"Illuminant {nameof(D55)}", isPredefined: true);
    public static readonly Illuminant D65 = new(Spd.D65, $"Illuminant {nameof(D65)}", isPredefined: true);
    public static readonly Illuminant D75 = new(Spd.D75, $"Illuminant {nameof(D75)}", isPredefined: true);
    public static readonly Illuminant E = new(Spd.E, $"Illuminant {nameof(E)}", isPredefined: true);
    public static readonly Illuminant F2 = new(Spd.F2, $"Illuminant {nameof(F2)}", isPredefined: true);
    public static readonly Illuminant F7 = new(Spd.F7, $"Illuminant {nameof(F7)}", isPredefined: true);
    public static readonly Illuminant F11 = new(Spd.F11, $"Illuminant {nameof(F11)}", isPredefined: true);
    
    public string Name { get; }
    private bool IsPredefined { get; }
    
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
            var lookupKey = (this, observer);
            return WhitePoint.PredefinedAstm[lookupKey];
        }
        
        // if either illuminant or observer is not predefined, white point needs to be calculated
        var (x, y, z) = Xyz.FromSpd(Spd!, observer);
        return new WhitePoint(x, y, z);
    }
    
    public override string ToString() => Name;
}