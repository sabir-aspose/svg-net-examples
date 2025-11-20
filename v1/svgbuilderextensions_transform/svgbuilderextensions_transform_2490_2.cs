using System;
using Aspose.Svg;
using Aspose.Svg.Builder;          // contains the builder extensions
using Aspose.Svg.DataTypes;       // for SVGTransform constants if needed

class Program
{
    static void Main()
    {
        // 1. Create an empty SVG document
        var doc = new SvgDocument();

        // 2. Build a rectangle (width=200, height=100) inside the root <svg>
        doc.Root()
           .Rect(0, 0, 200, 100)                     // create <rect>
           .Fill("orange")                           // set fill colour
           // 3. Add a transform: first translate, then rotate 45°
           .Transform(tb => tb
               .Translate(50, 30)                    // move 50px right, 30px down
               .Rotate(45))                          // rotate around (0,0)

           // 4. Finish the builder chain (no further calls needed here)
           ;

        // 5. Save the SVG file
        doc.Save("transformed-rect.svg");
    }
}
