namespace ClassLibrary1.Base;

[Serializable]
public abstract class ObjectPlus
{
    private static Dictionary<Type, List<ObjectPlus>> _allExtents = new();
    
    public ObjectPlus()
    {
        var theClass = GetType();

        if (_allExtents.ContainsKey(theClass))
        {
            // extent already exists - add to it
            _allExtents[theClass].Add(this);
        }
        else
        {
            // create new extent for this class
            var extent = new List<ObjectPlus>();
            extent.Add(this);
            _allExtents[theClass] = extent;
        }
    }

    public static IEnumerable<T> GetExtent<T>() where T : ObjectPlus
    {
        var type = typeof(T);

        if (_allExtents.TryGetValue(type, out var extent)) return extent.Cast<T>();

        // return empty collection if extent doesn't exist
        return new List<T>();
    }

    public static int GetExtentCount<T>() where T : ObjectPlus
    {
        var type = typeof(T);

        if (_allExtents.TryGetValue(type, out var extent))
            return extent.Count;

        return 0;
    }


    public static void ShowExtent<T>() where T : ObjectPlus
    {
        var type = typeof(T);
        Console.WriteLine($"Extent of the class: {type.Name}");

        if (_allExtents.TryGetValue(type, out var extent))
            foreach (var obj in extent)
                Console.WriteLine($"  {obj}");
        else
            Console.WriteLine("  (empty)");
    }

    public static void ClearExtent<T>() where T : ObjectPlus
    {
        var type = typeof(T);

        if (_allExtents.ContainsKey(type)) _allExtents[type].Clear();
    }


    public static void RemoveFromExtent(ObjectPlus? obj)
    {
        if (obj == null) return;

        var type = obj.GetType();

        if (_allExtents.ContainsKey(type))
            _allExtents[type].Remove(obj);
    }

    public static void WriteExtents(string filePath)
    {
        using (var fs = new FileStream(filePath, FileMode.Create))
        using (var writer = new BinaryWriter(fs))
        {
            writer.Write(_allExtents.Count);

            foreach (var kvp in _allExtents)
            {
                var classType = kvp.Key;
                var extent = kvp.Value;

                writer.Write(classType.AssemblyQualifiedName ?? classType.FullName ?? classType.Name);
                writer.Write(extent.Count);

                // each derived class must implement WriteObject method
                foreach (var obj in extent) obj.WriteObject(writer);
            }
        }

        Console.WriteLine($"Saved {_allExtents.Sum(e => e.Value.Count)} objects from {_allExtents.Count} classes");
    }

    public static void ReadExtents(string filePath)
        {
            if (!File.Exists(filePath))
            {
                Console.WriteLine($"No file found at {filePath}. Starting with empty extents.");
                return;
            }

            _allExtents.Clear();
            
            using (FileStream fs = new FileStream(filePath, FileMode.Open))
            using (BinaryReader reader = new BinaryReader(fs))
            {
                // Read number of class types
                int classCount = reader.ReadInt32();
                
                for (int i = 0; i < classCount; i++)
                {
                    string className = reader.ReadString();
                    int objectCount = reader.ReadInt32();
                    
                    Type? classType = Type.GetType(className);
                    if (classType == null)
                    {
                        Console.WriteLine($"Class type '{className}' not found. Skipping {objectCount} objects.");
                        // skip the data for this class
                        continue;
                    }
                    
                    var readMethod = classType.GetMethod("ReadObject", 
                        System.Reflection.BindingFlags.Public | System.Reflection.BindingFlags.Static);
                    if (readMethod == null)
                    {
                        Console.WriteLine($"Class '{className}' does not have a static ReadObject method.");
                        continue;
                    }
                    
                    for (int j = 0; j < objectCount; j++)
                    {
                        try
                        {
                            // Invoke ReadObject(BinaryReader reader)
                            readMethod.Invoke(null, new object[] { reader });
                        }
                        catch (Exception ex)
                        {
                            Console.WriteLine($"Error reading object {j} of type {className}: {ex.Message}");
                        }
                    }
                }
            }
            
            Console.WriteLine($"Loaded {_allExtents.Sum(e => e.Value.Count)} objects from {_allExtents.Count} classes");
        }

    //derived classes must implement custom serialization
    protected abstract void WriteObject(BinaryWriter writer);
}