using System;
using Aspose.Svg;
using Aspose.Svg.Builder;

class Program
{
    static void Main()
    {
        // 1. Create a builder and add a sepia filter (e.g., 70 % intensity)
        var filterBuilder = new FilterValueListBuilder()
                                .Sepia(70);   // ← adds sepia filter

        // 2. Build the final filter string
        string filterValue = filterBuilder.Build();   // e.g. "sepia(70%)"

        // 3. Load (or create) an SVG document
        var doc = new SvgDocument();
        doc.Load("input.svg");   // any existing SVG file

        // 4. Apply the filter to a specific element (here the root <svg> element)
        var root = doc.RootElement;
        root.SetAttribute("style", $"filter:{filterValue}");

        // 5. Save the modified SVG
        doc.Save("output-sepia.svg");
    }
}
