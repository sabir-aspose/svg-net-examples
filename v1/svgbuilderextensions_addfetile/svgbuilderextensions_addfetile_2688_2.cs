using Aspose.Svg;
using Aspose.Svg.Builder;

public class FeTileSample
{
    public static void CreateSvgWithFeTile()
    {
        // 1️⃣ Create an empty SVG document.
        var doc = new SvgDocument();

        // 2️⃣ Start building the SVG tree.
        doc.Builder()
            // <svg> root element
            .AddSvg(svg =>
            {
                // <defs> – container for definitions (filters, etc.)
                svg.AddDefs(defs =>
                {
                    // <filter id="tileFilter">
                    defs.AddFilter(filter =>
                    {
                        // 3️⃣ Add the <feTile> primitive.
                        filter.AddFeTile(
                            @in: "SourceGraphic",   // take the original graphic
                            result: "tiled",        // name of the output
                            x: 0,                   // tile origin X
                            y: 0,                   // tile origin Y
                            width: 30,              // tile width
                            height: 30);            // tile height
                    });
                });

                // <rect> that uses the filter we just defined.
                svg.AddRect(rect =>
                {
                    rect.X = 0;
                    rect.Y = 0;
                    rect.Width = 200;
                    rect.Height = 200;
                    rect.Fill = "url(#tileFilter)";   // apply the filter
                });
            });

        // 4️⃣ Save the SVG file.
        doc.Save("FeTileExample.svg");
    }
}
