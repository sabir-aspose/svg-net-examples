using System;
using Aspose.Svg;
using Aspose.Svg.Builder;

class Program
{
    static void Main()
    {
        // Create a new SVG document
        var doc = new SVGDocument();

        // Build a filter that contains a Gaussian blur with an embedded script
        var filterBuilder = new SVGFilterElementBuilder()
            .Id("blurWithScript")                     // give the filter an id
            .AddGaussianBlur(gb =>                     // <feGaussianBlur>
                gb.StdDeviation(4)                     // blur amount
                  .AddScript(script =>                // <script> inside <feGaussianBlur>
                  {
                      script.Type("text/javascript"); // MIME type
                      // Inline script – here we just log to console
                      script.Content("console.log('blur applied');");
                  })
            );

        // Append the filter to the document’s <defs>
        doc.RootElement.AppendChild(filterBuilder.Build());

        // Use the filter on a simple rectangle
        var rectBuilder = new SVGRectElementBuilder()
            .X(10).Y(10).Width(200).Height(100)
            .Fill("steelblue")
            .Filter("url(#blurWithScript)");

        doc.RootElement.AppendChild(rectBuilder.Build());

        // Save the SVG
        doc.Save("BlurWithScript.svg");
    }
}
