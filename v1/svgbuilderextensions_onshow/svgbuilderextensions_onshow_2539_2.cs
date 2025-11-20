using Aspose.Svg;
using Aspose.Svg.Builder;          // contains the builder classes and the extension methods

class Program
{
    static void Main()
    {
        // Create a rectangle builder – any builder that implements
        // ISVGElementBuilder & IGlobalEventAttributeSetter can be used.
        var rectBuilder = new SvgRectBuilder()
            .WithWidth(120)                     // set size (illustrative – typical builder method)
            .WithHeight(80)
            .WithX(30)
            .WithY(20)

            // Attach JavaScript that runs when the context‑menu is shown
            .OnShow("showContextMenu(evt);");

        // Build the SVG document and add the rectangle
        var svgDoc = new SvgDocument();
        svgDoc.RootElement.AppendChild(rectBuilder.Build());

        // Save the result
        svgDoc.Save("rectangle-with-onshow.svg");
    }
}
