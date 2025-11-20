using System;
using Aspose.Svg;
using Aspose.Svg.Dom;
using Aspose.Svg.Dom.Css;   // contains ICSS2Properties

class Program
{
    static void Main()
    {
        // 1. Load an existing SVG document.
        var doc = new SVGDocument("input.svg");

        // 2. Get the first graphical element (for demo purposes).
        //    Every SVG element derives from IElement and has a Style property.
        IElement element = doc.RootElement.FirstChild as IElement;
        if (element == null)
        {
            Console.WriteLine("No element found.");
            return;
        }

        // 3. The Style object implements ICSS2Properties – cast it.
        ICSS2Properties style = element.Style as ICSS2Properties;
        if (style == null)
        {
            Console.WriteLine("Element style does not implement ICSS2Properties.");
            return;
        }

        // 4. Set the page‑break‑before property.
        style.PageBreakBefore = "always";

        // 5. Save the SVG with the new style.
        doc.Save("output.svg");
        Console.WriteLine("Page break before applied and file saved.");
    }
}
