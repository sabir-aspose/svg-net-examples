using System;
using Aspose.Svg;                     // Core namespace
using Aspose.Svg.Dom;                // DOM classes
using Aspose.Svg.Dom.Svg;            // SVG element classes

class Program
{
    static void Main()
    {
        // 1. Load a tiny SVG document (could also be loaded from a file/stream)
        const string svgContent = @"
        <svg xmlns='http://www.w3.org/2000/svg' width='100' height='100'>
            <rect id='myRect' x='10' y='10' width='80' height='80' fill='orange'/>
        </svg>";

        // Parse the SVG string into an SvgDocument
        var doc = new SvgDocument();
        doc.LoadSvg(svgContent);

        // 2. Find the <rect> element by its id
        var rect = (SvgRectElement)doc.GetElementById("myRect");

        // 3. The Id property is an SVGAnimatedString.
        //    Calling ToString() returns the current id value.
        string currentId = rect.Id.ToString();

        Console.WriteLine($"The rectangle's id is: {currentId}");
    }
}
