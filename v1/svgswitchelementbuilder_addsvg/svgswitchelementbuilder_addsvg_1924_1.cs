using Aspose.Svg;
using Aspose.Svg.Builder;

class Program
{
    static void Main()
    {
        // Create a document builder (the root of the SVG tree)
        var docBuilder = new SVGDocumentBuilder();

        // Add a <switch> element to the document
        docBuilder.AddSwitch(switchBuilder =>
        {
            // Inside the <switch>, add an inner <svg> element
            switchBuilder.AddSvg(innerSvgBuilder =>
            {
                // Example configuration of the inner <svg>
                // (you can set attributes, add shapes, etc. here)
                innerSvgBuilder.SetAttribute("width",  "200");
                innerSvgBuilder.SetAttribute("height", "200");
                innerSvgBuilder.SetAttribute("viewBox", "0 0 200 200");
            });
        });

        // Build the SVG DOM and save it to a file
        var svgDocument = docBuilder.Build();
        svgDocument.Save("SwitchWithInnerSvg.svg");
    }
}
