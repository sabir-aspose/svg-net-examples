using System;
using Aspose.Svg;
using Aspose.Svg.Dom;
using Aspose.Svg.Dom.Css;

class Program
{
    static void Main()
    {
        // 1. Load an SVG document (replace with your own file)
        var doc = new SVGDocument("sample.svg");

        // 2. Get the first element that has a 'clip' style (for demo we just take the root)
        ISVGElement element = doc.RootElement;

        // 3. The 'clip' property is a rect value:  rect(top, right, bottom, left)
        //    Access it through the element's Style collection.
        //    The cast to Rect is safe because the property type is a CSS rect.
        Rect clipRect = (Rect)element.Style["clip"];

        // 4. Read the current values (each side is a CSSPrimitiveValue)
        Console.WriteLine("Original clip rect:");
        Console.WriteLine($"  Top    = {clipRect.Top.GetFloatValue()}");
        Console.WriteLine($"  Right  = {clipRect.Right.GetFloatValue()}");
        Console.WriteLine($"  Bottom = {clipRect.Bottom.GetFloatValue()}");
        Console.WriteLine($"  Left   = {clipRect.Left.GetFloatValue()}");

        // 5. Modify the rectangle – the style is updated automatically
        clipRect.Top.SetFloatValue(5);      // move top edge down to 5px
        clipRect.Right.SetFloatValue(180); // shrink right edge
        clipRect.Bottom.SetFloatValue(120);
        clipRect.Left.SetFloatValue(10);

        // 6. Save the modified SVG
        doc.Save("sample_modified.svg");
    }
}
