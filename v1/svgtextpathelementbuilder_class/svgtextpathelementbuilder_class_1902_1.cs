using Aspose.Svg;
using Aspose.Svg.Builder;

class Program
{
    static void Main()
    {
        // 1. Create an empty SVG document.
        var doc = new SVGDocument();

        // 2. Add a simple path that the text will follow.
        var pathBuilder = new SVGPathElementBuilder();
        pathBuilder.D = "M 20 80 Q 100 10 180 80";   // quadratic‑bezier curve
        pathBuilder.Stroke = "black";
        pathBuilder.Fill = "none";
        pathBuilder.Id = "myPath";                  // id used by <textPath>
        var path = doc.RootElement.AppendChild(pathBuilder.Build());

        // 3. Build a <textPath> element.
        var textPathBuilder = new SVGTextPathElementBuilder();

        //   a) Reference the path created above (href attribute).
        //      The `Configurations` collection lets us set arbitrary attributes.
        textPathBuilder.Configurations["href"] = "#myPath";

        //   b) Add a <tspan> that contains the text to be rendered on the path.
        textPathBuilder.AddTSpan(tspan =>
        {
            tspan.Text = "Hello, Aspose.SVG!";
            tspan.Fill = "blue";
            tspan.FontSize = "16";
        });

        // 4. Insert the <textPath> into a <text> element (required by the SVG spec).
        var textBuilder = new SVGTextElementBuilder();
        textBuilder.AddTextPath(tp => tp = textPathBuilder);   // attach the built textPath
        var text = doc.RootElement.AppendChild(textBuilder.Build());

        // 5. Save the SVG file.
        doc.Save("TextPathExample.svg");
    }
}
