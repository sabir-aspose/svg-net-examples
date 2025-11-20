using System;
using Aspose.Svg;
using Aspose.Svg.Filters;          // SVGFEFloodElement lives here
using Aspose.Svg.Dom;              // basic DOM classes

class Program
{
    static void Main()
    {
        // 1️⃣  Simple SVG that defines a filter with <feFlood>
        const string svg = @"
        <svg xmlns='http://www.w3.org/2000/svg' width='200' height='200'>
          <defs>
            <filter id='myFlood' x='0' y='0' width='100%' height='150%'>
              <feFlood flood-color='red' flood-opacity='0.6'/>
            </filter>
          </defs>
          <rect width='200' height='200' fill='blue' filter='url(#myFlood)'/>
        </svg>";

        // 2️⃣ Load the SVG into an SVGDocument
        using (var doc = new SVGDocument())
        {
            doc.LoadSvg(svg);

            // 3️⃣ Locate the <feFlood> element
            var flood = (SVGFEFloodElement)doc.GetElementsByTagName("feFlood")[0];

            // 4️⃣ Read the Height property (the height of the containing filter)
            SVGAnimatedLength height = flood.Height;

            // 5️⃣ Output the numeric value and its unit type
            Console.WriteLine($"Filter height = {height.BaseVal.Value}{height.BaseVal.UnitType}");
            // Example output: 150%
        }
    }
}
