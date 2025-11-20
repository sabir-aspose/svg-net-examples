using System;
using Aspose.Svg;
using Aspose.Svg.Builder;

class Program
{
    static void Main()
    {
        // 1. Create an empty SVG document
        var doc = new Document();

        // 2. Build an <feFuncA> element that uses a linear transfer function
        var funcABuilder = new SVGFEFuncAElementBuilder()
            .Attribute("type", "linear")          // set the transfer type
            .Attribute("slope", "0.5")            // example parameter
            .AddScript(script =>                     // optional script attached to the element
            {
                script
                    .Attribute("type", "application/ecmascript")
                    .Content("console.log('feFuncA executed');");
            });

        // 3. Create the element inside the document
        SVGFEFuncAElement funcA = funcABuilder.Build(doc);

        // 4. (Optional) add the element to a filter so it can be used in the SVG
        var filterBuilder = new SVGFilterElementBuilder();
        var filter = filterBuilder.Build(doc);
        filter.AppendChild(funcA);   // <feFuncA> becomes a child of <filter>

        // 5. Add the filter to the SVG root (so the file is valid)
        doc.RootElement.AppendChild(filter);

        // 6. Save the SVG
        doc.Save("feFuncA_example.svg");
    }
}
