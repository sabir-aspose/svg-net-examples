using System;
using Aspose.Svg;
using Aspose.Svg.Dom;
using Aspose.Svg.Filters;

class Program
{
    static void Main()
    {
        // Simple SVG that contains a feMorphology primitive
        const string svg = @"
        <svg xmlns='http://www.w3.org/2000/svg' width='200' height='200'>
          <defs>
            <filter id='morph'>
              <feMorphology in='SourceGraphic' operator='dilate' radius='2'/>
            </filter>
          </defs>
          <rect width='150' height='150' fill='orange' filter='url(#morph)'/>
        </svg>";

        // Load the SVG document
        using (var doc = new SVGDocument())
        {
            doc.LoadSvg(svg);

            // Get the <filter> element by its id
            var filter = doc.GetElementById("morph") as SVGFilterElement;

            // The first (and only) <feMorphology> primitive inside the filter
            var morph = filter?.GetElementsByTagName("feMorphology")[0] as SVGFEMorphologyElement;

            if (morph != null)
            {
                // In1 corresponds to the 'in' attribute of <feMorphology>
                SVGAnimatedString inAttr = morph.In1;

                // The actual value (e.g., "SourceGraphic")
                Console.WriteLine($"feMorphology 'in' attribute = {inAttr.BaseVal}");
            }
        }
    }
}
