using System;
using Aspose.Svg;
using Aspose.Svg.Builder;

class Program
{
    static void Main()
    {
        // 1. Create a new SVG document.
        var svg = new SVGDocument();

        // 2. Start building a <filter> element.
        var filterBuilder = svg.Root
                               .AddFilter()
                               .Id("myFilter");

        // 3. Add an <feTile> primitive and attach a script to it.
        filterBuilder.AddFETile()
                     .In("SourceGraphic")
                     .AddScript(script =>
                     {
                         // Set the script MIME type.
                         script.Type("text/javascript")
                               // Inline a tiny script that logs to the console.
                               .Content("console.log('feTile script executed');");
                     });

        // 4. Apply the filter to a rectangle so the filter (and script) are part of the output.
        svg.Root
           .AddRect()
           .X(10).Y(10).Width(200).Height(100)
           .Fill("lightblue")
           .Filter("url(#myFilter)");

        // 5. Save the SVG.
        svg.Save("FETileWithScript.svg");
    }
}
