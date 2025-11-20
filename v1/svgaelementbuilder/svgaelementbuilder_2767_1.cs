using System;
using Aspose.Svg;
using Aspose.Svg.Builder;

class Program
{
    static void Main()
    {
        // 1. Create an empty SVG document.
        var svgDoc = new SvgDocument();

        // 2. Build an <a> element that points to a remote image.
        var aBuilder = new SVGAElementBuilder()
                           .Download("my‑picture.png");   // set the download attribute

        // 3. (Optional) add a child element – e.g., a simple rectangle that will be
        //    the clickable area of the link.
        var rectBuilder = new SVGRectElementBuilder()
                              .X(10).Y(10).Width(200).Height(100); // properties exist for rect

        // 4. Append the rectangle to the <a> element.
        aBuilder.AddChild(rectBuilder);   // AddChild is inherited from the base builder

        // 5. Append the finished <a> element to the SVG document root.
        svgDoc.Root.AppendChild(aBuilder.Build());

        // 6. Save the SVG file.
        svgDoc.Save("anchor_example.svg");
        Console.WriteLine("SVG with <a> element created.");
    }
}
