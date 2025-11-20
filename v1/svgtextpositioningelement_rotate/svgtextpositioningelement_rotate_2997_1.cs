using System;
using Aspose.Svg;
using Aspose.Svg.Dom;
using Aspose.Svg.Dom.Svg;

class Program
{
    static void Main()
    {
        // 1. Load an SVG document that contains a <text> element.
        var doc = new SVGDocument("sample.svg");

        // 2. Find the first <text> element (any element that derives from SVGTextPositioningElement).
        var textElem = doc.RootElement.GetElementsByTagName("text")[0] as SVGTextPositioningElement;
        if (textElem == null)
        {
            Console.WriteLine("No <text> element found.");
            return;
        }

        // 3. Access the Rotate property – it is an SVGAnimatedNumberList.
        SVGAnimatedNumberList rotateList = textElem.Rotate;

        // 4. The list contains one value per character. Print them.
        Console.WriteLine("Rotate values (degrees) for each character:");
        for (int i = 0; i < rotateList.BaseVal.NumberOfItems; i++)
        {
            float angle = rotateList.BaseVal.GetItem(i).Value;
            Console.WriteLine($"  Char {i}: {angle}°");
        }

        // 5. (Optional) Change the rotation of the first character to 45°.
        // rotateList.BaseVal.GetItem(0).Value = 45f;   // uncomment if you need to modify
        // doc.Save("sample_modified.svg");
    }
}
