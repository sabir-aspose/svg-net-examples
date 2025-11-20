using System;
using Aspose.Svg;
using Aspose.Svg.Rendering;          // contains IDevice / Device<TGraphicContext,TRenderingOptions>

class Program
{
    static void Main()
    {
        // 1. Load the SVG document
        var svgDoc = new SvgDocument("sample.svg");

        // 2. Create a rendering device.
        //    Replace BitmapDevice with the concrete device you need (PDF, PNG, etc.).
        //    All devices implement IDevice, which exposes EndDocument().
        using (IDevice device = new BitmapDevice("output.png"))   // <-- illustrative only
        {
            // 3. Render the whole document.
            //    Most device implementations expose a method like DrawDocument.
            device.DrawDocument(svgDoc);

            // 4. Finish rendering – this is the call you asked about.
            device.EndDocument();
        }

        Console.WriteLine("SVG rendering completed.");
    }
}
