using Aspose.Svg;
using Aspose.Svg.Builder;

class Program
{
    static void Main()
    {
        // 1. Create an empty SVG document.
        var doc = new SVGDocument();

        // 2. Build a <textPath> element.
        var textPath = new SVGTextPathElementBuilder()
            // Set the 'method' attribute – here we choose Align.
            .Method(TextPathMethod.Align)

            // Add a <tspan> that holds the actual text.
            .AddTSpan(t => t.Text("Hello, Aspose.SVG!"));

        // 3. Append the <textPath> to the root <svg> element.
        doc.RootElement.AddChild(textPath);

        // 4. Save the SVG (optional – just to see the result).
        doc.Save("TextPathMethodExample.svg");
    }
}
