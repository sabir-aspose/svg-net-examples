using System;
using Aspose.Svg;
using Aspose.Svg.Builder;

class Program
{
    static void Main()
    {
        // 1. Create a new SVG document.
        var svgDoc = new SvgDocument();

        // 2. Create a <filter> element (using the generic builder for illustration).
        var filterBuilder = new SvgFilterElementBuilder()
                               .Id("myFilter");          // set an id (method exists on the generic builder)

        // 3. Create the <feComponentTransfer> element that will contain the <feFuncG>.
        var componentTransfer = new SvgComponentTransferElementBuilder()
                                    .In("SourceGraphic");

        // 4. Build the <feFuncG> element with a simple script.
        var feFuncG = new SVGFEFuncGElementBuilder()
                         .AddScript("console.log('feFuncG executed');");

        // 5. Assemble the hierarchy.
        componentTransfer.AppendChild(feFuncG);   // attach <feFuncG> to <feComponentTransfer>
        filterBuilder.AppendChild(componentTransfer); // attach to <filter>
        svgDoc.Root.AppendChild(filterBuilder); // add the filter to the SVG root

        // 6. Save the SVG (optional – just to see the result).
        svgDoc.Save("output.svg");
        Console.WriteLine("SVG with <feFuncG> created.");
    }
}
