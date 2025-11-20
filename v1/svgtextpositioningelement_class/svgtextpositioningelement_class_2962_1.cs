using System;
using Aspose.Svg;                     // Core SVG API
using Aspose.Svg.Dom;                 // DOM interfaces
using Aspose.Svg.Dom.Svg;             // SVG element types

class Program
{
    static void Main()
    {
        // 1️⃣ Load an existing SVG that contains a <text> element.
        var doc = new SVGDocument("sample.svg");

        // 2️⃣ Find the first <text> element (it derives from SVGTextPositioningElement).
        var textElem = (SVGTextElement)doc.GetElementsByTagName("text")[0];

        // 3️⃣ Read the current positioning values.
        Console.WriteLine("Original X: " + textElem.X.BaseVal[0].Value);
        Console.WriteLine("Original Y: " + textElem.Y.BaseVal[0].Value);

        // 4️⃣ Change the absolute position (x = 150, y = 80).
        textElem.X.BaseVal[0].Value = 150;
        textElem.Y.BaseVal[0].Value = 80;

        // 5️⃣ Optionally, add a relative offset (dx = 20) for the next character.
        textElem.Dx.BaseVal.AppendItem(new SVGLength(20));

        // 6️⃣ Save the modified SVG.
        doc.Save("sample_modified.svg");
    }
}
