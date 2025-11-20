using System;
using Aspose.Svg;
using Aspose.Svg.Filters;
using Aspose.Svg.Builder;

class Program
{
    static void Main()
    {
        // 1. Load a tiny SVG that already contains a filter with <feMerge result="merged">
        const string svgContent = @"
        <svg xmlns='http://www.w3.org/2000/svg' width='100' height='100'>
          <defs>
            <filter id='myFilter'>
              <feMerge result='merged'>
                <feMergeNode in='SourceGraphic'/>
                <feMergeNode in='SourceAlpha'/>
              </feMerge>
            </filter>
          </defs>
          <rect width='100' height='100' fill='red' filter='url(#myFilter)'/>
        </svg>";

        using (var document = new SVGDocument(svgContent))
        {
            // 2. Locate the <feMerge> element
            var mergeElement = (SVGFEMergeElement)document.GetElementById("myFilter")
                                                          .GetElementsByTagName("feMerge")[0];

            // 3. Read the result name via the Result property
            string resultName = mergeElement.Result.BaseVal;   // "merged"
            Console.WriteLine($"<feMerge> result attribute = '{resultName}'");

            // 4. (Optional) Build another filter primitive that uses the result
            var filter = (SVGFilterElement)document.GetElementById("myFilter");
            var blendBuilder = new SVGFEBlendElementBuilder();
            blendBuilder.In1 = resultName;          // use the merged output
            blendBuilder.In2 = "SourceGraphic";
            blendBuilder.Mode = "normal";

            // Append the new primitive to the same filter
            filter.AppendChild(blendBuilder.Build());

            // 5. Save the modified SVG (if you want to see the change)
            document.Save("output.svg");
        }
    }
}
