using System;
using Aspose.Svg;
using Aspose.Svg.Builder;

class Program
{
    static void Main()
    {
        // 1. Create a new empty SVG document.
        var doc = new SVGDocument();

        // 2. Build a filter with a component‑transfer function (gamma type).
        var filter = doc.RootElement
            .AddFilter()                     // <filter>
            .AddComponentTransfer()          // <feComponentTransfer>
            .AddFuncR()                       // <feFuncR>
                .Type(SVGComponentTransferFunctionElement.SVG_FECOMPONENTTRANSFER_TYPE_GAMMA) // type="gamma"
                .Exponent(2.5)               // exponent="2.5"
                .Amplitude(1)                // optional, default is 1
                .Intercept(0)                // optional, default is 0
                .End()                        // close <feFuncR>
            .End()                            // close <feComponentTransfer>
            .End();                           // close <filter>

        // 3. Retrieve the underlying function element to read the exponent.
        var funcR = (SVGComponentTransferFunctionElement)filter.GetElementsByTagName("feFuncR")[0];
        double currentExponent = funcR.Exponent.BaseVal;   // SVGAnimatedNumber.BaseVal

        Console.WriteLine($"Exponent set on feFuncR = {currentExponent}");

        // 4. (Optional) Save the SVG to verify the markup.
        doc.Save("componentTransfer.svg");
    }
}
