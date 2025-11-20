using System;
using Aspose.Svg;
using Aspose.Svg.Filters;

class Program
{
    static void Main()
    {
        // Load an SVG that contains an <feMorphology> element
        using (var document = new SVGDocument("sample.svg"))
        {
            // Find the first <feMorphology> element in the document
            var morphology = document.GetElementsByTagName("feMorphology")[0] as SVGFEMorphologyElement;
            if (morphology == null)
            {
                Console.WriteLine("<feMorphology> element not found.");
                return;
            }

            // Access the Height property (read‑only)
            SVGAnimatedLength heightAnim = morphology.Height;

            // The base (static) value of the height attribute
            var heightValue = heightAnim.BaseVal;

            // Height can be expressed in different units; here we just print the raw value
            Console.WriteLine($"feMorphology height = {heightValue.Value} {heightValue.UnitType}");
        }
    }
}
