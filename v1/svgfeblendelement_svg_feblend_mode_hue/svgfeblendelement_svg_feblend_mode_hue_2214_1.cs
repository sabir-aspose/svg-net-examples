using Aspose.Svg;
using Aspose.Svg.Filters;

class Program
{
    static void Main()
    {
        // 1. Create an empty SVG document.
        var doc = new SVGDocument();

        // 2. Create a <filter> element that will hold the blend primitive.
        var filter = new SVGFilterElement(doc);
        filter.Id = "hueBlend";

        // 3. Create the <feBlend> element.
        var blend = new SVGFEBlendElement(doc);

        // 4. Tell the blend element to use the “hue” mode.
        //    The Mode property is the typical way to set it (see Aspose.SVG docs).
        blend.Mode = SVGFEBlendElement.SVG_FEBLEND_MODE_HUE;

        // 5. Add the blend element to the filter, and the filter to the document.
        filter.AppendChild(blend);
        doc.RootElement.AppendChild(filter);

        // 6. (Optional) Save the SVG so you can view it in a browser.
        doc.Save("hueBlend.svg");
    }
}
