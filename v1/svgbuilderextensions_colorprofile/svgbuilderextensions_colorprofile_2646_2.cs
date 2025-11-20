using Aspose.Svg;               // Core SVG classes
using Aspose.Svg.Builder;       // Builder extensions (including ColorProfile)

class Program
{
    static void Main()
    {
        // Create a new, empty SVG document.
        var svgDoc = new SVGDocument();

        // Set the 'color-profile' attribute on the root <svg> element.
        // Here we use the standard sRGB profile name.
        svgDoc.ColorProfile("sRGB");

        // (Optional) add more content to the document here...

        // Save the SVG file – the root element now contains:
        // <svg color-profile="sRGB" …>
        svgDoc.Save("ColorProfileExample.svg");
    }
}
