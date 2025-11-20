using System;
using Aspose.Svg;                     // Core SVG classes
using Aspose.Svg.Builder;            // Builders, including SVGGElementBuilder

class Program
{
    static void Main()
    {
        // 1. Create an empty SVG document.
        var doc = new Document();

        // 2. Build a <g> (group) element and give it an id.
        var groupBuilder = new SVGGElementBuilder()
                               .Attribute("id", "myGroup");   // set any attribute you need

        // 3. Obtain the built SVGGElement.
        SVGGElement group = groupBuilder.BuildElement(doc);

        // 4. (Optional) Add a child element – here a simple <rect> built with its own builder.
        var rect = new SVGRectElementBuilder()
                       .Attribute("x", "10")
                       .Attribute("y", "20")
                       .Attribute("width", "100")
                       .Attribute("height", "50")
                       .Attribute("fill", "orange")
                       .BuildElement(doc);
        group.AppendChild(rect);   // attach the rectangle to the group

        // 5. Append the group to the root <svg> element.
        doc.RootElement.AppendChild(group);

        // 6. Save the SVG file.
        doc.Save("grouped.svg");
    }
}
