using System;
using Aspose.Svg;
using Aspose.Svg.Builder;

class Program
{
    static void Main()
    {
        // 1. Create an empty SVG document (width = 200, height = 100)
        var doc = new SVGDocument();
        doc.Root.SetAttribute("width",  "200");
        doc.Root.SetAttribute("height", "100");

        // 2. Build a polyline element
        var polylineBuilder = new SVGPolylineElementBuilder()
            // set the list of points (x1,y1 x2,y2 …)
            .SetPoints("10,10 190,10 190,90 10,90 10,10")
            // optional visual attributes
            .SetStroke("black")
            .SetStrokeWidth("2")
            .SetFill("none");

        // 3. Get the concrete SVGPolylineElement from the builder
        SVGPolylineElement polyline = polylineBuilder.Build();

        // 4. Append the polyline to the document root
        doc.Root.AppendChild(polyline);

        // 5. Save the SVG file
        doc.Save("polyline.svg");
        Console.WriteLine("SVG file created.");
    }
}
