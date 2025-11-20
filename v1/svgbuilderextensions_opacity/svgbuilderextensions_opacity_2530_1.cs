using System;
using Aspose.Svg;
using Aspose.Svg.Builder;          // contains the builder classes and the extension methods

class Program
{
    static void Main()
    {
        // 1. Create a new SVG document.
        var svgDoc = new SvgDocument();

        // 2. Build a rectangle (width=200, height=100) and set its opacity to 0.4.
        //    The RectBuilder implements IAttributeSetter / IPresentationAttributeSetter,
        //    therefore the Opacity extension is available.
        var rectBuilder = svgDoc.Root()
                               .Rect(0, 0, 200, 100)   // create <rect …/>
                               .Fill("steelblue")       // set fill colour
                               .Opacity(0.4);           // <-- sets opacity attribute

        // 3. Add the built rectangle to the document.
        rectBuilder.Build();

        // 4. Save the SVG file.
        svgDoc.Save("rectangle-with-opacity.svg");
        Console.WriteLine("SVG saved.");
    }
}
