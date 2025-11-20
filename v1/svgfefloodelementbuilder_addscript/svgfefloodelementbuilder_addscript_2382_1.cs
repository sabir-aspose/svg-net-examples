using System;
using Aspose.Svg;
using Aspose.Svg.Builder;

class Program
{
    static void Main()
    {
        // 1. Create a new empty SVG document
        var doc = new SVGDocument();

        // 2. Build a filter element that contains an <feFlood> primitive
        var filterBuilder = new SVGFilterElementBuilder()
            .Id("myFilter");                     // give the filter an id

        // 3. Build the <feFlood> primitive and add an inline script to it
        var floodBuilder = new SVGFEFloodElementBuilder()
            .FloodColor("red")                    // set flood colour (example attribute)
            .FloodOpacity(0.5f)                   // set flood opacity (example attribute)
            .AddScript(script =>                  // <-- AddScript usage
            {
                script.Type("application/ecmascript")   // script MIME type
                      .Content(@"
                          function onLoad(evt) {
                              console.log('feFlood script executed');
                          }
                          // call the function immediately
                          onLoad();
                      ");
            });

        // 4. Assemble the filter: add the <feFlood> (with its script) to the filter
        filterBuilder.AddChild(floodBuilder);   // AddChild is a generic builder method

        // 5. Append the filter to the SVG document’s <defs> section
        doc.RootElement.Defs.Add(filterBuilder.Build());

        // 6. Save the SVG (optional – just to see the result)
        doc.Save("filter-with-script.svg");
    }
}
