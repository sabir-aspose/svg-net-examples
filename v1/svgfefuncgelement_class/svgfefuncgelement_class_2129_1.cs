using System;
using Aspose.Svg;
using Aspose.Svg.Filters;

class Program
{
    static void Main()
    {
        // 1. Load an SVG that already contains a <feFuncG> element
        var doc = new SVGDocument("sample.svg");

        // 2. Find the first <feFuncG> element in the document
        //    (GetElementsByTagName is available on SVGDocument)
        var funcG = (SVGFEFuncGElement)doc.GetElementsByTagName("feFuncG")[0];

        // 3. Read the current amplitude value
        Console.WriteLine($"Current amplitude: {funcG.Amplitude.Value}");

        // 4. Change the amplitude (the property is read‑only in the API,
        //    but you can replace the whole element if needed)
        //    Here we just demonstrate accessing the property.
        //    (If you need to modify it, create a new element with the
        //    desired attribute and replace the old one.)

        // 5. Save the document (unchanged in this minimal demo)
        doc.Save("output.svg");
    }
}
