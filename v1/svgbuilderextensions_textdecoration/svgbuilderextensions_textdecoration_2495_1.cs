using Aspose.Svg;
using Aspose.Svg.Builder;

class Program
{
    static void Main()
    {
        // Create an empty SVG document.
        var doc = new SVGDocument();

        // Build the root <svg> element and add a <text> element.
        doc.RootElement
            // Add a text element at (50,100) with the given string.
            .AddText(
                content: "Hello Aspose.SVG",
                x: 50,               // X‑coordinate
                y: 100)              // Y‑coordinate
            // Apply underline and line‑through decorations.
            .TextDecoration(underline: true, lineThrough: true);

        // Save the result.
        doc.Save("decorated_text.svg");
    }
}
