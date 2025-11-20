using System;
using Aspose.Svg;
using Aspose.Svg.Builder;          // fluent builders
using Aspose.Svg.Builder.Extensions; // contains OnChange extension

class Program
{
    static void Main()
    {
        // 1. Create a new SVG document.
        var doc = new SvgDocument();

        // 2. Build a simple <input> element (an SVG <foreignObject> that hosts HTML input)
        //    and attach an onchange handler.
        var inputBuilder = doc.Root()
                              .ForeignObject()
                              .Width("200")
                              .Height("30")
                              .X("10")
                              .Y("10")
                              // The OnChange extension adds the onchange attribute.
                              .OnChange("alert('Value changed!');");

        // 3. Inside the foreignObject we place the actual HTML <input>.
        //    (The builder API lets us add raw markup.)
        inputBuilder.RawHtml("<input type=\"text\" value=\"\" />");

        // 4. Finish building the element.
        inputBuilder.Build();

        // 5. Save the SVG to a file.
        doc.Save("OnChangeExample.svg");
        Console.WriteLine("SVG with onchange saved.");
    }
}
