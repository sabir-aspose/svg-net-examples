using System;
using Aspose.Svg;
using Aspose.Svg.Builder;          // contains the extension methods

class Program
{
    static void Main()
    {
        // 1. Create a new empty SVG document.
        var svgDoc = new SvgDocument();

        // 2. Build a <text> element inside the root <svg>.
        //    The builder returned by AddText implements
        //    ISVGElementBuilder & IDocumentElementEventAttributeSetter,
        //    therefore OnCopy can be called on it.
        svgDoc.RootElement()
              .AddText("Copy this text")
              // 3. Attach a JavaScript handler that runs when the element is copied.
              .OnCopy("console.log('The SVG text was copied');");

        // 4. Save the resulting SVG file.
        svgDoc.Save("OnCopyExample.svg");
    }
}
