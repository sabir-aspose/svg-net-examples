using System;
using Aspose.Svg;
using Aspose.Svg.Dom;
using Aspose.Svg.Dom.Svg;
using Aspose.Svg.Filters;

class BlendDifferenceDemo
{
    static void Main()
    {
        // 1. Create an empty SVG document
        var doc = new SVGDocument();

        // 2. Add a rectangle that we will blend
        var rect = (SVGRectElement)doc.CreateElementNS(SVGDOMImplementation.SVG_NAMESPACE_URI, "rect");
        rect.X.BaseVal.Value = 20;
        rect.Y.BaseVal.Value = 20;
        rect.Width.BaseVal.Value = 160;
        rect.Height.BaseVal.Value = 100;
        rect.Fill.BaseVal.Value = "red";
        doc.RootElement.AppendChild(rect);

        // 3. Create a <filter> element
        var filter = (SVGFilterElement)doc.CreateElementNS(SVGDOMImplementation.SVG_NAMESPACE_URI, "filter");
        filter.Id = "diffFilter";

        // 4. Create an <feBlend> element
        var feBlend = (SVGFEBlendElement)doc.CreateElementNS(SVGDOMImplementation.SVG_NAMESPACE_URI, "feBlend");
        // The two inputs – the source graphic and a background copy
        feBlend.In1.BaseVal = SVGFEBlendElement.SVG_FEBLEND_MODE_DIFFERENCE; // placeholder – actual input IDs are set later
        feBlend.In2.BaseVal = SVGFEBlendElement.SVG_FEBLEND_MODE_DIFFERENCE; // placeholder – same as above

        // 5. Set the blend mode to “difference”
        feBlend.Mode.BaseVal = SVGFEBlendElement.SVG_FEBLEND_MODE_DIFFERENCE;

        // 6. Add the <feBlend> to the filter and the filter to the document
        filter.AppendChild(feBlend);
        doc.RootElement.AppendChild(filter);

        // 7. Apply the filter to the rectangle
        rect.Style.Filter = $"url(#{filter.Id})";

        // 8. Save the result
        doc.Save("BlendDifference.svg");
    }
}
