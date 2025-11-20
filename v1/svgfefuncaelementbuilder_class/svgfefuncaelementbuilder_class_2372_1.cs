using System;
using Aspose.Svg;
using Aspose.Svg.Builder;

class Program
{
    static void Main()
    {
        // 1. Create an empty SVG document.
        var doc = new Document();

        // 2. Build the <feFuncA> element.
        var funcABuilder = new SVGFEFuncAElementBuilder()
            .Attribute("type", "linear")   // transfer function type
            .Attribute("slope", "0.8")    // example parameter
            .Attribute("intercept", "0.1");

        // 3. Build the concrete element and add it to a filter.
        var funcA = funcABuilder.BuildElement(doc);

        // 4. Create a filter and attach the <feFuncA> (normally inside <feComponentTransfer>).
        var filterBuilder = new SVGFilterElementBuilder();
        var filter = filterBuilder.BuildElement(doc);
        filter.AppendChild(funcA);   // <feFuncA> becomes a child of the filter

        // 5. Add the filter to the SVG root.
        doc.RootElement.AppendChild(filter);

        // 6. Save the SVG.
        doc.Save("feFuncA_example.svg");
    }
}
