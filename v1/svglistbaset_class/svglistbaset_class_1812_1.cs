using System;
using Aspose.Svg;                     // core SVG types
using Aspose.Svg.Collections;        // SVGListBase<T>
using Aspose.Svg.Paths;               // SVGPathSeg and concrete segment types

class Program
{
    static void Main()
    {
        // 1. Create a new path‑segment list (inherits SVGListBase<SVGPathSeg>)
        var segList = new SVGPathSegList();

        // 2. Append two segments
        var move = new SVGPathSegMovetoAbs(100, 50);   // "M 100 50"
        segList.AppendItem(move);

        var line = new SVGPathSegLinetoAbs(200, 150); // "L 200 150"
        segList.AppendItem(line);

        // 3. Access items via the indexer and GetItem()
        SVGPathSeg first  = segList[0];
        SVGPathSeg second = segList.GetItem(1);
        Console.WriteLine($"First segment type : {first.GetType().Name}");
        Console.WriteLine($"Second segment type: {second.GetType().Name}");

        // 4. Iterate with foreach (uses GetEnumerator())
        Console.WriteLine("All segments in the list:");
        foreach (var seg in segList)
            Console.WriteLine($" - {seg}");

        // 5. Re‑initialize the list to contain a single ClosePath segment
        var close = new SVGPathSegClosePath(); // "Z"
        segList.Initialize(close);
        Console.WriteLine($"Items after Initialize: {segList.NumberOfItems}");

        // 6. Clear the list completely
        segList.Clear();
        Console.WriteLine($"Length after Clear: {segList.Length}");

        // (optional) Dispose when finished
        segList.Dispose();
    }
}
