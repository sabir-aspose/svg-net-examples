using Aspose.Svg;
using Aspose.Svg.Builder;

class Program
{
    static void Main()
    {
        // Create a new SVG document builder
        var svgBuilder = new SVGDocumentBuilder();

        // Add a <switch> element to the root <svg>
        svgBuilder.AddSwitch(switchBuilder =>
        {
            // Inside the switch, add an <image> element
            switchBuilder.AddImage(imageBuilder =>
            {
                // Configure the image – the concrete methods (SetHref, SetX, …)
                // are part of SVGImageElementBuilder.  Use them here as needed.
                // Example (pseudo‑code, replace with real methods):
                // imageBuilder.SetHref("https://example.com/logo.png");
                // imageBuilder.SetX(10);
                // imageBuilder.SetY(20);
                // imageBuilder.SetWidth(200);
                // imageBuilder.SetHeight(100);
            });
        });

        // Save the generated SVG
        svgBuilder.Save("output.svg");
    }
}
