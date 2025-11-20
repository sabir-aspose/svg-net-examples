using Aspose.Svg;
using Aspose.Svg.Builder;

class Program
{
    static void Main()
    {
        // Create a new SVG document builder
        var svgBuilder = new SVGDocumentBuilder();

        // Add a <text> element with a <tspan> child
        svgBuilder.AddText(text =>
        {
            text.X(10).Y(30)                     // position of the text
                .AddTSpan(tspan =>               // create a <tspan>
                {
                    tspan.Text("Hello, Aspose!") // the actual text content

                          // ---- Add a <style> element inside the <tspan> ----
                          .AddStyle(style => style
                              .Type("text/css")); // set the style element's type attribute
                });
        });

        // Save the SVG file
        svgBuilder.Build().Save("tspan-with-style.svg");
    }
}
