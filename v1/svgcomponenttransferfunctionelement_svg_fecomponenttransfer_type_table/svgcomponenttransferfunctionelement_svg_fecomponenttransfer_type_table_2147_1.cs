using Aspose.Svg;
using Aspose.Svg.Dom;
using Aspose.Svg.Dom.Svg;

class Program
{
    static void Main()
    {
        // 1. Create an empty SVG document
        var doc = new SVGDocument();

        // 2. Create a <filter> element that will hold the component‑transfer
        var filter = (SVGFilterElement)doc.CreateElement("filter");
        filter.SetAttribute("id", "tblFilter");
        doc.RootElement.AppendChild(filter);

        // 3. Create the component‑transfer function for the Red channel (<feFuncR>)
        var funcR = (SVGComponentTransferFunctionElement)doc.CreateElement("feFuncR");

        // 4. Set the 'type' attribute to "table" using the constant
        funcR.Type.BaseVal = SVGComponentTransferFunctionElement.SVG_FECOMPONENTTRANSFER_TYPE_TABLE;

        // 5. Define a lookup table: 0 → 0, 0.25 → 0.2, 0.5 → 0.5, 0.75 → 0.8, 1 → 1
        funcR.TableValues.BaseVal = new SVGAnimatedNumberList(new double[] { 0, 0.2, 0.5, 0.8, 1 });

        // Add the function to the filter
        filter.AppendChild(funcR);

        // -----------------------------------------------------------------
        // OPTIONAL: demonstrate the filter on a rectangle (not required for the API usage)
        var rect = (SVGRectElement)doc.CreateElement("rect");
        rect.SetAttribute("x", "10");
        rect.SetAttribute("y", "10");
        rect.SetAttribute("width", "200");
        rect.SetAttribute("height", "100");
        rect.SetAttribute("fill", "red");
        rect.SetAttribute("filter", "url(#tblFilter)");
        doc.RootElement.AppendChild(rect);
        // -----------------------------------------------------------------

        // Save the resulting SVG
        doc.Save("output.svg");
    }
}
