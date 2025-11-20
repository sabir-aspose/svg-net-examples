using System;
using Aspose.Svg;
using Aspose.Svg.Dom;
using Aspose.Svg.Collections;

class Program
{
    static void Main()
    {
        // Load an SVG file (replace with your own file path)
        SvgDocument doc = new SvgDocument("sample.svg");

        // The "stroke-dasharray" attribute is stored as an SVGAnimatedLengthList,
        // which derives from SVGListBase<SVGAnimatedLength>.
        var dashArray = doc.Root.GetAttribute("stroke-dasharray") as SVGAnimatedLengthList;

        if (dashArray != null)
        {
            // 1️⃣ Get the number of items in the list
            ulong count = dashArray.Length;          // <-- SVGListBase‑1.Length
            Console.WriteLine($"Dash array contains {count} length(s).");

            // 2️⃣ Optionally iterate through the items using GetItem
            for (ulong i = 0; i < count; i++)
            {
                SVGAnimatedLength item = dashArray.GetItem(i);
                Console.WriteLine($"  Item {i}: {item.BaseVal}"); // BaseVal is a Length object
            }
        }
        else
        {
            Console.WriteLine("The SVG does not have a stroke-dasharray attribute.");
        }
    }
}
