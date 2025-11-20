using System;
using Aspose.Svg;
using Aspose.Svg.Filters;          // SVGFECompositeElement
using Aspose.Svg.Dom;              // SVGDocument, SVGAnimatedLength

class Program
{
    static void Main()
    {
        // -------------------------------------------------------------
        // 1. Load an SVG that contains a filter with <feComposite width="120px">
        // -------------------------------------------------------------
        using (var doc = new SVGDocument("input.svg"))
        {
            // ---------------------------------------------------------
            // 2. Locate the first <feComposite> element in the document
            // ---------------------------------------------------------
            var feComposite = doc.RootElement
                                 .GetElementsByTagName("feComposite")[0] 
                                 as SVGFECompositeElement;

            if (feComposite == null)
            {
                Console.WriteLine("No <feComposite> element found.");
                return;
            }

            // ---------------------------------------------------------
            // 3. Read the Width attribute via the SVGAnimatedLength object
            // ---------------------------------------------------------
            SVGAnimatedLength widthAnim = feComposite.Width;   // read‑only property
            var baseLength = widthAnim.BaseVal;                // static length value

            // Numeric value (e.g., 120) and its unit (e.g., UnitType.Px)
            double value = baseLength.Value;
            var unit   = baseLength.UnitType;   // UnitType enum from Aspose.Svg.Drawing

            Console.WriteLine($"<feComposite> width = {value}{unit}");
        }
    }
}
