using System;
using Aspose.Svg;
using Aspose.Svg.Builder;          // contains FilterValueListBuilder

class Program
{
    static void Main()
    {
        // 1. Create a builder and reference an existing filter by its id.
        var filterBuilder = new FilterValueListBuilder()
                                .FilterId("myDropShadow");   // <-- the id of a <filter> defined elsewhere

        // 2. Build the filter string that can be assigned to an element's style.
        string filterValue = filterBuilder.Build();   // e.g. "url(#myDropShadow)"

        // 3. Load an SVG document (or create one) and apply the filter.
        var document = new SVGDocument("input.svg"); // any SVG you have
        var rect = document.RootElement.GetElementsByTagName("rect")[0]; // pick an element

        // Apply the filter via the "filter" CSS property.
        rect.SetAttribute("style", $"filter:{filterValue}");

        // 4. Save the modified SVG.
        document.Save("output.svg");
    }
}
