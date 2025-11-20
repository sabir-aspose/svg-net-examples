using System;
using Aspose.Svg;
using Aspose.Svg.Filters;

class Program
{
    static void Main()
    {
        // 1. Load a simple SVG that contains a feDiffuseLighting primitive
        const string svgContent = @"
        <svg xmlns='http://www.w3.org/2000/svg' width='200' height='200'>
          <defs>
            <filter id='diffuse'>
              <!-- use the source graphic as input -->
              <feDiffuseLighting in='SourceGraphic' diffuseConstant='1' surfaceScale='2'>
                <feDistantLight azimuth='45' elevation='55' />
              </feDiffuseLighting>
            </filter>
          </defs>
          <rect x='10' y='10' width='180' height='180' fill='orange' filter='url(#diffuse)'/>
        </svg>";

        // 2. Parse the SVG document
        using var document = new SVGDocument(svgContent);

        // 3. Find the <feDiffuseLighting> element (first one in the DOM)
        var diffuseElem = (SVGFEDiffuseLightingElement)document
            .GetElementsByTagName("feDiffuseLighting")[0];

        // 4. Read the value of the 'in' attribute via the In1 property
        string inputSource = diffuseElem.In1.BaseVal;   // "SourceGraphic"

        Console.WriteLine($"<feDiffuseLighting> uses input: {inputSource}");
    }
}
