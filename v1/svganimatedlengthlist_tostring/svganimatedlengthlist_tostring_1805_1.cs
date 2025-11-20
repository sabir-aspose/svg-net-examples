using System;
using Aspose.Svg;
using Aspose.Svg.Dom;
using Aspose.Svg.Dom.Svg;

class Program
{
    static void Main()
    {
        // 1. A tiny SVG that contains a line with a stroke‑dasharray attribute.
        const string svg = @"
        <svg xmlns='http://www.w3.org/2000/svg' width='100' height='100'>
            <line x1='0' y1='0' x2='100' y2='100'
                  stroke='black' stroke-dasharray='5 2 3'/>
        </svg>";

        // 2. Load the SVG into an SVGDocument.
        var doc = new SVGDocument();
        doc.LoadSvg(svg);

        // 3. Get the <line> element (the first child of the root <svg> element).
        var line = (SVGLineElement)doc.RootElement.FirstChild;

        // 4. The StrokeDasharray property is of type SVGAnimatedLengthList.
        SVGAnimatedLengthList dashList = line.StrokeDasharray;

        // 5. Convert the list to a string.
        string dashAsString = dashList.ToString();

        // 6. Output the result.
        Console.WriteLine($"stroke-dasharray = {dashAsString}");
        // Expected output (units are added automatically):
        // stroke-dasharray = 5px 2px 3px
    }
}
