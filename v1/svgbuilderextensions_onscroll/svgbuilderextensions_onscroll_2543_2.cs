using Aspose.Svg;
using Aspose.Svg.Builder;   // contains the fluent builders and the extension methods

class Program
{
    static void Main()
    {
        // 1. Create a new SVG document.
        var doc = new Document();

        // 2. Build a <rect> element and attach an onscroll handler.
        //    (Only the OnScroll call is shown – other builder methods (e.g. WithX, WithY, …)
        //    are omitted for brevity.)
        var rectBuilder = new RectBuilder()
                              .OnScroll("console.log('SVG element scrolled');");

        // 3. Build the actual SVG element.
        var rect = rectBuilder.Build();

        // 4. Add the rectangle to the document’s root <svg> element.
        doc.Root.AppendChild(rect);

        // 5. Save the SVG file.
        doc.Save("output.svg");
    }
}
