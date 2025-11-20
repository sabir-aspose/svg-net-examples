using System;
using Aspose.Svg;
using Aspose.Svg.Dom;
using Aspose.Svg.Dom.Svg;

class Program
{
    static void Main()
    {
        // 1. Load an SVG that contains a <filter> element.
        //    (The SVG string is kept tiny for the demo.)
        const string svgContent = @"
        <svg xmlns='http://www.w3.org/2000/svg' width='200' height='200'>
          <defs>
            <filter id='myFilter' x='0' y='0' width='150' height='150'>
              <feGaussianBlur in='SourceGraphic' stdDeviation='5' />
            </filter>
          </defs>
          <rect x='10' y='10' width='180' height='180' fill='orange' filter='url(#myFilter)'/>
        </svg>";

        // Parse the SVG from the string.
        using (var document = new SVGDocument())
        {
            document.LoadSvg(svgContent);

            // 2. Find the <filter> element by its id.
            var filter = document.GetElementById("myFilter") as SVGFilterElement;
            if (filter == null)
            {
                Console.WriteLine("Filter element not found.");
                return;
            }

            // 3. Read the Width property (SVGAnimatedLength).
            SVGAnimatedLength widthAnim = filter.Width;

            // 4. The actual length value is stored in the BaseVal property.
            //    (BaseVal is an SVGLength; its Value property holds the numeric part.)
            double widthValue = widthAnim.BaseVal.Value;   // e.g., 150
            string widthUnit  = widthAnim.BaseVal.UnitType.ToString(); // e.g., "Px"

            Console.WriteLine($"Filter width = {widthValue} {widthUnit}");
        }
    }
}
