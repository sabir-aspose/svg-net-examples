using System;
using Aspose.Svg;
using Aspose.Svg.Builder;

class Program
{
    static void Main()
    {
        // 1. Create an empty SVG document.
        var doc = new Document();

        // 2. Build the <feFuncR> element.
        var feFuncRBuilder = new SVGFEFuncRElementBuilder();

        // 3. (Optional) Attach a script – this is the only method documented for the builder.
        //    The script will be stored in the element’s “onload” attribute.
        feFuncRBuilder.AddScript("console.log('feFuncR executed');");

        // 4. Build the element and add it to a filter.
        //    The generic Build method is inherited from the base builder class,
        //    so we can call it with the current document.
        var feFuncR = feFuncRBuilder.Build(doc);

        // Create a filter element and attach the <feFuncR> we just built.
        var filterBuilder = new SVGFilterElementBuilder();
        var filter = filterBuilder.Build(doc);
        filter.AppendChild(feFuncR);

        // Add the filter to the SVG <defs> section.
        var defsBuilder = new SVGDefsElementBuilder();
        var defs = defsBuilder.Build(doc);
        defs.AppendChild(filter);
        doc.RootElement.AppendChild(defs);

        // 5. Save the SVG file.
        doc.Save("feFuncR_example.svg");
        Console.WriteLine("SVG with <feFuncR> saved.");
    }
}
