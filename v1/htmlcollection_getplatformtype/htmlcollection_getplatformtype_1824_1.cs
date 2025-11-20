using System;
using Aspose.Svg;
using Aspose.Svg.Collections;

class Program
{
    static void Main()
    {
        // 1. Load a tiny SVG document from a string
        const string svgContent = @"<svg xmlns='http://www.w3.org/2000/svg' width='100' height='100'>
                                      <rect x='10' y='10' width='80' height='80' fill='green'/>
                                      <circle cx='50' cy='50' r='30' fill='red'/>
                                    </svg>";

        // 2. Parse the SVG
        var document = new SvgDocument();
        document.LoadSvg(svgContent);

        // 3. Get a collection of all <rect> elements
        HTMLCollection rects = document.GetElementsByTagName("rect");

        // 4. Retrieve the ECMAScript object type of that collection
        Type platformType = rects.GetPlatformType();

        // 5. Show the result
        Console.WriteLine($"Platform type of the collection: {platformType.FullName}");
    }
}
