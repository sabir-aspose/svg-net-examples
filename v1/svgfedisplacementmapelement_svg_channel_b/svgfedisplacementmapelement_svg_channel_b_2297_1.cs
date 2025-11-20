using System;
using Aspose.Svg;
using Aspose.Svg.Filters;

class DisplacementMapDemo
{
    static void Main()
    {
        // 1. Load or create a simple SVG document.
        var doc = new SVGDocument();
        var root = doc.RootElement;

        // 2. Create a <filter> element.
        var filter = (SVGFilterElement)doc.CreateElement("filter");
        filter.SetAttribute("id", "dispMap");
        root.AppendChild(filter);

        // 3. Create the <feDisplacementMap> primitive.
        var disp = (SVGFEDisplacementMapElement)doc.CreateElement("feDisplacementMap");
        disp.In1.BaseVal = "SourceGraphic";          // input image
        disp.SetAttribute("scale", "20");            // displacement strength
        // 4. Use the blue channel for the X‑axis displacement.
        disp.XChannelSelector.BaseVal = SVGFEDisplacementMapElement.SVG_CHANNEL_B;
        // (Y‑axis defaults to the same channel; you could set YChannelSelector similarly.)

        // 5. Add the primitive to the filter.
        filter.AppendChild(disp);

        // 6. Apply the filter to a rectangle so we can see the effect.
        var rect = (SVGRectElement)doc.CreateElement("rect");
        rect.SetAttribute("x", "10");
        rect.SetAttribute("y", "10");
        rect.SetAttribute("width", "180");
        rect.SetAttribute("height", "180");
        rect.SetAttribute("fill", "url(#dispMap)"); // reference the filter
        root.AppendChild(rect);

        // 7. Save the result.
        doc.Save("DisplacementMap.svg");
        Console.WriteLine("SVG with feDisplacementMap saved.");
    }
}
