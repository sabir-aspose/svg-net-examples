using System;
using Aspose.Svg;
using Aspose.Svg.Builder;

class Program
{
    static void Main()
    {
        // Create a new SVG document builder
        var svg = new SVGDocumentBuilder()
            // Insert a <style> element and define a CSS class
            .AddStyle(style =>
            {
                // The SVGStyleElementBuilder exposes a method to set the
                // raw CSS text that will become the content of the <style> tag.
                // (The exact method name may vary – the idea is to supply the CSS.)
                style.SetContent(@"
                    .myRect {
                        fill: red;
                        stroke: black;
                        stroke-width: 2;
                    }");
            })
            // Add a rectangle that uses the CSS class defined above
            .AddRect(rect =>
            {
                rect.X(20).Y(30).Width(150).Height(80).Class("myRect");
            })
            // Build the SVG document object
            .Build();

        // Save the result
        svg.Save("styled.svg");
    }
}
