using System;
using Aspose.Svg.Dom.Attributes;   // Accessors lives here

class Program
{
    static void Main()
    {
        // 1️⃣ Define a combined accessor: a property that can be read and written
        Accessors readWrite = Accessors.Getter | Accessors.Setter;

        // 2️⃣ Show the numeric value (useful for debugging)
        Console.WriteLine($"Combined value: {(byte)readWrite}");   // prints 3

        // 3️⃣ Test individual flags
        if (readWrite.HasFlag(Accessors.Getter))
            Console.WriteLine("Getter is present");

        if (readWrite.HasFlag(Accessors.Setter))
            Console.WriteLine("Setter is present");

        if (readWrite.HasFlag(Accessors.Deleter))
            Console.WriteLine("Deleter is present");
        else
            Console.WriteLine("Deleter is NOT present");

        // 4️⃣ Example of using the enum in a hypothetical attribute registration
        // (the real API that consumes Accessors is not shown in the docs,
        //  but the enum can be passed wherever an accessor mask is required.)
        RegisterAttribute("myCustomProp", readWrite);
    }

    // Stub method that illustrates how the enum could be consumed.
    static void RegisterAttribute(string name, Accessors accessorMask)
    {
        Console.WriteLine($"Registering attribute '{name}' with accessors: {accessorMask}");
        // Implementation would store the mask for later processing.
    }
}
