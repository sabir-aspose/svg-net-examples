using System;
using Aspose.Svg;
using Aspose.Svg.Dom;
using Aspose.Svg.Builder;

class Program
{
    static void Main()
    {
        // 1. Create an empty SVG document.
        var doc = new SVGDocument();

        // 2. Build a <rect> that will be animated.
        var rectBuilder = new SVGRectElementBuilder()
            .X(10).Y(10).Width(100).Height(50)
            .Fill("red");               // initial colour

        // 3. Add the rectangle to the document.
        doc.RootElement.AppendChild(rectBuilder.Build());

        // 4. Build a <set> animation that changes the rectangle's fill colour.
        var setBuilder = new SVGSetElementBuilder()
            .AttributeName("fill")       // target attribute
            .From("red")                 // optional start value
            .To("blue")                  // <-- the method you asked about
            .Begin("0s")                 // when the animation starts
            .Dur("2s");                  // how long it lasts

        // 5. Attach the animation to the rectangle.
        //    (the builder returns a ready‑to‑use SVGSetElement)
        var setElement = setBuilder.Build();
        rectBuilder.Build().AppendChild(setElement);

        // 6. Save the SVG file.
        doc.Save("animated-rect.svg");
        Console.WriteLine("SVG file created.");
    }
}
