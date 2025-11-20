using System;
using Aspose.Svg;
using Aspose.Svg.Builder;          // contains the element builders and extension methods

class Program
{
    static void Main()
    {
        // 1. Create an empty SVG document.
        var svgDoc = new SvgDocument();

        // 2. Build a <rect> element.
        //    The builder implements ISVGElementBuilder & IGlobalEventAttributeSetter,
        //    so we can call OnDragEnter on it.
        var rectBuilder = new SvgRectElementBuilder(svgDoc)
            .WithX(10)                     // position
            .WithY(10)
            .WithWidth(200)
            .WithHeight(100)
            .WithFill("steelblue")         // visual style
            // 3. Attach a drag‑enter handler.
            .OnDragEnter("function(evt){ alert('Drag entered the rectangle!'); }");

        // 4. Add the built rectangle to the document.
        svgDoc.RootElement.AppendChild(rectBuilder.Build());

        // 5. Save the SVG file.
        svgDoc.Save("dragEnterExample.svg");
        Console.WriteLine("SVG saved – open dragEnterExample.svg in a browser to test.");
    }
}
