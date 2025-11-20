using System;
using Aspose.Svg;                     // core SVG classes
using Aspose.Svg.Builder;            // builder extensions (OnFocus, etc.)

class Program
{
    static void Main()
    {
        // 1. Create a new empty SVG document
        var doc = new Document();

        // 2. Build a <circle> element with the builder API
        //    (the concrete builder type implements ISVGElementBuilder &
        //     IGlobalEventAttributeSetter, so OnFocus can be used)
        var circleBuilder = doc.Root
                               .AddElement("circle")          // creates a generic element builder
                               .SetAttribute("cx", "50")      // centre X
                               .SetAttribute("cy", "50")      // centre Y
                               .SetAttribute("r",  "40")      // radius
                               .SetAttribute("fill", "orange");

        // 3. Attach a focus‑handler script
        circleBuilder.OnFocus("alert('Circle got focus!');");

        // 4. Save the SVG file
        doc.Save("focus-example.svg");
        Console.WriteLine("SVG file created.");
    }
}
