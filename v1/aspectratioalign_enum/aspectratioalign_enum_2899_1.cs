using System;
using Aspose.Svg;
using Aspose.Svg.Builder;          // contains AspectRatioAlign, AspectRatioScaling, etc.

class Program
{
    static void Main()
    {
        // 1️⃣ Choose the alignment and scaling you need.
        AspectRatioAlign   align   = AspectRatioAlign.XMidYMid;   // centre‑centre
        AspectRatioScaling scaling = AspectRatioScaling.Meet;    // fit inside the viewport

        // 2️⃣ Build the SVG document.
        var svgDoc = new SvgDocument();

        // 3️⃣ Create a root <svg> element with a viewBox.
        var root = svgDoc.RootElement;
        root.SetAttribute("viewBox", "0 0 200 100");   // logical coordinates
        root.SetAttribute("width",  "400");           // viewport width (pixels)
        root.SetAttribute("height", "200");           // viewport height (pixels)

        // 4️⃣ Compose the preserveAspectRatio attribute value.
        //    The SVG syntax is:  "<align> <meetOrSlice>"
        string preserveAspectRatio = $"{align} {scaling}";
        root.SetAttribute("preserveAspectRatio", preserveAspectRatio);

        // 5️⃣ Add a simple rectangle so we can see the effect.
        var rect = svgDoc.CreateElement("rect");
        rect.SetAttribute("x", "0");
        rect.SetAttribute("y", "0");
        rect.SetAttribute("width", "200");
        rect.SetAttribute("height", "100");
        rect.SetAttribute("fill", "steelblue");
        root.AppendChild(rect);

        // 6️⃣ Save the SVG to a file (or stream).
        svgDoc.Save("aligned.svg");
        Console.WriteLine($"SVG saved – preserveAspectRatio = \"{preserveAspectRatio}\"");
    }
}
