using System;
using Aspose.Svg;
using Aspose.Svg.Dom;

class Program
{
    static void Main()
    {
        // 1. Load an SVG that contains a <textPath> element.
        var doc = new SVGDocument("sample.svg");

        // 2. Find the first <textPath> element (any DOM‑search method works).
        var textPath = (SVGTextPathElement)doc.GetElementsByTagName("textPath")[0];

        // 3. Read the current 'method' attribute.
        //    Method is an SVGAnimatedEnumeration – its BaseVal holds the ushort value.
        ushort currentMethod = textPath.Method.BaseVal;

        // 4. Compare it with the constant that represents “stretch”.
        if (currentMethod == SVGTextPathElement.TEXTPATH_METHODTYPE_STRETCH)
        {
            Console.WriteLine("The textPath uses method=\"stretch\" (text is stretched to the path).");
        }
        else
        {
            Console.WriteLine($"The textPath uses another method (value = {currentMethod}).");
        }

        // 5. (Optional) Change the method to “stretch” programmatically.
        //    The enum value 1 corresponds to TextPathMethod.Stretch.
        textPath.Method.BaseVal = SVGTextPathElement.TEXTPATH_METHODTYPE_STRETCH;

        // 6. Save the modified SVG.
        doc.Save("sample_modified.svg");
    }
}
