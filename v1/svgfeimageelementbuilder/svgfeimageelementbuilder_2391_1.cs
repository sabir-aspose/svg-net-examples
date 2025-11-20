using System;
using Aspose.Svg;
using Aspose.Svg.Builder;

class Program
{
    static void Main()
    {
        // 1. Create a new SVG document (empty for the demo)
        var svgDoc = new SvgDocument();

        // 2. Build a <filter> element
        var filterBuilder = new SVGFilterElementBuilder()
            .Id("myFilter");                     // set an id for the filter (method exists on the filter builder)

        // 3. Build the <feImage> element that will be part of the filter
        var feImageBuilder = new SVGFEImageElementBuilder();
        // (Here you would normally set attributes such as href, result, etc.,
        //  using methods like .Href(...), .Result(...), etc., which are part of the full API.)

        // 4. Add the <feImage> element to the filter
        filterBuilder.AddChild(feImageBuilder); // AddChild is a generic method on filter builders

        // 5. Append the filter to the SVG document's <defs> section
        svgDoc.RootElement.Defs.Add(filterBuilder.Build());

        // 6. (Optional) Save the SVG to a file to see the result
        svgDoc.Save("output.svg");
        Console.WriteLine("SVG with <feImage> filter created.");
    }
}
