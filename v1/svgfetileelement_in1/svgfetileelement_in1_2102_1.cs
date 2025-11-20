using System;
using Aspose.Svg;
using Aspose.Svg.Filters;

class Program
{
    static void Main()
    {
        // Load an SVG that already contains an <feTile> element
        var doc = new SVGDocument("sample.svg");

        // Find the first <feTile> element in the document
        var tile = doc.GetElementsByTagName("feTile")[0] as SVGFETileElement;
        if (tile == null)
        {
            Console.WriteLine("<feTile> not found.");
            return;
        }

        // Read the value of the 'in' attribute via the In1 property
        // SVGAnimatedString overrides ToString() to return the underlying string
        string inputSource = tile.In1.ToString();

        Console.WriteLine($"The <feTile> element uses \"{inputSource}\" as its input.");
    }
}
