using System;
using Aspose.Svg;                     // core SVG types
using Aspose.Svg.Builder;            // fluent builders

class Program
{
    static void Main()
    {
        // 1. Create a new SVG document.
        var doc = new SvgDocument();

        // 2. Build a <rect> element and attach an onresize handler.
        //    The builder implements ISVGElementBuilder and ICommonEventAttributeSetter,
        //    therefore the OnResize extension is available.
        var rectBuilder = new SvgRectBuilder()
                              .X(10)                     // position
                              .Y(10)
                              .Width(200)
                              .Height(100)
                              .Fill("lightblue")
                              .OnResize("handleResize()");   // <-- onresize attribute

        // 3. Add the built rectangle to the document.
        doc.RootElement.AppendChild(rectBuilder.Build());

        // 4. (Optional) Add a simple script that defines the handler.
        var script = doc.CreateElement("script");
        script.TextContent = @"
            function handleResize() {
                console.log('SVG resized');
            }";
        doc.RootElement.AppendChild(script);

        // 5. Save the SVG file.
        doc.Save("output.svg");
        Console.WriteLine("SVG with onresize attribute saved.");
    }
}
