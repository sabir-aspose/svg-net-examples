using System;
using Aspose.Svg;
using Aspose.Svg.Dom;
using Aspose.Svg.Dom.Svg;
using Aspose.Svg.Dom.Svg.Filters;

class Program
{
    static void Main()
    {
        // 1. SVG source containing an <feImage> element
        const string svgContent = @"
        <svg width='200' height='200' xmlns='http://www.w3.org/2000/svg'>
          <defs>
            <filter id='imgFilter'>
              <feImage x='0' y='0' width='100' height='50'
                       href='https://example.com/picture.png' />
            </filter>
          </defs>
          <rect width='200' height='200' fill='url(#imgFilter)'/>
        </svg>";

        // 2. Load the SVG document from the string
        using (var document = new SVGDocument())
        {
            document.LoadSvg(svgContent);

            // 3. Locate the <feImage> element (it is a child of <filter>)
            var feImage = document.GetElementsByTagName("feImage")[0] as SVGFEImageElement;
            if (feImage == null)
            {
                Console.WriteLine("<feImage> element not found.");
                return;
            }

            // 4. Read the Height property (SVGAnimatedLength)
            SVGAnimatedLength animatedHeight = feImage.Height;

            // Base value – the numeric part of the length
            float heightValue = animatedHeight.BaseVal.Value;

            // Unit type – e.g., SVGLengthType.Px, SVGLengthType.Percentage, etc.
            SVGLengthType unit = animatedHeight.BaseVal.UnitType;

            Console.WriteLine($"<feImage> height = {heightValue} (unit: {unit})");
        }
    }
}
