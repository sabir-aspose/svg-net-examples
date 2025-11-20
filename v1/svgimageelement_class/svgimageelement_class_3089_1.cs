using System;
using Aspose.Svg;                     // Core SVG API
using Aspose.Svg.Dom;                 // DOM types (SVGDocument, SVGElement, …)

class Program
{
    static void Main()
    {
        // 1. Load an existing SVG that already contains an <image> element.
        var doc = new SVGDocument("sample.svg");

        // 2. Find the first <image> element in the document.
        //    GetElementsByTagName returns a live NodeList; we cast the first item.
        var imageNode = (SVGImageElement)doc.RootElement
                                            .GetElementsByTagName("image")[0];

        // 3. Read the X coordinate (the “x” attribute) of the image.
        //    X is an SVGAnimatedLength – we use its BaseVal to get the concrete value.
        var xValue = imageNode.X.BaseVal.Value;
        Console.WriteLine($"Image X position = {xValue}");

        // 4. (Optional) Change the X position and save the document.
        imageNode.X.BaseVal.Value = xValue + 20;   // move 20 px to the right
        doc.Save("sample_modified.svg");
    }
}
