using System;
using Aspose.Svg;                 // Core SVG classes
using Aspose.Svg.DataTypes;       // SVGLength, etc.

class Program
{
    static void Main()
    {
        // -------------------------------------------------
        // 1️⃣ Obtain an SVGSVGElement – normally the root <svg>
        //    element of a loaded document. Here we only show the
        //    usage of CreateSVGLength, so the acquisition is
        //    represented by a placeholder method.
        // -------------------------------------------------
        SVGSVGElement svgRoot = LoadSvgRoot();   // <-- obtain from your SVG document

        // -------------------------------------------------
        // 2️⃣ Create a standalone SVGLength (value = 0 user units)
        // -------------------------------------------------
        SVGLength length = svgRoot.CreateSVGLength();

        // -------------------------------------------------
        // 3️⃣ Inspect the default value (ToString is provided by SVGLength)
        // -------------------------------------------------
        Console.WriteLine($"Created length: {length.ToString()}");
        // Output: Created length: 0
    }

    // ----------------------------------------------------------------------
    // Helper that would normally load an SVG file and return its <svg> element.
    // The implementation is omitted because the focus of this snippet is the
    // CreateSVGLength call, which is the only API element required.
    // ----------------------------------------------------------------------
    static SVGSVGElement LoadSvgRoot()
    {
        // Example (not shown): 
        //   var doc = new SvgDocument("example.svg");
        //   return (SVGSVGElement)doc.RootElement;
        return null;   // placeholder – replace with real loading code
    }
}
