using System;
using Aspose.Svg;
using Aspose.Svg.Dom;
using Aspose.Svg.Dom.Css;   // for ICSSStyleDeclaration

class Program
{
    static void Main()
    {
        // 1. Load an existing SVG (or create a new one)
        var doc = new SVGDocument("input.svg");

        // 2. Find the first <rect> element (any element works)
        var rect = doc.RootElement.GetElementsByTagName("rect")[0] as SVGElement;
        if (rect == null) return;

        // 3. Access the inline style declaration
        ICSSStyleDeclaration style = rect.Style;

        // 4. Set / modify CSS properties
        style.SetProperty("fill", "orange");          // fill color
        style.SetProperty("stroke", "black");         // stroke color
        style.SetProperty("stroke-width", "2");       // stroke thickness

        // 5. (Optional) read a property back
        string fill = style.GetPropertyValue("fill");
        Console.WriteLine($"Rectangle fill set to: {fill}");

        // 6. Save the modified SVG
        doc.Save("output.svg");
    }
}
