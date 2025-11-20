using System;
using Aspose.Svg;
using Aspose.Svg.Saving;

class Program
{
    static void Main()
    {
        // 1. Load an SVG that contains external resources (e.g. <image href="logo.png"/>)
        var svgDoc = new SVGDocument(@"C:\Input\sample.svg");

        // 2. The SVGDocument exposes a Resources collection after loading.
        //    Iterate through each resource and read its MimeType.
        foreach (Resource res in svgDoc.Resources)
        {
            // 3. Resource.MimeType may be null if the type could not be resolved.
            MimeType mime = res.MimeType;

            string mimeText = mime?.ToString() ?? "unknown";
            Console.WriteLine($"Resource: {res.Name}  MIME: {mimeText}");
        }

        // (Optional) Save the SVG – the resources are processed automatically.
        svgDoc.Save(@"C:\Output\sample_out.svg");
    }
}
