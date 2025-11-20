using System;
using Aspose.Svg;
using Aspose.Svg.DataTypes;      // SVGLength, SVGLength.SVG_LENGTHTYPE_EMS
using Aspose.Svg.Builder;       // SVGBuilderExtensions (optional)

class Program
{
    static void Main()
    {
        // Load a simple SVG that contains a text element with a font‑size expressed in ems.
        var doc = new SVGDocument("sample.svg");

        // Get the first <text> element (for demo purposes).
        var textNode = doc.RootElement.GetElementsByTagName("text")[0];

        // The 'font-size' attribute is exposed as an SVGLength.
        SVGLength fontSize = textNode.GetAttribute("font-size") as SVGLength;

        // Check whether the length is expressed in em units.
        if (fontSize != null && fontSize.UnitType == SVGLength.SVG_LENGTHTYPE_EMS)
        {
            Console.WriteLine($"Font size is {fontSize.Value} em.");
        }

        // Change the size to 2.5 em and write it back.
        fontSize.Value    = 2.5;                     // numeric part
        fontSize.UnitType = SVGLength.SVG_LENGTHTYPE_EMS; // keep the unit as em

        // Save the modified SVG.
        doc.Save("sample_modified.svg");
    }
}
