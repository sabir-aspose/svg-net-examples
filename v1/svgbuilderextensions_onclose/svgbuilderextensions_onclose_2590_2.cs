using System;
using Aspose.Svg;
using Aspose.Svg.Builder;          // contains the builder extensions

class Program
{
    static void Main()
    {
        // 1. Create an empty SVG document.
        var svgDoc = new SvgDocument();

        // 2. Add a <dialog> element to the root and set its onclose handler.
        //    The AddElement method returns a builder that implements
        //    ISVGElementBuilder & IGlobalEventAttributeSetter, so OnClose can be used.
        svgDoc.Root()
              .AddElement("dialog")                     // <dialog> element
              .SetAttribute("id", "myDialog")           // optional id
              .OnClose("console.log('Dialog was closed');") // <-- our OnClose call
              .SetAttribute("open", "true");            // keep it open initially

        // 3. Save the SVG – the generated file contains the onclose attribute.
        svgDoc.Save("dialog-with-onclose.svg");

        Console.WriteLine("SVG file created.");
    }
}
