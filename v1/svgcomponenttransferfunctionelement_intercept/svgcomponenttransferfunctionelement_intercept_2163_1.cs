using Aspose.Svg;
using Aspose.Svg.Builder;
using Aspose.Svg.Filters;

class Program
{
    static void Main()
    {
        // 1. Create an empty SVG document.
        var doc = new SVGDocument();

        // 2. Add a <filter> element that will contain the component‑transfer.
        var filter = doc.RootElement.AppendChild<SVGFEComponentTransferElement>();

        // 3. Add a <feFuncR> element (red channel) and set a linear function:
        //    slope (amplitude) = 1.2, intercept = 0.3
        var funcR = filter
            .AppendChild<SVGFEFuncRElement>()          // create <feFuncR>
            .Intercept(0.3);                           // <-- set intercept

        // (Optional) read back the value through the Intercept property
        double currentIntercept = funcR.Element.Intercept.BaseVal;
        System.Console.WriteLine($"Intercept set to: {currentIntercept}");

        // 4. Save the SVG (just to see the generated markup).
        doc.Save("componentTransfer.svg");
    }
}
