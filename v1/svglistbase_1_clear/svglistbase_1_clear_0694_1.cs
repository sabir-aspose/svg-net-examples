using System;
using Aspose.Svg;                 // core namespace
using Aspose.Svg.Paths;           // SVGPathSeg and SVGPathSegList

class Program
{
    static void Main()
    {
        // Create a list that holds path‑segment objects.
        SVGPathSegList segList = new SVGPathSegList();

        // Add a simple line‑to segment (M 0,0 L 100,0).
        // The concrete segment type is SVGPathSegLinetoAbs.
        var line = new SVGPathSegLinetoAbs(100, 0);
        segList.AppendItem(line);

        Console.WriteLine($"Items before Clear: {segList.NumberOfItems}"); // → 1

        // Remove all items – the list becomes empty.
        segList.Clear();

        Console.WriteLine($"Items after Clear: {segList.NumberOfItems}");  // → 0
    }
}
