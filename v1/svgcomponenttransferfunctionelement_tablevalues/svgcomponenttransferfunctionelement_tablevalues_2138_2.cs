using System;
using Aspose.Svg;
using Aspose.Svg.Dom;
using Aspose.Svg.Dom.Svg;          // contains SVGComponentTransferFunctionElement
using Aspose.Svg.Builder;          // for the fluent TableValues extension

class Program
{
    static void Main()
    {
        // 1. Create an empty SVG document
        SVGDocument doc = new SVGDocument();

        // 2. <filter> element that will hold the component‑transfer
        var filter = (SVGFilterElement)doc.CreateElement("filter");
        doc.RootElement.AppendChild(filter);

        // 3. <feComponentTransfer> container
        var compTransfer = (SVGComponentTransferElement)doc.CreateElement("feComponentTransfer");
        filter.AppendChild(compTransfer);

        // 4. <feFuncR> – the red‑channel transfer function
        var funcR = (SVGComponentTransferFunctionElement)doc.CreateElement("feFuncR");
        compTransfer.AppendChild(funcR);

        // 5. Set the function type to “table”
        funcR.Type.BaseVal = SVGComponentTransferFunctionElement.SVG_FECOMPONENTTRANSFER_TYPE_TABLE;

        // 6. Define the lookup table (0 → 0, 0.5 → 0.5, 1 → 1)
        //    Using the fluent builder extension for brevity
        SVGBuilderExtensions.TableValues(funcR, 0.0, 0.5, 1.0);

        // 7. Read back the values (demonstrates the TableValues property)
        Console.WriteLine("tableValues for feFuncR:");
        foreach (var number in funcR.TableValues.BaseVal)
        {
            Console.WriteLine($"  {number.Value}");
        }

        // (Optional) Save the SVG to a file to see the generated markup
        doc.Save("ComponentTransferTable.svg");
    }
}
