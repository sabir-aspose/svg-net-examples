using Aspose.Svg;
using Aspose.Svg.Filters;

class Program
{
    static void Main()
    {
        // 1. Create a new SVG document
        var doc = new SVGDocument();

        // 2. Define a filter that contains <feDisplacementMap>
        var filter = (SVGFilterElement)doc.CreateElement("filter");
        filter.SetAttribute("id", "dispMap");
        doc.RootElement.AppendChild(filter);

        var feDisp = (SVGFEDisplacementMapElement)doc.CreateElement("feDisplacementMap");
        filter.AppendChild(feDisp);

        // 3. Choose the Alpha channel for both X and Y displacement
        //    (XChannelSelector / YChannelSelector are SVGAnimatedEnumeration)
        feDisp.XChannelSelector.BaseVal = SVGFEDisplacementMapElement.SVG_CHANNEL_A;
        feDisp.YChannelSelector.BaseVal = SVGFEDisplacementMapElement.SVG_CHANNEL_A;

        // 4. Required attributes for the filter primitive
        feDisp.In1.BaseVal = "SourceGraphic";   // the image to be displaced
        feDisp.Scale.BaseVal = 20;              // displacement strength

        // 5. A simple rectangle that will be filtered
        var rect = (SVGRectElement)doc.CreateElement("rect");
        rect.SetAttribute("x", "10");
        rect.SetAttribute("y", "10");
        rect.SetAttribute("width", "200");
        rect.SetAttribute("height", "200");
        rect.SetAttribute("fill", "orange");
        rect.SetAttribute("filter", "url(#dispMap)");
        doc.RootElement.AppendChild(rect);

        // 6. Save the SVG
        doc.Save("DisplacementMap_A.svg");
    }
}
