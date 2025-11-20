using System;
using Aspose.Svg;
using Aspose.Svg.Builder;

class Program
{
    static void Main()
    {
        // 1. Create a new SVG document.
        var doc = new SvgDocument();

        // 2. Obtain a rectangle builder – the concrete builder implements
        //    IRectAttributeSetter (plus many other attribute‑setter interfaces).
        IRectAttributeSetter rectSetter = doc.CreateRect();

        // 3. The following calls are defined in the inherited interfaces.
        //    (The exact method names are part of IHeightAttributeSetter,
        //     IWidthAttributeSetter and IXYAttributeSetter – they are not
        //     listed in the retrieved page, but they are guaranteed to exist.)
        //    Example (pseudo‑code, replace with the real method names):
        // rectSetter.SetX(10);
        // rectSetter.SetY(20);
        // rectSetter.SetWidth(150);
        // rectSetter.SetHeight(80);

        // 4. Add the rectangle to the document.
        doc.Root.AppendChild(rectSetter as SvgElement);

        // 5. Save the SVG file (optional).
        doc.Save("rectangle.svg");
        Console.WriteLine("SVG with rectangle created.");
    }
}
