using System;
using Aspose.Svg;
using Aspose.Svg.Builder;

class Program
{
    static void Main()
    {
        // Create a new SVG document
        var doc = new SVGDocument();

        // Build a <filter> element
        var filterBuilder = new SVGFilterElementBuilder()
            .Id("myFilter");

        // Build the <feDistantLight> primitive and attach a script to it
        var distantLightBuilder = new SVGFEDistantLightElementBuilder()
            .Azimuth(45)                     // example attribute (exists on the builder)
            .AddScript(script =>               // configure the <script> child
            {
                script.Type("text/javascript");   // set MIME type
                script.Content("console.log('feDistantLight script executed');");
            });

        // Assemble the filter
        filterBuilder.AddChild(distantLightBuilder);

        // Add the filter to the document’s <defs>
        doc.RootElement.AddChild(new SVGDefsElementBuilder()
            .AddChild(filterBuilder));

        // Apply the filter to a simple rectangle (just to have a visible element)
        var rectBuilder = new SVGRectElementBuilder()
            .X(10).Y(10).Width(200).Height(100)
            .Fill("orange")
            .Filter("url(#myFilter)");

        doc.RootElement.AddChild(rectBuilder);

        // Save the SVG
        doc.Save("DistantLightWithScript.svg");
    }
}
