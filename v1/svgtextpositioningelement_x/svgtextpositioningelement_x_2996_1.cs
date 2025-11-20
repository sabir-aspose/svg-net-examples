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

        // 2. Find the first <text> element.
        var textElem = (SVGTextElement)doc.GetElementsByTagName("text")[0];

        // 3. Read the animated X‑list (the 'x' attribute).
        SVGAnimatedLengthList xList = textElem.X;
        Console.WriteLine($"Number of X values: {xList.BaseVal.Count}");

        // 4. Change the horizontal position by updating the underlying attribute.
        //    (The Attributes collection is part of the base DOM API and is confirmed in the docs.)
        textElem.Attributes["x"] = "120";   // move the text to x = 120 units

        // 5. Save the modified SVG.
        doc.Save("sample_modified.svg");
    }
}
