using Aspose.Svg;
using Aspose.Svg.Builder;          // contains the element builders and the extension methods

class Program
{
    static void Main()
    {
        // 1. Create a new SVG document.
        var doc = new SvgDocument();

        // 2. Build a <rect> element (the concrete builder type implements the required interfaces).
        var rectBuilder = new SvgRectBuilder()
            .WithX(10)               // set x‑position
            .WithY(20)               // set y‑position
            .WithWidth(150)          // set width
            .WithHeight(100)         // set height
            .WithFill("lightblue");  // set fill colour

        // 3. Attach an ondrop handler – the JavaScript code will run when something is dropped on the rectangle.
        rectBuilder.OnDrop("function(evt){ console.log('Dropped on rectangle'); }");

        // 4. Add the built rectangle to the document’s root.
        doc.RootElement.AppendChild(rectBuilder.Build());

        // 5. Save the SVG file.
        doc.Save("rectangle-with-ondrop.svg");
    }
}
