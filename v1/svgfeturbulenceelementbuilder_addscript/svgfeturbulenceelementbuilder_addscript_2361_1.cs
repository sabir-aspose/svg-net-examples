using System;
using Aspose.Svg;
using Aspose.Svg.Builder;

class Program
{
    static void Main()
    {
        // 1. Create a new SVG document.
        var doc = new SVGDocument();

        // 2. Build a filter that contains an feTurbulence primitive.
        var filterBuilder = new SVGFilterElementBuilder()
            .Id("turbFilter")
            .AddFETurbulence(fe =>
            {
                // Configure the turbulence primitive (example values).
                fe.BaseFrequency(0.05, 0.05)
                  .NumOctaves(2)
                  .Result("turb");

                // 3. Add a <script> element to the <feTurbulence>.
                fe.AddScript(script =>
                {
                    // Set the script MIME type.
                    script.Type("application/ecmascript")
                          // Inline script that writes to the console (for demo).
                          .InnerText("console.log('feTurbulence executed');");
                });
            });

        // 4. Append the filter to the <defs> section of the SVG.
        doc.RootElement.AppendChild(filterBuilder.Build());

        // 5. Use the filter on a rectangle so the script is part of the rendered SVG.
        var rectBuilder = new SVGRectElementBuilder()
            .X(10).Y(10).Width(200).Height(100)
            .Fill("url(#turbFilter)");

        doc.RootElement.AppendChild(rectBuilder.Build());

        // 6. Save the SVG.
        doc.Save("TurbulenceWithScript.svg");
    }
}
