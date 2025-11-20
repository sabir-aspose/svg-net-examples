using System;
using Aspose.Svg;
using Aspose.Svg.Builder;
using Aspose.Svg.Filters;

class Program
{
    static void Main()
    {
        // 1. Create an empty SVG document (the container for the filter)
        var doc = new Document();

        // 2. Build the <feFuncB> element – a linear transfer with slope 0.6
        var funcBBuilder = new SVGFEFuncBElementBuilder()
                               .Attribute("type", "linear")   // required attribute
                               .Attribute("slope", "0.6");   // custom transfer value

        // (optional) add a small script that runs when the filter is applied
        funcBBuilder.AddScript(script =>
        {
            script.Attribute("type", "application/ecmascript")
                  .Content("console.log('feFuncB executed');");
        });

        // 3. Create the element inside the document
        SVGFEFuncBElement funcB = funcBBuilder.BuildElement(doc);

        // 4. Assemble a simple filter that uses the function
        var filterBuilder = new SVGFilterElementBuilder()
                                .Attribute("id", "blueTransfer");

        // The filter needs an <feComponentTransfer> that contains our <feFuncB>
        var componentTransfer = new SVGComponentTransferElementBuilder()
                                    .Attribute("in", "SourceGraphic")
                                    .AddChild(funcB)               // add the built element
                                    .BuildElement(doc);

        // Add the component‑transfer to the filter
        filterBuilder.AddChild(componentTransfer);

        // 5. Insert the filter into the SVG document
        doc.RootElement.AppendChild(filterBuilder.BuildElement(doc));

        // 6. Save the SVG (optional – just to see the result)
        doc.Save("filter_with_feFuncB.svg");
    }
}
