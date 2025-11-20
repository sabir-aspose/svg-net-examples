using System;
using Aspose.Svg;
using Aspose.Svg.Filters;   // namespace that contains SVGFEConvolveMatrixElement

class Program
{
    static void Main()
    {
        // 1. Load an SVG that contains an <feConvolveMatrix> element.
        //    (Assume the file has an element with id="myConvolve")
        using (var document = new SVGDocument("filter-example.svg"))
        {
            // 2. Find the element by its id.
            var element = document.GetElementById("myConvolve");

            // 3. Cast to the specific filter‑primitive class.
            if (element is SVGFEConvolveMatrixElement convolve)
            {
                // 4. Read the Height property (SVGAnimatedLength).
                SVGAnimatedLength heightAnim = convolve.Height;

                // 5. The base (static) value is stored in BaseVal.
                //    (SVGAnimatedLength follows the same pattern as other SVGAnimated* types.)
                var heightValue = heightAnim.BaseVal.Value;   // value in user units (e.g., pixels)

                Console.WriteLine($"<feConvolveMatrix> height = {heightValue}");
            }
            else
            {
                Console.WriteLine("Element with id 'myConvolve' is not an <feConvolveMatrix>.");
            }
        }
    }
}
