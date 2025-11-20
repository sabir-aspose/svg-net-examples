using System;
using Aspose.Svg;
using Aspose.Svg.Dom;
using Aspose.Svg.Collections;   // contains SVGListBase<T>

class Program
{
    static void Main()
    {
        // 1. Create a fresh SVG document.
        SvgDocument doc = new SvgDocument();

        // 2. Add a <rect> element – every SVG element that can have a
        //    “class” attribute exposes a list of class names (SVGListBase<string>).
        SvgElement rect = doc.CreateElement("rect");
        doc.RootElement.AppendChild(rect);

        // 3. Obtain the class‑list of the rectangle.
        //    The property returns an SVGListBase<string>.
        SVGListBase<string> classList = rect.ClassList;

        // 4. Append class names to the list.
        classList.AppendItem("highlight");
        classList.AppendItem("selected");

        // 5. Verify that the items were added.
        Console.WriteLine($"Number of classes: {classList.NumberOfItems}");
        foreach (string cls in classList)
            Console.WriteLine($" - {cls}");

        // (Optional) Save the SVG to see the result.
        doc.Save("output.svg");
    }
}
