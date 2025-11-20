using System;
using Aspose.Svg;
using Aspose.Svg.Dom;
using Aspose.Svg.Dom.Css;

class Program
{
    static void Main()
    {
        // 1. Load an SVG document
        var doc = new SVGDocument("sample.svg");

        // 2. Get the first element that has a 'clip' style (for demo purposes)
        //    In a real scenario you would locate the element you need.
        var element = doc.RootElement.GetElementsByTagName("g")[0] as Element;

        // 3. Obtain the CSS property value as a Rect object
        //    The 'clip' property is stored as a CSSPrimitiveValue that can be cast to Rect.
        var clipValue = element.GetStyleProperty("clip") as CSSPrimitiveValue;
        var rect = clipValue?.GetRectValue();   // GetRectValue returns a Rect instance

        if (rect != null)
        {
            // 4. Read the current bottom coordinate
            CSSPrimitiveValue bottom = rect.Bottom;
            Console.WriteLine($"Current bottom = {bottom.GetFloatValue()}");

            // 5. (Optional) Change the bottom coordinate to 150px
            bottom.SetFloatValue(150f, CSSPrimitiveValue.CSSPrimitiveType.CSS_PX);
            Console.WriteLine($"New bottom set to {rect.Bottom.GetFloatValue()}");
        }
        else
        {
            Console.WriteLine("No rect() clip style found on the element.");
        }
    }
}
