using System;
using Aspose.Svg;                     // Core namespace
using Aspose.Svg.Collections;        // SVGListBase<T> and related collections
using Aspose.Svg.Paths;               // SVGPathSeg and concrete segment types

class Program
{
    static void Main()
    {
        // 1. Create a new path‑segment list and fill it with two items.
        var segList = new SVGPathSegList();
        segList.AppendItem(new SVGPathSegMovetoAbs(0, 0));   // M 0 0
        segList.AppendItem(new SVGPathSegLinetoAbs(100, 0)); // L 100 0

        Console.WriteLine($"Before Initialize – items: {segList.NumberOfItems}");

        // 2. Re‑initialize the list so it contains only one segment (a line to (50,50)).
        var singleSeg = new SVGPathSegLinetoAbs(50, 50);
        segList.Initialize(singleSeg);   // clears the old items and adds the new one

        // 3. Verify the result.
        Console.WriteLine($"After Initialize – items: {segList.NumberOfItems}");
        Console.WriteLine($"First segment command: {segList.GetItem(0).GetType().Name}");
    }
}
