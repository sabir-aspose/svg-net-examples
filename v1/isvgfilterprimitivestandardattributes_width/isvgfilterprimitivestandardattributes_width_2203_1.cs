using System;
using Aspose.Svg;
using Aspose.Svg.Dom;
using Aspose.Svg.Filters;          // for ISVGFilterPrimitiveStandardAttributes
using Aspose.Svg.Drawing;          // for SVGAnimatedLength

class Program
{
    static void Main()
    {
        // 1️⃣ Simple SVG string with a filter that has a width attribute
        const string svgContent = @"
        <svg xmlns='http://www.w3.org/2000/svg' width='200' height='200'>
          <defs>
            <filter id='myFilter' x='0' y='0' width='150' height='150'>
              <feBlend in='SourceGraphic' in2='BackgroundImage' mode='multiply'/>
            </filter>
          </defs>
          <rect x='10' y='10' width='180' height='180' fill='orange' filter='url(#myFilter)'/>
        </svg>";

        // 2️⃣ Load the SVG document
        using var document = new SVGDocument();
        document.LoadSvg(svgContent);

        // 3️⃣ Find the <feBlend> element (it implements ISVGFilterPrimitiveStandardAttributes)
        var blendElement = document.GetElementsByTagName("feBlend")[0] as ISVGFilterPrimitiveStandardAttributes;
        if (blendElement == null)
        {
            Console.WriteLine("feBlend element not found.");
            return;
        }

        // 4️⃣ Access the Width property (SVGAnimatedLength)
        SVGAnimatedLength widthAnim = blendElement.Width;

        // 5️⃣ The base (static) value of the length
        SVGLength baseLength = widthAnim.BaseVal;

        // 6️⃣ Print the numeric value and its unit
        Console.WriteLine($"Filter primitive width = {baseLength.Value}{baseLength.UnitType}");
        // Example output: Filter primitive width = 150px
    }
}
