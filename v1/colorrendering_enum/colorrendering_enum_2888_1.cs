using System;
using Aspose.Svg;
using Aspose.Svg.Builder;          // contains the ColorRendering enum
using Aspose.Svg.Dom;              // SVG DOM classes

class Program
{
    static void Main()
    {
        // 1. Create an empty SVG document (800 × 600)
        var svgDoc = new SVGDocument();
        var root   = svgDoc.RootElement;               // <svg> element

        // 2. Choose a colour‑rendering mode
        //    Here we ask the renderer to optimise visual quality.
        root.SetAttribute("color-rendering", ColorRendering.OptimizeQuality.ToString().ToLower());

        // 3. Add a simple rectangle so we can see the effect
        var rect = svgDoc.CreateElement("rect");
        rect.SetAttribute("x", "100");
        rect.SetAttribute("y", "100");
        rect.SetAttribute("width", "300");
        rect.SetAttribute("height", "200");
        rect.SetAttribute("fill", "url(#grad1)");   // use a gradient (will be affected by colour‑rendering)
        root.AppendChild(rect);

        // 4. Define a linear gradient (the rendering mode influences its rasterisation)
        var defs = svgDoc.CreateElement("defs");
        var grad = svgDoc.CreateElement("linearGradient");
        grad.SetAttribute("id", "grad1");
        grad.SetAttribute("x1", "0%");
        grad.SetAttribute("y1", "0%");
        grad.SetAttribute("x2", "100%");
        grad.SetAttribute("y2", "0%");

        var stop1 = svgDoc.CreateElement("stop");
        stop1.SetAttribute("offset", "0%");
        stop1.SetAttribute("stop-color", "#ff0000");   // red
        var stop2 = svgDoc.CreateElement("stop");
        stop2.SetAttribute("offset", "100%");
        stop2.SetAttribute("stop-color", "#0000ff");   // blue

        grad.AppendChild(stop1);
        grad.AppendChild(stop2);
        defs.AppendChild(grad);
        root.AppendChild(defs);

        // 5. Save the SVG file
        svgDoc.Save("colorRenderingExample.svg");
        Console.WriteLine("SVG saved – colour‑rendering set to OptimizeQuality.");
    }
}
