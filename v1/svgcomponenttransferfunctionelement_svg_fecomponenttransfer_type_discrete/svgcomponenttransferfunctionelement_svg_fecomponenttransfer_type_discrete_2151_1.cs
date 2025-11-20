using System;
using Aspose.Svg;
using Aspose.Svg.Dom;
using Aspose.Svg.Dom.Svg;

class DiscreteTransferDemo
{
    static void Main()
    {
        // 1. Create an empty SVG document
        var doc = new SVGDocument();

        // 2. Add a simple rectangle that we will filter
        var rect = (SVGRectElement)doc.CreateElementNS(SVGNamespace.SVG, "rect");
        rect.X.BaseVal.Value = 10;
        rect.Y.BaseVal.Value = 10;
        rect.Width.BaseVal.Value = 180;
        rect.Height.BaseVal.Value = 180;
        rect.Fill.BaseVal.Value = "orange";
        doc.RootElement.AppendChild(rect);

        // 3. Create a <filter> element
        var filter = (SVGFilterElement)doc.CreateElementNS(SVGNamespace.SVG, "filter");
        filter.Id = "discreteFilter";
        doc.RootElement.AppendChild(filter);

        // 4. Create the <feComponentTransfer> element
        var compTransfer = (SVGComponentTransferElement)doc.CreateElementNS(SVGNamespace.SVG, "feComponentTransfer");
        filter.AppendChild(compTransfer);

        // 5. Create a component‑transfer function (e.g., for the red channel)
        var funcR = (SVGComponentTransferFunctionElement)doc.CreateElementNS(SVGNamespace.SVG, "feFuncR");
        compTransfer.AppendChild(funcR);

        // 6. Set the function type to "discrete"
        //    The Type property is an SVGAnimatedEnumeration – we set its base value.
        funcR.Type.BaseVal = SVGComponentTransferFunctionElement.SVG_FECOMPONENTTRANSFER_TYPE_DISCRETE;

        // 7. Define the lookup table (optional – shows the discrete steps)
        //    The tableValues attribute expects a space‑separated list of numbers.
        funcR.TableValues.BaseVal = "0 0.2 0.5 0.8 1";

        // 8. Apply the filter to the rectangle
        rect.Style.Filter = $"url(#{filter.Id})";

        // 9. Save the result
        doc.Save("DiscreteTransfer.svg");
        Console.WriteLine("SVG with discrete component transfer saved.");
    }
}
