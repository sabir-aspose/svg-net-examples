using System;
using Aspose.Svg;
using Aspose.Svg.Paths;

class Program
{
    static void Main()
    {
        // 1. Create an empty SVG document.
        var document = new SVGDocument();

        // 2. Add a <path> element to the document.
        var pathElement = new SVGPathElement(document);
        document.Root.AppendChild(pathElement);

        // 3. Create a relative "lineto" segment (command “l 50 0”).
        SVGPathSegLinetoRel relLine = pathElement.CreateSVGPathSegLinetoRel(50f, 0f);

        // 4. Use the base‑class members.
        Console.WriteLine($"Type (numeric) : {relLine.PathSegType}");
        Console.WriteLine($"Type (letter)  : {relLine.PathSegTypeAsLetter}");
        Console.WriteLine($"End point (X)  : {relLine.X}");
        Console.WriteLine($"End point (Y)  : {relLine.Y}");

        // 5. Put the segment into a segment list and assign it to the path.
        var segList = new SVGPathSegList(new SVGPathSeg[] { relLine });
        pathElement.PathSegList = segList;   // PathSegList property is part of SVGPathElement.

        // (Optional) Save the SVG to verify the result.
        document.Save("output.svg");
    }
}
