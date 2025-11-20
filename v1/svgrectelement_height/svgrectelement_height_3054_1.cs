using System;
using Aspose.Svg;                     // Core SVG classes
using Aspose.Svg.Dom;                 // DOM interfaces (e.g., SVGDocument)

class Program
{
    static void Main()
    {
        // 1. Load an SVG file that contains a <rect> element.
        using (var document = new SVGDocument("sample.svg"))
        {
            // 2. Find the first <rect> element.
            var rectNode = document.GetElementsByTagName("rect")[0] as SVGRectElement;
            if (rectNode == null)
            {
                Console.WriteLine("No <rect> element found.");
                return;
            }

            // 3. Access the Height property (SVGAnimatedLength).
            SVGAnimatedLength heightAnim = rectNode.Height;

            // 4. The base (static) value is stored in the Length object.
            //    We can read its numeric value via the ToString() representation.
            Console.WriteLine($"Rect height attribute: {heightAnim.BaseVal}");

            // 5. (Optional) If you need the raw float value, you can parse it:
            //    (Assumes the Length is expressed in user units, e.g., pixels)
            float heightValue = float.Parse(heightAnim.BaseVal.Value);
            Console.WriteLine($"Height as float: {heightValue}");
        }
    }
}
