using System;
using Aspose.Svg;
using Aspose.Svg.Dom;
using Aspose.Svg.Filters;

class Program
{
    static void Main()
    {
        // 1. Simple SVG source that defines a filter with <feFlood result="floodOut">
        string svgContent = @"
        <svg xmlns='http://www.w3.org/2000/svg' width='200' height='200'>
          <defs>
            <filter id='myFilter'>
              <feFlood flood-color='red' result='floodOut'/>
            </filter>
          </defs>
          <rect x='10' y='10' width='180' height='180' fill='blue' filter='url(#myFilter)'/>
        </svg>";

        // 2. Load the SVG document from the string
        using (SvgDocument doc = new SvgDocument())
        {
            doc.LoadSvg(svgContent);

            // 3. Locate the <feFlood> element (first one in the document)
            SVGFEFloodElement flood = doc.GetElementsByTagName("feFlood")[0] as SVGFEFloodElement;
            if (flood == null)
            {
                Console.WriteLine("<feFlood> element not found.");
                return;
            }

            // 4. Read the Result attribute via the Result property
            SVGAnimatedString resultAttr = flood.Result;
            // The SVGAnimatedString class inherits from Object, so ToString() gives the current value.
            Console.WriteLine($"The <feFlood> element's result attribute is: {resultAttr}");
        }
    }
}
