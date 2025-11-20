using System;
using Aspose.Svg;
using Aspose.Svg.Builder;          // contains the fluent builders and the extension methods

class Program
{
    static void Main()
    {
        // 1. Create a document builder – it implements ISVGElementBuilder &
        //    IGlobalEventAttributeSetter, so the OnLoad extension is available.
        var docBuilder = new SvgDocumentBuilder();

        // 2. Attach a JavaScript handler that runs when the SVG document is loaded.
        docBuilder.OnLoad("alert('SVG document has been loaded');");

        // 3. (Optional) add a simple shape so the file is not empty.
        docBuilder.AddCircle()
                  .SetCenterX(60)
                  .SetCenterY(60)
                  .SetRadius(50)
                  .SetFill("lightcoral");

        // 4. Build the SVG document object.
        SvgDocument svgDoc = docBuilder.Build();

        // 5. Save the result.
        svgDoc.Save("example.svg");

        Console.WriteLine("SVG file created with an onload handler.");
    }
}
