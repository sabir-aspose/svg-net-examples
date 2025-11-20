using System;
using Aspose.Svg;
using Aspose.Svg.Builder;          // contains the Paint enum
using Aspose.Svg.Dom;              // SVG DOM classes

class PaintEnumDemo
{
    static void Main()
    {
        // 1. Create an empty SVG document.
        var doc = new SvgDocument();

        // 2. Define a rectangle element.
        var rect = new SvgRectElement(doc);
        rect.X = new SvgLength(10);
        rect.Y = new SvgLength(10);
        rect.Width  = new SvgLength(80);
        rect.Height = new SvgLength(60);

        // 3. Apply paint modes using the Paint enum.
        //    (The Builder API internally translates these values to the
        //     appropriate SVG attributes – e.g. "fill: context-fill".)
        rect.SetAttribute("fill",   Paint.ContextFill.ToString().ToLower());   // "contextfill"
        rect.SetAttribute("stroke", Paint.ContextStroke.ToString().ToLower()); // "contextstroke"

        // 4. Add the rectangle to the document.
        doc.RootElement.AppendChild(rect);

        // 5. Save the SVG file.
        doc.Save("paint_enum_demo.svg");

        Console.WriteLine("SVG created – check paint_enum_demo.svg");
    }
}
