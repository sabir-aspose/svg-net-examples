using System;
using Aspose.Svg;
using Aspose.Svg.Filters;

class Program
{
    static void Main()
    {
        // 1. Load a simple SVG that contains a filter with feTurbulence
        const string svgContent = @"
        <svg xmlns='http://www.w3.org/2000/svg' width='200' height='200'>
          <defs>
            <filter id='turb' x='0' y='20' width='200' height='200'>
              <feTurbulence type='fractalNoise' baseFrequency='0.05' numOctaves='3'/>
            </filter>
          </defs>
          <rect width='200' height='200' fill='url(#turb)'/>
        </svg>";

        // 2. Parse the SVG string
        using var document = new SVGDocument(svgContent);

        // 3. Locate the <feTurbulence> element
        var turbulence = document.RootElement
                                 .GetElementsByTagName("feTurbulence")[0] as SVGFETurbulenceElement;

        if (turbulence == null)
        {
            Console.WriteLine("feTurbulence element not found.");
            return;
        }

        // 4. Read the Y offset (the 'y' attribute of the parent <filter> element)
        //    The property returns an SVGAnimatedLength; we use its BaseVal to get the numeric value.
        SVGAnimatedLength yAnimated = turbulence.Y;
        Console.WriteLine($"Y attribute (raw) : {yAnimated.Value}");
        Console.WriteLine($"Y attribute (unit) : {yAnimated.UnitType}");
    }
}
