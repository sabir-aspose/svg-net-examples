using System;
using Aspose.Svg;
using Aspose.Svg.Dom;
using Aspose.Svg.Dom.Svg;

class GammaTransferDemo
{
    static void Main()
    {
        // 1. Load (or create) an SVG document.
        var doc = new SVGDocument();

        // 2. Create a <filter> element that will hold the component‑transfer.
        var filter = (SVGFilterElement)doc.CreateElement("filter");
        filter.SetAttribute("id", "gammaFilter");
        doc.RootElement.AppendChild(filter);

        // 3. Create a <feComponentTransfer> element.
        var compTransfer = (SVGComponentTransferElement)doc.CreateElement("feComponentTransfer");
        filter.AppendChild(compTransfer);

        // 4. Create a <feFuncR> element (you could also create feFuncG/B/A).
        var funcR = (SVGComponentTransferFunctionElement)doc.CreateElement("feFuncR");
        compTransfer.AppendChild(funcR);

        // 5. Set the function type to “gamma”.
        funcR.Type.BaseVal = SVGComponentTransferFunctionElement.SVG_FECOMPONENTTRANSFER_TYPE_GAMMA;

        // 6. Configure the gamma parameters.
        funcR.Amplitude.BaseVal = 1.0f;   // default amplitude
        funcR.Intercept.BaseVal = 0.0f;   // default intercept
        funcR.Exponent.BaseVal = 2.2f;    // typical gamma value

        // 7. Apply the filter to a rectangle so we can see the effect.
        var rect = (SVGRectElement)doc.CreateElement("rect");
        rect.SetAttribute("x", "10");
        rect.SetAttribute("y", "10");
        rect.SetAttribute("width", "200");
        rect.SetAttribute("height", "100");
        rect.SetAttribute("fill", "red");
        rect.SetAttribute("filter", "url(#gammaFilter)");
        doc.RootElement.AppendChild(rect);

        // 8. Save the result.
        doc.Save("GammaTransfer.svg");
        Console.WriteLine("SVG with gamma component‑transfer saved.");
    }
}
