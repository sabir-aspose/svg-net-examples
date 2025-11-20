using System;
using Aspose.Svg;                 // Core Aspose.SVG namespace
using Aspose.Svg.Dom;             // DOM classes (SVGDocument, SVGImageElement)

class Program
{
    static void Main()
    {
        // 1. Load an SVG file that contains an <image> element.
        var doc = new SVGDocument("sample.svg");

        // 2. Find the first <image> element in the document.
        var image = doc.GetElementsByTagName("image")[0] as SVGImageElement;
        if (image == null)
        {
            Console.WriteLine("No <image> element found.");
            return;
        }

        // 3. Access the Height property (SVGAnimatedLength).
        SVGAnimatedLength heightAnim = image.Height;

        // 4. The base (static) value of the length can be read from BaseVal.
        //    (BaseVal is part of SVGAnimatedLength – it holds the current length.)
        var heightValue = heightAnim.BaseVal.Value;   // value in the length’s unit
        var heightUnit  = heightAnim.BaseVal.Unit;    // e.g., LengthType.Px

        Console.WriteLine($"Image height = {heightValue}{heightUnit}");
    }
}
