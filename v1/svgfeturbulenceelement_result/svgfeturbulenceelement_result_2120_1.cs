using System;
using Aspose.Svg;
using Aspose.Svg.Filters;
using Aspose.Svg.DataTypes;

class Program
{
    static void Main()
    {
        // 1. Load a simple SVG that contains an <feTurbulence> element.
        const string svgXml = @"
        <svg xmlns='http://www.w3.org/2000/svg' width='200' height='200'>
          <defs>
            <filter id='turb'>
              <feTurbulence type='fractalNoise' baseFrequency='0.05' numOctaves='3' result='turbOut'/>
            </filter>
          </defs>
          <rect width='200' height='200' fill='url(#turb)'/>
        </svg>";

        using (var document = new SVGDocument())
        {
            document.LoadSvg(svgXml);

            // 2. Find the <feTurbulence> element.
            var turbElement = (SVGFETurbulenceElement)document
                .GetElementsByTagName("feTurbulence")[0];

            // 3. Read the current value of the 'result' attribute.
            SVGAnimatedString resultAttr = turbElement.Result;
            Console.WriteLine($"Result attribute = {resultAttr.ToString()}");

            // 4. (Optional) Change the result name.
            resultAttr.BaseVal = "newTurbResult";
            Console.WriteLine($"Result attribute after change = {turbElement.Result.ToString()}");
        }
    }
}
