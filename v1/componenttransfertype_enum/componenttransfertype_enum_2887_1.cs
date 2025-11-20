using System;
using Aspose.Svg;                     // Core namespace
using Aspose.Svg.Builder;            // Builder classes (filter, component‑transfer, …)

class Program
{
    static void Main()
    {
        // Create a new SVG document
        var doc = new SvgDocument();

        // Build a <feComponentTransfer> filter that applies a gamma correction
        var filter = new FilterBuilder()
            .AddComponentTransfer(
                ComponentTransferType.Gamma,   // ← choose the enum value
                new ComponentTransferOptions   // options required by the gamma type
                {
                    Amplitude = 1.0,
                    Exponent  = 0.5,
                    Offset    = 0.0
                })
            .Build();

        // Attach the filter to the document (root <svg> element)
        doc.RootElement.SetAttribute("filter", $"url(#{filter.Id})");

        // Save the SVG (optional – just to see the result)
        doc.Save("component-transfer.svg");
        Console.WriteLine("SVG with gamma component‑transfer filter created.");
    }
}
