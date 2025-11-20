using Aspose.Svg;                 // core SVG classes
using Aspose.Svg.Builder;         // the builder API

class Program
{
    static void Main()
    {
        // Create a builder for the root <svg> element
        var svgBuilder = new SVGSVGElementBuilder()
                             .Width("300")                // set width
                             .Height("200")               // set height
                             .ZoomAndPan("magnify");      // enable zoom & pan

        // Build the <svg> element (the Build method is part of the builder pattern)
        var svgElement = svgBuilder.Build();

        // Create a new SVG document and attach the built element as the root
        var document = new SVGDocument();
        document.Root = svgElement;

        // (optional) add a simple shape so the file is not empty
        var rect = document.CreateElement("rect");
        rect.SetAttribute("x", "10");
        rect.SetAttribute("y", "10");
        rect.SetAttribute("width", "100");
        rect.SetAttribute("height", "80");
        rect.SetAttribute("fill", "steelblue");
        document.Root.AppendChild(rect);

        // Save the SVG file
        document.Save("zoomable.svg");
    }
}
