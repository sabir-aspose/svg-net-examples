using System;
using Aspose.Svg;
using Aspose.Svg.Builder;

class Program
{
    static void Main()
    {
        // 1. Create an empty SVG document.
        var doc = new SVGDocument();

        // 2. Add a simple rectangle that we will target with the view.
        var rect = new SVGRectElementBuilder()
                        .X(10).Y(20)
                        .Width(200).Height(100)
                        .Fill("orange")
                        .Id("myRect")          // give it an id so the view can target it
                        .Build();
        doc.RootElement.AppendChild(rect);

        // 3. Build a <view> element and set its viewTarget to the rectangle's id.
        var view = new SVGViewElementBuilder()
                       .ViewTarget("myRect")   // viewTarget attribute = "myRect"
                       .Build();

        // 4. Append the view element to the SVG root.
        doc.RootElement.AppendChild(view);

        // 5. Save the SVG file.
        doc.Save("view_example.svg");
    }
}
