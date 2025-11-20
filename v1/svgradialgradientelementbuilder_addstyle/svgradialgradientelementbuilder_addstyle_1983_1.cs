using System;
using Aspose.Svg;
using Aspose.Svg.Builder;

class Program
{
    static void Main()
    {
        // Create a new SVG document
        var svgDoc = new SVGDocument();

        // Build a <radialGradient> element
        var radialGrad = new SVGRadialGradientElementBuilder()
            // Attach a <style> element to the gradient
            .AddStyle(style =>
            {
                // Example: add a CSS comment (any other style configuration is possible)
                style.AddComment("Gradient‑specific CSS can be placed here");
                // You could also use style.AddRule(...) if you need actual CSS rules.
            });

        // Append the gradient to the <defs> section of the SVG
        var defs = svgDoc.RootElement.GetOrCreateDefs();
        defs.AppendChild(radialGrad.Build());

        // Save the SVG (optional – just to see the result)
        svgDoc.Save("radialGradientWithStyle.svg");
        Console.WriteLine("SVG created.");
    }
}
