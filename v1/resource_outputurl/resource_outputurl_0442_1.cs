using System;
using System.IO;
using Aspose.Svg;
using Aspose.Svg.Saving;

class Program
{
    static void Main()
    {
        // 1. Load an SVG document that references an external resource (e.g., an image)
        var svgDoc = new SvgDocument("input.svg");

        // 2. Obtain a Resource object from the document.
        //    (For illustration we take the first resource; in real code you can
        //     locate the needed one by its OriginalUrl or OriginalReference.)
        Resource resource = svgDoc.Resources[0];

        // 3. Define where the processed resource will be written.
        //    Here we store it in a sub‑folder of the output directory.
        resource.OutputUrl = new Url("output/images/logo.png");

        // 4. Save the resource to the location defined above.
        using (Stream outStream = File.OpenWrite("output/images/logo.png"))
        {
            // The ResourceHandlingContext is obtained from the document.
            resource.Save(outStream, svgDoc.ResourceHandlingContext);
        }

        Console.WriteLine($"Resource saved to: {resource.OutputUrl}");
    }
}
