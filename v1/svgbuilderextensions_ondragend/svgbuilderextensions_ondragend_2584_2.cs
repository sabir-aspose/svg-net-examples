using System;
using Aspose.Svg;
using Aspose.Svg.Builder;          // contains the builder classes and the extension methods

class Program
{
    static void Main()
    {
        // 1. Create a new SVG document builder
        var docBuilder = new SvgDocumentBuilder();

        // 2. Add a rectangle element and attach an ondragend handler
        docBuilder
            .AddRect()
                .WithWidth(150)
                .WithHeight(100)
                .WithX(30)
                .WithY(20)
                // 3. Set the ondragend attribute – JavaScript will be called when dragging ends
                .OnDragEnd("handleDragEnd(evt)")
            .Parent()                     // go back to the document builder
            .Build()                      // produce the SvgDocument
            .Save("dragend_example.svg"); // write the SVG file
    }
}
