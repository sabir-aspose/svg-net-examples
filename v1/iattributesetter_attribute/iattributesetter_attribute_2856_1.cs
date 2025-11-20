using System;
using Aspose.Svg;                     // Core SVG types
using Aspose.Svg.Builder;             // Builder interfaces (IAttributeSetter, etc.)

class Program
{
    static void Main()
    {
        // 1. Create a new SVG document.
        var svgDoc = new SvgDocument();

        // 2. Get the root <svg> element builder.
        //    The root element implements IAttributeSetter, so we can set attributes on it.
        IAttributeSetter root = svgDoc.Root();

        // 3. Set some core attributes on the <svg> element.
        root.Attribute("width",  "200");
        root.Attribute("height", "200");
        root.Attribute("viewBox", "0 0 200 200");

        // 4. Add a <rect> element and set its attributes.
        var rectBuilder = svgDoc.Root().AddRect();   // returns a builder that also implements IAttributeSetter
        IAttributeSetter rect = rectBuilder;
        rect.Attribute("x",      "20");
        rect.Attribute("y",      "30");
        rect.Attribute("width",  "160");
        rect.Attribute("height", "140");
        rect.Attribute("fill",   "lightblue");
        rect.Attribute("stroke", "darkblue");
        rect.Attribute("stroke-width", "3");

        // 5. Save the SVG to a file.
        svgDoc.Save("example.svg");
        Console.WriteLine("SVG file created: example.svg");
    }
}
