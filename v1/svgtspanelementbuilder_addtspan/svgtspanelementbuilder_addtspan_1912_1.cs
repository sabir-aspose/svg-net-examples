using Aspose.Svg;
using Aspose.Svg.Builder;

class Program
{
    static void Main()
    {
        // Create an empty SVG document.
        var doc = new SVGDocument();

        // Start building the SVG content.
        var builder = new SVGBuilder(doc);

        // <text> element with a nested <tspan> that itself contains another <tspan>.
        builder.AddText(text =>
        {
            // First (outer) tspan.
            text.AddTSpan(outer =>
            {
                // Optional: add a style to the outer tspan.
                outer.AddStyle(style => style.Fill = "red");

                // Nested (inner) tspan.
                outer.AddTSpan(inner =>
                {
                    // Optional: style for the inner tspan.
                    inner.AddStyle(style => style.Fill = "blue");
                });
            });
        });

        // Save the resulting SVG.
        doc.Save("nested-tspan.svg");
    }
}
