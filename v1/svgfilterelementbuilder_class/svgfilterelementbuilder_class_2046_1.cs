using System;
using Aspose.Svg;
using Aspose.Svg.Dom;
using Aspose.Svg.Builder;

class Program
{
    static void Main()
    {
        // 1. Load (or create) an empty SVG document.
        var doc = new Document();                     // empty SVG document
        var defs = doc.RootElement.AppendChild("defs"); // <defs> container for reusable elements

        // 2. Create a filter builder.
        var filterBuilder = new SVGFilterElementBuilder();

        // 3. (Optional) Add a small script inside the filter.
        filterBuilder.AddScript(script =>
        {
            script.Content("console.log('filter script executed');");
        });

        // 4. Build the concrete filter element and give it an id.
        //    The Build method is inherited from the generic SVGElementBuilder<T>.
        var filter = filterBuilder.Build(doc);
        filter.Id = "myFilter";

        // 5. Insert the filter into the <defs> section.
        defs.AppendChild(filter);

        // 6. Use the filter on a simple rectangle.
        var rect = new SVGRectElementBuilder()
                        .X(10).Y(10).Width(200).Height(100)
                        .Fill("orange")
                        .Filter("url(#myFilter)")   // reference the filter we just created
                        .Build(doc);
        doc.RootElement.AppendChild(rect);

        // 7. Save the result.
        doc.Save("filter_example.svg");
    }
}
