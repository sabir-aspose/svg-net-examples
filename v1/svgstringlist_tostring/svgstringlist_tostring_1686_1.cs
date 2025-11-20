using System;
using System.Collections.Generic;
using Aspose.Svg.DataTypes;   // SVGStringList lives here

class Program
{
    static void Main()
    {
        // 1. Create a list from an IEnumerable<string>
        var initial = new[] { "bold", "italic", "underline" };
        SVGStringList styleList = new SVGStringList(initial);

        // 2. Append another value
        styleList.AppendItem("strike-through");

        // 3. Show the internal state
        Console.WriteLine($"Number of items : {styleList.NumberOfItems}");
        Console.WriteLine($"Length (bytes)  : {styleList.Length}");

        // 4. Get the string representation that would be written to an SVG attribute
        string svgAttributeValue = styleList.ToString();
        Console.WriteLine($"SVG attribute value: \"{svgAttributeValue}\"");

        // 5. Access an individual item (optional)
        Console.WriteLine($"First item: {styleList.GetItem(0)}");

        // 6. Clean up (optional, disposes unmanaged resources)
        styleList.Dispose();
    }
}
