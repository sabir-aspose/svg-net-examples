using System;
using Aspose.Svg;
using Aspose.Svg.Builder;

class Program
{
    static void Main()
    {
        // Create an SVG document builder
        var svgBuilder = new SVGDocumentBuilder();

        // Add the root <svg> element
        svgBuilder.AddSvg(svg =>
        {
            // Add a <text> element
            svg.AddText(text =>
            {
                // Set the text content
                text.Content("Hello, Aspose.SVG!");

                // Set language attribute (example of a confirmed method)
                text.Lang("en");

                // Example of a typical attribute setter – here we would use Dy
                // text.Dy("1.2em");   // <-- this line would set the vertical offset

                // You can also set a CSS class (another confirmed method)
                text.Class("title");
            });
        });

        // Save the SVG file
        svgBuilder.Build().Save("output.svg");
    }
}
