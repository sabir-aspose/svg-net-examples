using System;
using Aspose.Svg;
using Aspose.Svg.Dom;
using Aspose.Svg.Dom.Svg;

class Program
{
    static void Main()
    {
        // 1. Load an SVG that contains a <use> element.
        //    (Assume the file “sample.svg” has: <use id="myUse" href="#shape" height="50px"/> )
        var document = new SVGDocument("sample.svg");

        // 2. Find the <use> element by its id.
        var useElement = (SVGUseElement)document.GetElementById("myUse");

        // 3. Read the current height.
        //    SVGAnimatedLength exposes the base (static) value via BaseVal.
        var currentHeight = useElement.Height.BaseVal.Value;
        Console.WriteLine($"Current <use> height = {currentHeight} {useElement.Height.BaseVal.UnitType}");

        // 4. Change the height to 120 px.
        //    The BaseVal property is writable – assign a new length value.
        useElement.Height.BaseVal.Value = 120;
        useElement.Height.BaseVal.UnitType = SVGUnitTypes.SVG_UNIT_TYPE_PX; // optional, default is px

        // 5. Save the modified SVG.
        document.Save("sample_modified.svg");
        Console.WriteLine("Height updated and SVG saved.");
    }
}
