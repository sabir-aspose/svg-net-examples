using System;
using System.Collections.Generic;
using Aspose.Svg;
using Aspose.Svg.DataTypes;   // SVGStringList lives here

class Program
{
    static void Main()
    {
        // 1. Create an empty list
        var list = new SVGStringList();

        // 2. Append a few strings
        list.AppendItem("Arial");
        list.AppendItem("Helvetica");
        list.AppendItem("sans-serif");

        // 3. Access items by index
        Console.WriteLine($"First item: {list[0]}");          // uses Item getter
        list[1] = "Times New Roman";                         // uses Item setter

        // 4. Get the count
        Console.WriteLine($"Count (Length): {list.Length}");

        // 5. Retrieve an item with GetItem (ulong index)
        Console.WriteLine($"Item at index 2: {list.GetItem(2)}");

        // 6. Show the whole list as a string
        Console.WriteLine($"List as string: {list.ToString()}");

        // 7. Enumerate the collection
        foreach (var s in list)
            Console.WriteLine($" - {s}");

        // 8. Clean up
        list.Clear();
        list.Dispose();
    }
}
