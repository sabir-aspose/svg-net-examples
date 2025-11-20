using Aspose.Svg;
using Aspose.Svg.Builder;   // contains the extension methods

class Program
{
    static void Main()
    {
        // Create a new SVG document
        var svgDoc = new SvgDocument();

        // Build a <text> element, set several presentation attributes,
        // including the font‑variant attribute via FontVariant().
        svgDoc.Root()
              .AddText("Hello Aspose.SVG")
              .FontFamily("Arial")
              .FontSize("32px")
              .FontVariant("small-caps")   // <-- the method we are demonstrating
              .Fill("black");               // any other attribute you need

        // Save the result
        svgDoc.Save("output.svg");
    }
}
