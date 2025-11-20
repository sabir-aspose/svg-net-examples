using Aspose.Svg;
using Aspose.Svg.Builder;          // builder classes and extension methods

class Program
{
    static void Main()
    {
        // 1️⃣ Create an empty SVG document
        var svg = new SvgDocument();

        // 2️⃣ Add a <text> element that contains a <textPath>
        svg.RootElement.AddText(textBuilder =>
        {
            // Add the <textPath> and configure it
            textBuilder.AddTextPath(textPathBuilder =>
            {
                // ── Define the geometry the text will follow ──
                textPathBuilder.Path(p => p
                    .AddPathSegment("M 10 80 Q 95 10 180 80"));   // simple quadratic‑bezier curve

                // ── The actual string that will be rendered on the path ──
                textPathBuilder.AddContent("Hello Aspose.SVG");
            });
        });

        // 3️⃣ Save the resulting SVG file
        svg.Save("textpath.svg");
    }
}
