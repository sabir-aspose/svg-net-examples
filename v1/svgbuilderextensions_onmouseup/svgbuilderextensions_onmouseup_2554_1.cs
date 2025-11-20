using System;
using Aspose.Svg;                     // Core SVG types
using Aspose.Svg.Builder;            // Builder extensions (including OnMouseUp)

class Program
{
    static void Main()
    {
        // 1. Create an empty SVG document
        var svgDoc = new SvgDocument();

        // 2. Build a <rect> element and attach an onmouseup handler
        //    (any builder that implements ISVGElementBuilder & IGlobalEventAttributeSetter works)
        svgDoc.RootElement()
              .AddRect(                     // creates a rectangle builder
                  x: 20, y: 20,
                  width: 160, height: 100)
              .SetFill("lightblue")        // ordinary attribute setters
              .OnMouseUp("alert('Mouse button released!')"); // <-- our call

        // 3. Save the SVG file
        svgDoc.Save("rectangle-with-mouseup.svg");
        Console.WriteLine("SVG saved.");
    }
}
