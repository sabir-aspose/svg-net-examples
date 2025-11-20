using System;
using Aspose.Svg;
using Aspose.Svg.Builder;          // contains the fluent builders
using Aspose.Svg.Saving;           // for saving the document

class Program
{
    static void Main()
    {
        // 1. Create a new SVG document builder
        var docBuilder = new SvgDocumentBuilder();

        // 2. Add a <rect> element and attach an onpaste handler
        docBuilder
            .AddRect()
                .WithX(10).WithY(10)          // position
                .WithWidth(200).WithHeight(100)
                .WithFill("lightblue")
                // 3. Set the onpaste attribute – the script will show an alert
                .OnPaste("function(evt){ alert('Pasted!'); }")
                .Finish();                    // finish the <rect> builder

        // 4. Build the SVG document
        using (SvgDocument svgDoc = docBuilder.Build())
        {
            // 5. Save to a file (or stream)
            svgDoc.Save("output.svg", new SvgSaveOptions(SvgFileFormat.Svg));
        }

        Console.WriteLine("SVG with onpaste event created.");
    }
}
