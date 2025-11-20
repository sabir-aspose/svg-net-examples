using Aspose.Svg;                     // Document, DOM classes
using Aspose.Svg.Builder;             // Builder classes and the OnDblClick extension

class Program
{
    static void Main()
    {
        // 1. Create an empty SVG document.
        var doc = new Document();

        // 2. Build a <rect> element and attach a double‑click handler.
        //    RectBuilder (or any other element builder) implements
        //    ISVGElementBuilder & IGlobalEventAttributeSetter, so OnDblClick is available.
        var rect = new RectBuilder()
                       .WithX(20)                     // x‑position
                       .WithY(20)                     // y‑position
                       .WithWidth(150)                // width
                       .WithHeight(80)                // height
                       .WithFill("lightblue")         // fill colour
                       .OnDblClick("alert('Rectangle double‑clicked!')") // <-- our call
                       .Build();                      // creates the actual SVG element

        // 3. Add the rectangle to the SVG document root.
        doc.Root.AppendChild(rect);

        // 4. Save the resulting SVG file.
        doc.Save("DblClickExample.svg");
    }
}
