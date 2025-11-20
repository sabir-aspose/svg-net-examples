using System;
using System.Collections.Generic;
using Aspose.Svg;
using Aspose.Svg.DataTypes;   // SVGStringList lives here

class Program
{
    static void Main()
    {
        // 1. Create an empty list
        SVGStringList classList = new SVGStringList();

        // 2. Append a few class names
        classList.AppendItem("header");
        classList.AppendItem("highlight");
        classList.AppendItem("active");

        // 3. Access items by index (Item property)
        Console.WriteLine($"First item: {classList.Item}");

        // 4. Get the number of stored strings
        Console.WriteLine($"Count (Length): {classList.Length}");
        Console.WriteLine($"Count (NumberOfItems): {classList.NumberOfItems}");

        // 5. Enumerate the list
        Console.WriteLine("All items:");
        foreach (string s in classList)
        {
            Console.WriteLine($" - {s}");
        }

        // 6. Retrieve a specific item by index (GetItem)
        string second = classList.GetItem(1);   // zero‑based
        Console.WriteLine($"Second item via GetItem: {second}");

        // 7. Convert the whole list to its SVG string representation
        Console.WriteLine($"SVG string: {classList.ToString()}");

        // 8. Clean up (optional, disposes unmanaged resources)
        classList.Dispose();
    }
}
