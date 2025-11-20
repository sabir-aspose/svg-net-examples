using System;
using Aspose.Svg;
using Aspose.Svg.Dom;          // SVG DOM classes
using Aspose.Svg.Dom.Svg;      // SVG element classes

class Program
{
    static void Main()
    {
        // 1. Load a tiny SVG that contains a Boolean attribute.
        //    The attribute *externalResourcesRequired* is of type SVGAnimatedBoolean.
        string svgContent = @"<svg xmlns='http://www.w3.org/2000/svg' externalResourcesRequired='true'>
                                 <rect width='100' height='100' fill='red'/>
                              </svg>";
        using (SvgDocument doc = new SvgDocument())
        {
            doc.LoadSvg(svgContent);

            // 2. Get the root <svg> element.
            SvgSvgElement root = (SvgSvgElement)doc.RootElement;

            // 3. Access the animated Boolean attribute.
            SVGAnimatedBoolean extRes = root.ExternalResourcesRequired;

            // 4. Use ToString() – it returns "true" (the current value).
            string boolAsString = extRes.ToString();

            Console.WriteLine($"externalResourcesRequired = {boolAsString}");
        }
    }
}
