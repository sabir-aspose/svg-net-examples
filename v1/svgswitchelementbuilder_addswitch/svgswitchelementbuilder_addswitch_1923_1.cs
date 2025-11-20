using System;
using Aspose.Svg;
using Aspose.Svg.Builder;

class Program
{
    static void Main()
    {
        // Create a document builder
        var docBuilder = new SVGDocumentBuilder();

        // Add the outer <switch> element
        docBuilder.AddSwitch(outer =>
        {
            // First child of the outer switch – a simple <svg> placeholder
            outer.AddSvg(svg => { /* you could set attributes here */ });

            // Add a nested <switch> inside the outer one
            outer.AddSwitch(inner =>
            {
                // Child of the nested switch – another <svg> placeholder
                inner.AddSvg(innerSvg => { });
            });
        });

        // Build the SVG document and write it to a file
        var document = docBuilder.Build();
        document.Save("NestedSwitch.svg");
    }
}
