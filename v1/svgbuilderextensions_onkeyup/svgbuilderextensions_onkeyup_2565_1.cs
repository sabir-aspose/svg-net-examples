using Aspose.Svg;
using Aspose.Svg.Builder;   // contains the builder classes and the extension methods

class Program
{
    static void Main()
    {
        // 1. Create a new empty SVG document.
        var doc = new Document();

        // 2. Build a <rect> element and attach a key‑up handler.
        //    The builder returned by AddRect() implements ISVGElementBuilder &
        //    IGlobalEventAttributeSetter, therefore OnKeyUp can be called.
        doc.RootElement()
           .AddRect()
           .SetAttribute("x", "20")
           .SetAttribute("y", "20")
           .SetAttribute("width", "150")
           .SetAttribute("height", "80")
           .SetAttribute("fill", "lightblue")
           .OnKeyUp("console.log('Key released on the rectangle');");

        // 3. Save the SVG file – the generated <rect> now contains:
        //    onkeyup="console.log('Key released on the rectangle');"
        doc.Save("KeyUpExample.svg");
    }
}
