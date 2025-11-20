using Aspose.Svg;
using Aspose.Svg.Builder;

class Program
{
    static void Main()
    {
        // 1. Create an empty SVG document.
        var doc = new SVGDocument();

        // 2. Get the root <svg> element builder.
        var root = doc.Root();

        // 3. Add a <text> element and set its writing‑mode to vertical (right‑to‑left).
        root
            .AddText("Vertical text")
            .X(10)                     // optional position
            .Y(20)
            .FontSize(16)
            .WritingMode(WritingMode.VerticalRl); // ← the API we are demonstrating

        // 4. Save the SVG.
        doc.Save("vertical_text.svg");
    }
}
