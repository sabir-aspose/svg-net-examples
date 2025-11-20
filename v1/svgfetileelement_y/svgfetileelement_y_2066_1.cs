using System;
using Aspose.Svg;
using Aspose.Svg.DataTypes;   // for SVGAnimatedLength

class Program
{
    static void Main()
    {
        // Load an SVG that contains an <feTile> element.
        // (Replace "sample.svg" with your own file.)
        var document = new SVGDocument("sample.svg");

        // Find the first <feTile> element in the document.
        // The DOM API is the same as for other SVG elements.
        var feTile = (SVGFETileElement)document.RootElement
                                            .GetElementsByTagName("feTile")[0];

        // Access the Y attribute (vertical offset).
        SVGAnimatedLength yAttr = feTile.Y;

        // Print the current (base) value.
        Console.WriteLine("feTile Y = " + yAttr.ToString());

        // If you need to change the offset, assign a new length string.
        // (The exact setter depends on the SVGAnimatedLength implementation.)
        // yAttr.BaseVal = new SVGLength("20px");   // <-- illustrative only
    }
}
