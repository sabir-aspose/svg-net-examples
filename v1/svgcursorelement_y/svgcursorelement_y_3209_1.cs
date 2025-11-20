using System;
using Aspose.Svg;
using Aspose.Svg.Dom;
using Aspose.Svg.Dom.Svg;

class Program
{
    static void Main()
    {
        // 1. Load an SVG that contains a <cursor> element.
        //    (Replace the path with a real file that has a <cursor> element.)
        var doc = new SVGDocument(@"cursor-example.svg");

        // 2. Find the first <cursor> element in the document.
        var cursor = doc.GetElementsByTagName("cursor")[0] as SVGCursorElement;
        if (cursor == null)
        {
            Console.WriteLine("No <cursor> element found.");
            return;
        }

        // 3. Read the X and Y animated lengths.
        SVGAnimatedLength xAnim = cursor.X;
        SVGAnimatedLength yAnim = cursor.Y;   // <-- the property we are interested in

        // 4. Output the current (base) values.
        //    The underlying SVGLength is accessed through the BaseVal property.
        Console.WriteLine($"Cursor X = {xAnim.BaseVal.Value}{xAnim.BaseVal.Unit}");
        Console.WriteLine($"Cursor Y = {yAnim.BaseVal.Value}{yAnim.BaseVal.Unit}");

        // 5. (Optional) Change the Y offset – you can modify the BaseVal.
        yAnim.BaseVal.Value = 20;   // move the cursor 20 user‑units down
        yAnim.BaseVal.Unit = SVGLengthUnit.User; // keep the same unit type

        // 6. Save the modified SVG.
        doc.Save(@"cursor-modified.svg");
    }
}
