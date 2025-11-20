using System;
using Aspose.Svg;                     // Core namespace
using Aspose.Svg.Dom;                 // DOM classes
using Aspose.Svg.Dom.Css;             // ICSS2Properties

class Program
{
    static void Main()
    {
        // 1. Create a new empty SVG document
        var doc = new SvgDocument();

        // 2. Add a simple line that will use a marker
        var line = (SvgLineElement)doc.CreateElement("line");
        line.SetAttribute("x1", "10");
        line.SetAttribute("y1", "10");
        line.SetAttribute("x2", "200");
        line.SetAttribute("y2", "10");
        line.SetAttribute("stroke", "black");
        line.SetAttribute("stroke-width", "2");

        // 3. Define a marker (a small triangle) in the <defs> section
        var defs = (SvgDefsElement)doc.CreateElement("defs");
        var marker = (SvgMarkerElement)doc.CreateElement("marker");
        marker.SetAttribute("id", "arrow");
        marker.SetAttribute("markerWidth", "10");
        marker.SetAttribute("markerHeight", "10");
        marker.SetAttribute("refX", "0");
        marker.SetAttribute("refY", "5");
        marker.SetAttribute("orient", "auto");

        var path = (SvgPathElement)doc.CreateElement("path");
        path.SetAttribute("d", "M0,0 L10,5 L0,10 Z"); // triangle
        path.SetAttribute("fill", "red");
        marker.AppendChild(path);
        defs.AppendChild(marker);
        doc.RootElement.AppendChild(defs);

        // 4. Attach the marker to the line and set marker‑offset via ICSS2Properties
        line.SetAttribute("marker-end", "url(#arrow)");

        // The style object implements ICSS2Properties – we can set MarkerOffset here
        ICSS2Properties style = line.Style;
        style.MarkerOffset = "5px";   // shift the marker 5 px away from the line end

        // 5. Add the line to the SVG root
        doc.RootElement.AppendChild(line);

        // 6. Save the SVG (or render, etc.)
        doc.Save("marker-offset-example.svg");
        Console.WriteLine("SVG saved.");
    }
}
