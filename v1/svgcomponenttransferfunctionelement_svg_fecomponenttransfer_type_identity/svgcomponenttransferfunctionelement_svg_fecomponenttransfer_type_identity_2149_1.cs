using Aspose.Svg;
using Aspose.Svg.Dom;
using Aspose.Svg.Dom.Svg;

class Program
{
    static void Main()
    {
        // 1. Create an empty SVG document.
        var doc = new SVGDocument();

        // 2. Add a <filter> element (required container for feComponentTransfer).
        var filter = (SVGFilterElement)doc.CreateElement("filter");
        filter.SetAttribute("id", "myFilter");
        doc.RootElement.AppendChild(filter);

        // 3. Add a <feComponentTransfer> element.
        var compTransfer = (SVGComponentTransferElement)doc.CreateElement("feComponentTransfer");
        filter.AppendChild(compTransfer);

        // 4. Add a <feFuncR> element – this derives from SVGComponentTransferFunctionElement.
        var funcR = (SVGComponentTransferFunctionElement)doc.CreateElement("feFuncR");
        compTransfer.AppendChild(funcR);

        // 5. Set the 'type' attribute to the identity constant.
        //    The Type property is an SVGAnimatedEnumeration; its BaseVal holds the ushort value.
        funcR.Type.BaseVal = SVGComponentTransferFunctionElement.SVG_FECOMPONENTTRANSFER_TYPE_IDENTITY;

        // 6. (Optional) Verify the value.
        ushort current = funcR.Type.BaseVal;   // will be the same constant
        System.Console.WriteLine($"feFuncR type = {current} (identity)");

        // 7. Save the SVG if needed.
        doc.Save("identity-filter.svg");
    }
}
