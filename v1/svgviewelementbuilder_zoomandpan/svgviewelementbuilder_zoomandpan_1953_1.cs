using System;
using Aspose.Svg;
using Aspose.Svg.Builder;          // builders and the ZoomAndPan enum

class Program
{
    static void Main()
    {
        // 1. Create a new SVG document
        var doc = new SVGDocument();

        // 2. Build a <view> element that disables zoom‑and‑pan
        var viewBuilder = new SVGViewElementBuilder()
                              .Id("myView")                     // optional – give the view an id
                              .ViewTarget("svg")                // target the outer <svg> element
                              .ZoomAndPan(ZoomAndPan.Disable); // ← the API we are demonstrating

        // 3. Append the built view element to the document root (<svg>)
        doc.RootElement.AppendChild(viewBuilder.Build());

        // 4. (Optional) add a simple rectangle so we can see the SVG when opened
        var rect = new SVGRectElementBuilder()
                       .X(10).Y(10).Width(80).Height(50)
                       .Fill("steelblue")
                       .Build();
        doc.RootElement.AppendChild(rect);

        // 5. Save the SVG file
        doc.Save("view-zoomandpan.svg");
        Console.WriteLine("SVG saved.");
    }
}
