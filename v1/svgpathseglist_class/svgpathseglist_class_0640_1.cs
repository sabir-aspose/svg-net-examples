using System;
using System.Collections.Generic;
using Aspose.Svg;
using Aspose.Svg.Paths;

class Program
{
    static void Main()
    {
        // 1️⃣ Create a few path‑segment objects.
        var moveTo   = new SVGPathSegMovetoAbs { X = 10, Y = 10 };
        var lineTo   = new SVGPathSegLinetoAbs   { X = 100, Y = 10 };
        var lineToV  = new SVGPathSegLinetoVerticalAbs { Y = 80 };

        // 2️⃣ Build a SVGPathSegList from the segments.
        var segList = new SVGPathSegList(new[] { moveTo, lineTo, lineToV });

        // 3️⃣ Add another relative line‑to segment.
        segList.AppendItem(new SVGPathSegLinetoRel { X = 0, Y = 30 });

        // 4️⃣ Show the number of items.
        Console.WriteLine($"Segments count: {segList.NumberOfItems}");

        // 5️⃣ Iterate and print each segment’s command letter.
        for (ulong i = 0; i < segList.NumberOfItems; i++)
        {
            SVGPathSeg seg = segList.GetItem(i);
            Console.WriteLine($"[{i}] {seg.PathSegTypeAsLetter}");
        }

        // 6️⃣ Replace the second segment (index 1) with a horizontal line.
        segList.ReplaceItem(new SVGPathSegLinetoHorizontalAbs { X = 150 }, 1);

        // 7️⃣ Remove the last segment.
        segList.RemoveItem(segList.NumberOfItems - 1);

        // 8️⃣ Clear the whole list (optional).
        // segList.Clear();
    }
}
