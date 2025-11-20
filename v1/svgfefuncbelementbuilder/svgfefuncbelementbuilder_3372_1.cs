using System;
using Aspose.Svg;
using Aspose.Svg.Builder;
using Aspose.Svg.Filters;

class Program
{
    static void Main()
    {
        // 1. Create an empty SVG document.
        using var doc = new Document();

        // 2. Build the <feFuncB> element.
        var feFuncBBuilder = new SVGFEFuncBElementBuilder()
            .Attribute("type", "linear")   // transfer function type
            .Attribute("slope", "0.5");    // 50 % of the original blue value

        // 3. Create the concrete element and attach it to the document.
        SVGFEFuncBElement feFuncB = feFuncBBuilder.Build(doc);
        doc.RootElement.AppendChild(feFuncB);

        // (Optional) Add a script to the element – just to show AddScript usage.
        feFuncBBuilder.AddScript(scriptBuilder =>
        {
            scriptBuilder
                .Attribute("type", "application/ecmascript")
                .AppendChild(doc.CreateTextNode("console.log('feFuncB created');"));
        });

        // 4. Save the SVG.
        doc.Save("output.svg");
    }
}
