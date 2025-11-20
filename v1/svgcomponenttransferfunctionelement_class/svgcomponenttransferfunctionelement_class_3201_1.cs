using System;
using Aspose.Svg;
using Aspose.Svg.Filters;          // contains the concrete filter elements

class Program
{
    static void Main()
    {
        // 1. Load an existing SVG that already contains a filter with a <feFuncR> element.
        //    (any SVG will do – the example focuses on accessing the element.)
        var doc = new SVGDocument("sample.svg");

        // 2. Locate the <feFuncR> element by its id (assume id="funcR").
        var funcR = (SVGFEFuncRElement)doc.GetElementById("funcR");

        // 3. Read the component‑transfer attributes.
        Console.WriteLine("Component‑transfer function (feFuncR):");
        Console.WriteLine($"  type      = {funcR.Type.BaseVal}");
        Console.WriteLine($"  amplitude = {funcR.Amplitude.BaseVal}");
        Console.WriteLine($"  exponent  = {funcR.Exponent.BaseVal}");
        Console.WriteLine($"  intercept = {funcR.Intercept.BaseVal}");

        // 4. (Optional) change a value – e.g. set the type to DISCRETE.
        //    The constants are defined on the same class.
        funcR.Type.BaseVal = SVGComponentTransferFunctionElement.SVG_FECOMPONENTTRANSFER_TYPE_DISCRETE;
        funcR.Amplitude.BaseVal = 0.8f;   // new amplitude

        // 5. Save the modified SVG.
        doc.Save("sample_modified.svg");
    }
}
