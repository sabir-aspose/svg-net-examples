using System;
using Aspose.Svg;
using Aspose.Svg.Dom;
using Aspose.Svg.Dom.Css;   // contains CSSPrimitiveValue

class Program
{
    static void Main()
    {
        // 1. Load (or create) an SVG document.
        var doc = new SVGDocument();                     // empty document
        var rect = doc.CreateElement("rect");            // <rect>
        rect.SetAttribute("width", "100");               // default width
        rect.SetAttribute("height", "100");              // default height
        doc.RootElement.AppendChild(rect);

        // 2. Obtain the CSSStyleDeclaration of the element.
        //    (Every SVGElement has a .Style property that returns a CSSStyleDeclaration.)
        CSSStyleDeclaration style = rect.Style;

        // 3. Get the CSSPrimitiveValue for a property (e.g., "font-size").
        //    The property must already exist or you can create a new one.
        //    Here we create a new primitive value manually for demonstration.
        CSSPrimitiveValue fontSize = new CSSPrimitiveValue();

        // 4. Set the value using the vmax unit.
        //    The string part is the numeric value; the unit is identified by CSS_VMAX.
        //    This will produce “5vmax”.
        fontSize.SetStringValue(CSSPrimitiveValue.CSS_VMAX, "5");

        // 5. Assign the primitive value back to the style declaration.
        //    The SetProperty method accepts a property name and a CSSPrimitiveValue.
        style.SetProperty("font-size", fontSize);

        // 6. Save the SVG – the <rect> now has a font‑size of 5vmax.
        doc.Save("output.svg");
        Console.WriteLine("SVG saved with font-size expressed in vmax.");
    }
}
