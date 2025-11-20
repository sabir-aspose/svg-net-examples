using System;
using Aspose.Svg;
using Aspose.Svg.Filters;
using Aspose.Svg.Dom;
using Aspose.Svg.Dom.Css;

class BlendDarkenDemo
{
    static void Main()
    {
        // 1. Load (or create) an SVG document.
        var doc = new SVGDocument();
        var root = doc.RootElement;

        // 2. Create a simple rectangle that will be the source graphic.
        var rect = doc.CreateElement("rect");
        rect.SetAttribute("x", "10");
        rect.SetAttribute("y", "10");
        rect.SetAttribute("width", "180");
        rect.SetAttribute("height", "180");
        rect.SetAttribute("fill", "red");
        root.AppendChild(rect);

        // 3. Create a <filter> element.
        var filter = (SVGFilterElement)doc.CreateElement("filter");
        filter.SetAttribute("id", "darkenFilter");
        root.AppendChild(filter);

        // 4. Create the <feBlend> primitive.
        var feBlend = (SVGFEBlendElement)doc.CreateElement("feBlend");
        //   – first input: the rectangle itself (SourceGraphic)
        feBlend.In1.BaseVal = SVGFEBlendElement.SVG_FEBLEND_MODE_DARKEN; // placeholder – see step 5
        //   – second input: the background (BackgroundImage)
        feBlend.In2.BaseVal = "BackgroundImage";
        //   – result name (optional)
        feBlend.Result.BaseVal = "blended";

        // 5. Set the blend mode to “darken”.
        //    The Mode property returns an SVGAnimatedEnumeration; its BaseVal holds the ushort value.
        feBlend.Mode.BaseVal = SVGFEBlendElement.SVG_FEBLEND_MODE_DARKEN;

        // 6. Add the primitive to the filter.
        filter.AppendChild(feBlend);

        // 7. Apply the filter to the rectangle.
        rect.SetAttribute("filter", "url(#darkenFilter)");

        // 8. Save the SVG.
        doc.Save("BlendDarken.svg");
        Console.WriteLine("SVG with darken blend filter saved.");
    }
}
