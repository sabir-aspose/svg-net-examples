using Aspose.Svg;
using Aspose.Svg.Builder;

class Program
{
    static void Main()
    {
        // 1. Create an empty SVG document
        var doc = new SVGDocument();

        // 2. Build the root <svg> element
        doc.RootElementBuilder()
           .AddSvg(svg =>
           {
               // 3. Add an <image> element that points to an external PNG file
               svg.AddImage(
                   href: "https://example.com/logo.png",   // URL or file path of the image
                   x: 10,                                 // X‑coordinate (user units)
                   y: 20,                                 // Y‑coordinate (user units)
                   width: 200,                            // Desired width
                   height: 100,                           // Desired height
                   preserveAspectRatio: null,             // optional – keep default behaviour
                   configure: img => { /* further tweaks if needed */ });
           });

        // 4. Save the generated SVG
        doc.Save("output.svg");
    }
}
