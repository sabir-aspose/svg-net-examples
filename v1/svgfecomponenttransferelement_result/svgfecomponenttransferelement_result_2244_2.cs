using System;
using Aspose.Svg;
using Aspose.Svg.Filters;

class Program
{
    static void Main()
    {
        // 1. Load an SVG that already contains a filter with a <feComponentTransfer>
        const string svgContent = @"
        <svg xmlns='http://www.w3.org/2000/svg' width='200' height='200'>
          <defs>
            <filter id='myFilter'>
              <feComponentTransfer result='compTransfer'>
                <feFuncR type='linear' slope='1.2'/>
                <feFuncG type='linear' slope='0.8'/>
                <feFuncB type='linear' slope='1.0'/>
              </feComponentTransfer>
            </filter>
          </defs>
          <rect x='10' y='10' width='180' height='180' fill='steelblue' filter='url(#myFilter)'/>
        </svg>";

        // 2. Parse the SVG document
        using var document = new SVGDocument(svgContent);

        // 3. Find the <feComponentTransfer> element
        var compTransfer = document
            .GetElementsByTagName("feComponentTransfer")[0] as SVGFEComponentTransferElement;

        if (compTransfer == null)
        {
            Console.WriteLine("No <feComponentTransfer> element found.");
            return;
        }

        // 4. Read the value of the 'result' attribute via the Result property
        //    The actual string is stored in the BaseVal of the SVGAnimatedString.
        string resultName = compTransfer.Result.BaseVal?.Value;

        Console.WriteLine($"The <feComponentTransfer> primitive writes its output to: '{resultName}'");
        // Output: The <feComponentTransfer> primitive writes its output to: 'compTransfer'
    }
}
