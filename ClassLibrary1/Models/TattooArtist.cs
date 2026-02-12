using ClassLibrary1.Complex;

namespace ClassLibrary1.Models;

[Serializable]
public class TattooArtist
{
    // CLASS EXTENT
    private static List<TattooArtist> _extent = new();

    // Mandatory attributes
    private string _name = string.Empty;
    public required string Name
    {
        get => _name;
        set
        {
            ArgumentException.ThrowIfNullOrWhiteSpace(value);
            _name = value.Trim();
        }
    }

    private string _surname = string.Empty;
    public required string Surname
    {
        get => _surname;
        set
        {
            ArgumentException.ThrowIfNullOrWhiteSpace(value);
            _surname = value.Trim();
        }
    }

    private double _hourlyRate;
    public required double HourlyRate
    {
        get => _hourlyRate;
        set
        {
            ArgumentOutOfRangeException.ThrowIfNegativeOrZero(value);
            _hourlyRate = value;
        }
    }

    private int _hoursWorked;
    public int HoursWorked
    {
        get => _hoursWorked;
        set
        {
            ArgumentOutOfRangeException.ThrowIfNegative(value);
            _hoursWorked = value;
        }
    }

    // COMPLEX ATTRIBUTE - DateTime
    public required DateTime HiredDate { get; set; }

    // COMPLEX ATTRIBUTE - Custom class  
    private Address _address = null!;
    public required Address Address
    {
        get => _address;
        set
        {
            ArgumentNullException.ThrowIfNull(value);
            _address = value;
        }
    }

    // CLASS ATTRIBUTE
    private static readonly double MinHourlyRate = 60.00;

    // OPTIONAL ATTRIBUTE
    public double? Tip { get; set; }

    // MULTIVALUE ATTRIBUTE
    private readonly string[] _specializations = new string[3];
    private int _specializationCount;

    public TattooArtist()
    {
        _extent.Add(this);
    }

    public void AddSpecialization(string specialization)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(specialization);
        
        if (_specializationCount >= _specializations.Length)
            throw new InvalidOperationException($"Max {_specializations.Length} specializations");
        
        _specializations[_specializationCount++] = specialization.Trim();
    }

    public string[] GetSpecializations() => _specializations[.._specializationCount];

    // DERIVED ATTRIBUTE
    public double GetSalary()
    {
        var rate = Math.Max(_hourlyRate, MinHourlyRate);
        return (_hoursWorked * rate) + (Tip ?? 0);
    }
    
    // CLASS METHOD
    public static TattooArtist? GetTopEarner()
    {
        if (_extent.Count == 0) return null;
        TattooArtist top = _extent[0];
        foreach (var artist in _extent)
        {
            if (artist.GetSalary() > top.GetSalary())
                top = artist;
        }
        return top;
    }

    // STATIC EXTENT METHODS
    public static IReadOnlyList<TattooArtist> GetExtent() => _extent.AsReadOnly();
    public static int GetExtentCount() => _extent.Count;
    public static void ClearExtent() => _extent.Clear();

    // METHOD OVERLOAD
    public double GetMonthlySalary() => GetSalary();

    public double GetMonthlySalary(double bonusPercent)
    {
        ArgumentOutOfRangeException.ThrowIfNegative(bonusPercent);
        return GetSalary() * (1 + bonusPercent / 100);
    }

    public override string ToString() =>
        $"{Name} {Surname} - ${HourlyRate}/hr - {string.Join(", ", GetSpecializations())}";

    public static void Save(string path = "artists.dat")
    {
        using var fs = new FileStream(path, FileMode.Create);
        using var w = new BinaryWriter(fs);
        
        w.Write(_extent.Count);
        foreach (var a in _extent)
            a.Write(w);
    }

    public static void Load(string path = "artists.dat")
    {
        if (!File.Exists(path)) return;

        _extent.Clear();
        
        using var fs = new FileStream(path, FileMode.Open);
        using var r = new BinaryReader(fs);
        
        var count = r.ReadInt32();
        for (int i = 0; i < count; i++)
            Read(r);
    }

    private void Write(BinaryWriter w)
    {
        w.Write(Name);
        w.Write(Surname);
        w.Write(HourlyRate);
        w.Write(HoursWorked);
        w.Write(HiredDate.ToBinary());
        w.Write(Address.Street);
        w.Write(Address.BuildingNumber);
        w.Write(Address.City);
        w.Write(Address.PostalCode);
        w.Write(Address.Country);
        w.Write(Tip.HasValue);
        if (Tip.HasValue) w.Write(Tip.Value);
        w.Write(_specializationCount);
        for (int i = 0; i < _specializationCount; i++)
            w.Write(_specializations[i]);
    }

    private static void Read(BinaryReader r)
    {
        var a = new TattooArtist
        {
            Name = r.ReadString(),
            Surname = r.ReadString(),
            HourlyRate = r.ReadDouble(),
            HoursWorked = r.ReadInt32(),
            HiredDate = DateTime.FromBinary(r.ReadInt64()),
            Address = new(
                r.ReadString(), r.ReadString(),
                r.ReadString(), r.ReadString(), r.ReadString()
            )
        };

        if (r.ReadBoolean()) a.Tip = r.ReadDouble();

        var count = r.ReadInt32();
        for (int i = 0; i < count; i++)
            a.AddSpecialization(r.ReadString());
    }
}