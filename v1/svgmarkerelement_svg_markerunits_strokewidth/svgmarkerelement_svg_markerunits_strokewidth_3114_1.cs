using System;
using Aspose.Svg;
using Aspose.Svg.Builder;
using Aspose.Svg.Dom;

class Program
{
    static void Main()
    {
        // 1️⃣ Create an empty SVG document
        var doc = new SVGDocument();

        // 2️⃣ Build a <marker> element
        var markerBuilder = new SVGMarkerElementBuilder()
            // set the coordinate system to strokeWidth (enum version)
            .MarkerUnits(MarkerUnits.StrokeWidth)
            // same effect using the raw constant value
            // .SetAttribute("markerUnits", SVGMarkerElement.SVG_MARKERUNITS_STROKEWIDTH.ToString())
            .MarkerWidth(10, LengthType.Px)   // viewport width
            .MarkerHeight(10, LengthType.Px)  // viewport height
            .ViewBox(0, 0, 10, 10)            // optional viewBox
            .Path("M0,0 L10,5 L0,10 Z")       // simple triangle shape
            .Fill("red");

        // 3️⃣ Add the marker to <defs>
        var defs = doc.CreateElement("defs");
        doc.Root.AppendChild(defs);
        defs.AppendChild(markerBuilder.Build());

        // 4️⃣ Create a line that uses the marker
        var line = doc.CreateElement("line");
        line.SetAttribute("x1", "20");
        line.SetAttribute("y1", "20");
        line.SetAttribute("x2", "180");
        line.SetAttribute("y2", "20");
        line.SetAttribute("stroke", "black");
        line.SetAttribute("stroke-width", "4");
        // reference the marker by its generated id (builder creates one automatically)
        line.SetAttribute("marker-end", $"url(#{markerBuilder.Id})");

        doc.Root.AppendChild(line);

        // 5️⃣ Save the SVG
        doc.Save("marker-strokeWidth.svg");
        Console.WriteLine("SVG saved.");
    }
}
