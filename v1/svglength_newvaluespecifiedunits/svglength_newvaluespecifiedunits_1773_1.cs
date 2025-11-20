using System;
using Aspose.Svg;
using Aspose.Svg.Dom;
using Aspose.Svg.DataTypes;   // SVGLength, SVGLengthUnitType, …

class Program
{
    static void Main()
    {
        // Load an SVG file that contains a <rect> element.
        var doc = new SVGDocument("input.svg");

        // Find the first <rect> element.
        var rect = (SVGRectElement)doc.RootElement.GetElementsByTagName("rect")[0];

        // The Width property is an SVGLength instance.
        SVGLength width = rect.Width;

        // Change the width to 30 mm (replace the old value and its unit).
        // SVGLengthUnitType.SVG_LENGTHTYPE_MM is the constant for “mm”.
        width.NewValueSpecifiedUnits(
            SVGLengthUnitType.SVG_LENGTHTYPE_MM, // unit type
            30f);                               // value in the chosen units

        // The change is reflected automatically; save the modified SVG.
        doc.Save("output.svg");
    }
}
