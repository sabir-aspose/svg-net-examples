using Aspose.Svg;
using Aspose.Svg.Builder;
using Aspose.Svg.Filters;

class Program
{
    static void Main()
    {
        // 1. Create an empty SVG document
        var doc = new Document();

        // 2. Build a <feDisplacementMap> primitive and set its scale to 30
        var dispMapBuilder = new SVGFEDisplacementMapElementBuilder()
                                 .Scale(30);               // <-- sets the 'scale' attribute

        // 3. Build the element and add it to a filter definition
        SvgElement dispMap = dispMapBuilder.Build();   // Build() returns the concrete element
        var filter = new SvgFilter();                  // <filter> container
        filter.AddChild(dispMap);

        // 4. Create a simple rectangle that will use the filter
        var rect = new SvgRect(0, 0, 200, 100);
        rect.SetAttribute("fill", "orange");
        rect.SetAttribute("filter", $"url(#{filter.Id})");

        // 5. Assemble the SVG tree
        doc.RootElement.AppendChild(filter);
        doc.RootElement.AppendChild(rect);

        // 6. (Optional) read back the scale value at runtime
        var scaleValue = ((SVGFEDisplacementMapElement)dispMap).Scale.BaseVal;
        System.Console.WriteLine($"Displacement map scale = {scaleValue}");

        // 7. Save the result
        doc.Save("DisplacementMapExample.svg");
    }
}
