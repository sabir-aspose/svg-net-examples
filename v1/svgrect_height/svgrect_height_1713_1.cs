using System;
using Aspose.Svg;
using Aspose.Svg.DataTypes;          // SVGRect lives here
using Aspose.Svg.Builder;           // optional – shows how Height can be set on a builder

class Program
{
    static void Main()
    {
        // 1. Create a rectangle data structure
        SVGRect rect = new SVGRect
        {
            X = 10f,          // left‑most coordinate
            Y = 20f,          // top‑most coordinate
            Width  = 150f,    // width in user units
            Height = 80f      // <-- set the height
        };

        // 2. Read back the height
        Console.WriteLine($"Rectangle height = {rect.Height} user units");

        // 3. (Optional) Use the Height value when building an actual <rect> element
        //    – the builder extension sets the “height” attribute on the element.
        SvgDocument doc = new SvgDocument();
        var rectBuilder = doc.RootElement
                             .AddRect()                 // creates a <rect> builder
                             .X(rect.X).Y(rect.Y)       // set position
                             .Width(rect.Width)         // set width
                             .Height(rect.Height);      // <-- uses the Height property

        // Save the SVG just to prove it works (file I/O omitted for brevity)
        // doc.Save("example.svg");
    }
}
