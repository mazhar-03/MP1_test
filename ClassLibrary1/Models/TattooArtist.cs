using ClassLibrary1.Base;
using ClassLibrary1.Complex;

namespace ClassLibrary1.Models;

[Serializable]
public class TattooArtist : ObjectPlus
{
    // extent
    // private static List<TattooArtist> _artistExtent = new List<TattooArtist>();

    
    // mandatory attributes
    private string _name;
    private string _surname;
    private int _hoursWorked;
    private double _hourlyRate;

    // complex
    private DateTime _hiredDate;

    // complex - custom class
    private Address _address;

    // class attribute
    private static readonly double MinHourlyRate = 60.00;

    // optional - can be null
    private double? _tip;

    // multivalue attribute
    private string[] _specializations = new string[4]; 
    private int _specializationCount;
    
    // derived attribute
    public double GetSalary()
    {
        double rate = Math.Max(_hourlyRate, MinHourlyRate); // can't be less than min rate
        double baseSalary = _hoursWorked * rate;
        return baseSalary + (_tip ?? 0); 
    }

    // properties
    public string Name
    {
        get => _name;
        set
        {
            if (string.IsNullOrWhiteSpace(value))
                throw new ArgumentException("Name cannot be empty");
            _name = value;
        }
    }

    public string Surname
    {
        get => _surname;
        set
        {
            if (string.IsNullOrWhiteSpace(value))
                throw new ArgumentException("Surname cannot be empty");
            _surname = value;
        }
    }

    public double HourlyRate
    {
        get => _hourlyRate;
        set
        {
            if (value < 0)
                throw new ArgumentException("Hourly rate must be positive");
            _hourlyRate = value;
        }
    }

    public int HoursWorked
    {
        get => _hoursWorked;
        set
        {
            if (value < 0)
                throw new ArgumentOutOfRangeException(nameof(HoursWorked), "Hours worked must be positive");
            _hoursWorked = value;
        }
    }

    public double? Tip
    {
        get => _tip;
        set
        {
            if (value.HasValue && value.Value < 0)
                throw new ArgumentException("Tip must be positive when provided");
            _tip = value;
        }
    }

    public DateTime HiredDate
    {
        get => _hiredDate;
        set => _hiredDate = value;
    }

    public Address Address
    {
        get => _address;
        set => _address = value ?? throw new ArgumentNullException(nameof(Address));
    }
    
    public TattooArtist(string name, string surname, double hourlyRate, DateTime hiredDate, 
                        Address address, string firstSpecialization) : base()
    {
        Name = name;
        Surname = surname;
        HourlyRate = hourlyRate;
        HiredDate = hiredDate;
        Address = address;
        HoursWorked = 0; 
        
        //must have at least one value
        AddSpecialization(firstSpecialization);
        
        //it's automatically added to extent by ObjectPlus' consturctor
    }


    public void AddSpecialization(string specialization)
    {
        if (string.IsNullOrWhiteSpace(specialization))
            throw new ArgumentException("Specialization cannot be empty");
        
        if (_specializationCount >= _specializations.Length)
            throw new InvalidOperationException($"Cannot add more than {_specializations.Length} specializations");
        
        _specializations[_specializationCount] = specialization;
        _specializationCount++;
    }

    public string[] GetSpecializations()
    {
        // returns only filled positions
        string[] result = new string[_specializationCount];
        Array.Copy(_specializations, result, _specializationCount);
        return result;
    }

   
    
    // static methods - operates on class extent
    public static List<TattooArtist> GetExtent()
    {
        var extent = ObjectPlus.GetExtent<TattooArtist>();
        return extent.ToList();
    }

    public static int GetExtentCount()
    {
        return ObjectPlus.GetExtentCount<TattooArtist>();
    }

    public static void ClearExtent()
    {
        ObjectPlus.ClearExtent<TattooArtist>();
    }

    public static void ShowExtent()
    {
        ObjectPlus.ShowExtent<TattooArtist>();
    }


    // method overload 
    public double GetMonthlySalary()
    {
        return GetSalary();
    }
    
    public double GetMonthlySalary(double bonusPercentage)
    {
        if (bonusPercentage < 0)
            throw new ArgumentException("Bonus percentage must be non-negative");
        
        double baseSalary = GetSalary();
        return baseSalary * (1 + bonusPercentage / 100);
    }
    
    // method override
    public override string ToString()
    {
        return $"TattooArtist: {_name} {_surname}, Rate: ${_hourlyRate}/hr, " +
               $"Hired: {_hiredDate.ToShortDateString()}, Specializations: {string.Join(", ", GetSpecializations())}";
    }
    
    protected override void WriteObject(BinaryWriter writer)
    {
        writer.Write(_name);
        writer.Write(_surname);
        writer.Write(_hoursWorked);
        writer.Write(_hourlyRate);
        writer.Write(_hiredDate.ToBinary());
        writer.Write(_address.Street);
        writer.Write(_address.BuildingNumber);
        writer.Write(_address.City);
        writer.Write(_address.PostalCode);
        writer.Write(_address.Country);
        
        writer.Write(_tip.HasValue);
        if (_tip.HasValue)
            writer.Write(_tip.Value);
            
        writer.Write(_specializationCount);
        for (int i = 0; i < _specializationCount; i++)
            writer.Write(_specializations[i]);
    }
    public static TattooArtist ReadObject(BinaryReader reader)
    {
        string name = reader.ReadString();
        string surname = reader.ReadString();
        int hoursWorked = reader.ReadInt32();
        double hourlyRate = reader.ReadDouble();
            
        long dateBinary = reader.ReadInt64();
        DateTime hiredDate = DateTime.FromBinary(dateBinary);
            
        string street = reader.ReadString();
        string buildingNumber = reader.ReadString();
        string city = reader.ReadString();
        string postalCode = reader.ReadString();
        string country = reader.ReadString();
        Address address = new Address(street, buildingNumber, city, postalCode, country);
            
        bool hasTip = reader.ReadBoolean();
        double? tip = null;
        if (hasTip)
            tip = reader.ReadDouble();
            
        int specCount = reader.ReadInt32();
        string firstSpec = reader.ReadString();
            
        // create the object (first specialization required in constructor)
        TattooArtist artist = new TattooArtist(name, surname, hourlyRate, hiredDate, address, firstSpec);
            
        artist.HoursWorked = hoursWorked;
        artist.Tip = tip;
            
        // adding remaining specializations
        for (int j = 1; j < specCount; j++)
        {
            string spec = reader.ReadString();
            artist.AddSpecialization(spec);
        }
            
        return artist;
    }
}