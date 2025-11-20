using System;
using Aspose.Svg;
using Aspose.Svg.Dom;          // SVG DOM classes
using Aspose.Svg.Dom.Svg;      // SVG element classes

class Program
{
    static void Main()
    {
        // 1. Load a simple SVG document.
        var doc = new SVGDocument();
        doc.Load("sample.svg");               // sample.svg contains a <rect> with width="100"

        // 2. Find the first <rect> element.
        var rect = (SVGRectElement)doc.RootElement.GetElementsByTagName("rect")[0];

        // 3. The "width" attribute is an animated integer.
        //    Its type in the DOM is SVGAnimatedInteger.
        SVGAnimatedInteger widthAnim = rect.Width;

        // 4. Convert the animated integer to a string.
        string widthAsString = widthAnim.ToString();

        // 5. Show the result.
        Console.WriteLine($"The <rect> width is: {widthAsString}");
    }
}
