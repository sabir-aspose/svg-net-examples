using System;
using System.IO;
using System.Text;
using Aspose.Svg;
using Aspose.Svg.Filters;   // contains SVGFEFuncAElement

class Program
{
    static void Main()
    {
        // 1️⃣ SVG that contains <feFuncA>
        string svg = @"
        <svg width='200' height='200' xmlns='http://www.w3.org/2000/svg'>
          <defs>
            <filter id='alphaFilter'>
              <feComponentTransfer>
                <feFuncA type='linear' slope='0.5' amplitude='2'/>
              </feComponentTransfer>
            </filter>
          </defs>
          <rect x='10' y='10' width='180' height='180' fill='red' filter='url(#alphaFilter)'/>
        </svg>";

        // 2️⃣ Load the SVG document
        using (var doc = new SVGDocument())
        {
            doc.Load(new MemoryStream(Encoding.UTF8.GetBytes(svg)));

            // 3️⃣ Find the <feFuncA> element (first one in the document)
            var funcA = doc.RootElement
                           .GetElementsByTagName("feFuncA")[0] as SVGFEFuncAElement;

            // 4️⃣ Read the Amplitude attribute (read‑only property)
            Console.WriteLine($"Original amplitude: {funcA.Amplitude}");

            // 5️⃣ Modify the attribute via the generic Attributes map
            funcA.Attributes["amplitude"] = "3";

            // 6️⃣ Save the updated SVG
            doc.Save("updated.svg");
        }
    }
}
