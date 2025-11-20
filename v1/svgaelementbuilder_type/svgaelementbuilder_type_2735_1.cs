using System;
using Aspose.Svg;
using Aspose.Svg.Builder;

class Program
{
    static void Main()
    {
        // Create a new SVG document
        using (var document = new SVGDocument())
        {
            // Build an <a> element that points to a PNG image
            var aBuilder = new SVGAElementBuilder()
                .Href("https://example.com/logo.png")   // link target
                .Target("_blank")                       // open in new tab/window
                .Type("image/png");                     // <-- set the media type

            // Add a simple rectangle inside the link so we can see something clickable
            var rectBuilder = new SVGRectElementBuilder()
                .X(10).Y(10).Width(200).Height(100)
                .Fill("lightgray")
                .Stroke("black");

            // Assemble the SVG tree
            var root = document.RootElement;
            root.AppendChild(aBuilder.Build());          // <a …>
            aBuilder.Build().AppendChild(rectBuilder.Build());

            // Save the SVG
            document.Save("linked-image.svg");
        }

        Console.WriteLine("SVG file created.");
    }
}
