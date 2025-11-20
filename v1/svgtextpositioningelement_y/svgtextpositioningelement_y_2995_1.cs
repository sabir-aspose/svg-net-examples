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

        // 2. Find the first <text> element (any element that implements SVGTextPositioningElement).
        //    Here we simply use GetElementsByTagName – the returned node can be cast to SVGTextPositioningElement.
        var textNode = (SVGTextPositioningElement)doc.GetElementsByTagName("text")[0];

        // 3. Access the Y animated length list.
        SVGAnimatedLengthList yList = textNode.Y;

        // 4. Print the current Y values (base values) to the console.
        //    SVGAnimatedLengthList implements IEnumerable<SVGLength>, so we can iterate it.
        Console.WriteLine("Current Y coordinates of the <text> element:");
        foreach (var length in yList.BaseVal)   // BaseVal gives the static list
        {
            Console.WriteLine($"  {length.Value}{length.UnitType}");
        }

        // 5. Change the first Y coordinate (static change – no animation involved).
        if (yList.BaseVal.Count > 0)
        {
            yList.BaseVal[0].Value = 150;   // move the first baseline to y = 150 (user units)
        }

        // 6. Save the modified SVG.
        doc.Save("sample_modified.svg");
    }
}
