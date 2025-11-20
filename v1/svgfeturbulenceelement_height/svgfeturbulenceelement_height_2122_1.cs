using System;
using Aspose.Svg;
using Aspose.Svg.Filters;
using Aspose.Svg.Dom;

class Program
{
    static void Main()
    {
        // 1. Load an SVG that contains an <feTurbulence> element.
        //    (The SVG string is kept tiny for the example.)
        const string svgContent = @"
        <svg xmlns='http://www.w3.org/2000/svg' width='200' height='200'>
          <defs>
            <filter id='turb'>
              <feTurbulence id='turbElem' baseFrequency='0.05' numOctaves='2' height='150'/>
            </filter>
          </defs>
          <rect width='200' height='200' fill='url(#turb)'/>
        </svg>";

        using (var document = new SVGDocument())
        {
            document.LoadSvg(svgContent);

            // 2. Locate the <feTurbulence> element (by its id in this case).
            var turbulence = document.GetElementById("turbElem") as SVGFETurbulenceElement;
            if (turbulence == null)
            {
                Console.WriteLine("feTurbulence element not found.");
                return;
            }

            // 3. Read the Height property – it is an SVGAnimatedLength.
            SVGAnimatedLength animatedHeight = turbulence.Height;

            // 4. The actual length value is stored in the BaseVal property.
            //    (BaseVal is an SVGLength; its Value gives the numeric part,
            //     and its UnitType tells the unit – e.g., pixels.)
            double heightValue = animatedHeight.BaseVal.Value;
            SVGLengthUnitType unit = animatedHeight.BaseVal.UnitType;

            Console.WriteLine($"feTurbulence height = {heightValue} {unit}");
        }
    }
}
