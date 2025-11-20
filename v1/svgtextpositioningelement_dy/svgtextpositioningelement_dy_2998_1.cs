using System;
using Aspose.Svg;
using Aspose.Svg.Dom;
using Aspose.Svg.Dom.Svg;
using Aspose.Svg.Dom.Svg.SvgDom;   // for SVGLength

class Program
{
    static void Main()
    {
        // 1. Create a new SVG document
        var doc = new SVGDocument();

        // 2. Add a <text> element
        var text = (SVGTextElement)doc.CreateElementNS(SVGNamespace.SVG, "text");
        text.TextContent = "Hello Aspose!";
        text.SetAttribute("x", "20");   // start position
        text.SetAttribute("y", "40");
        doc.RootElement.AppendChild(text);

        // 3. Set the vertical offset using the Dy property
        //    (equivalent to: <text dy="15"> … </text>)
        var dyList = text.Dy;                     // SVGAnimatedLengthList
        dyList.BaseVal.Clear();                   // remove any existing values
        dyList.BaseVal.AppendItem(
            new SVGLength(doc) { Value = 15, UnitType = SVGLengthUnitType.Number });

        // 4. Save the SVG so you can see the result
        doc.Save("TextWithDy.svg");
        Console.WriteLine("SVG saved – the <text> element now has dy=\"15\".");
    }
}
