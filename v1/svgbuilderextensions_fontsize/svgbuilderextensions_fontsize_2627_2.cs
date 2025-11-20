using System;
using Aspose.Svg;
using Aspose.Svg.Builder;          // contains the builder classes and extensions
using Aspose.Svg.Drawing;          // for LengthType enum

class Program
{
    static void Main()
    {
        // 1. Create an empty SVG document.
        var doc = new SvgDocument();

        // 2. Build a <text> element.
        //    SvgTextBuilder implements IAttributeSetter & IPresentationAttributeSetter,
        //    so the FontSize extension is available.
        var textBuilder = new SvgTextBuilder()
            .Text("Hello, Aspose.SVG!")          // set the text content
            .X(10)                               // X coordinate
            .Y(40)                               // Y coordinate
            .FontSize(32, LengthType.Px);        // <-- set font-size to 32px

        // 3. Append the built element to the document root.
        doc.RootElement.AppendChild(textBuilder.Build());

        // 4. Save the SVG to a file (or stream).
        doc.Save("font-size-example.svg");
        Console.WriteLine("SVG file created.");
    }
}
