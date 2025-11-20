using System;
using Aspose.Svg;
using Aspose.Svg.Dom;
using Aspose.Svg.Builder;

class Program
{
    static void Main()
    {
        // 1. Create an empty SVG document
        var doc = new SvgDocument();

        // 2. Add a <rect> element
        var rect = (SvgRect)doc.CreateElement("rect");
        rect.SetAttribute("x", "10");
        rect.SetAttribute("y", "10");
        rect.SetAttribute("width", "80");
        rect.SetAttribute("height", "80");

        // 3. Set a *context* fill colour on the document root
        //    (this colour will be used by the rectangle because we use context‑fill)
        doc.RootElement.SetAttribute("fill", "#4CAF50");   // a green colour

        // 4. Build the paint value "context-fill" and assign it to the rectangle
        string paintValue = new PaintBuilder()
                                .ContextFill()   // ← use the current context fill colour
                                .Build();        // returns the string "context-fill"

        rect.SetAttribute("fill", paintValue);

        // 5. Add the rectangle to the SVG and save
        doc.RootElement.AppendChild(rect);
        doc.Save("output.svg");
    }
}
