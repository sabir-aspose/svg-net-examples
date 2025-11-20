using Aspose.Svg;
using Aspose.Svg.Dom;
using Aspose.Svg.Builder;

class Program
{
    static void Main()
    {
        // 1️⃣ Create an empty SVG document
        var doc = new SVGDocument();

        // 2️⃣ Define a radial gradient (id = "myGrad")
        var radial = doc.CreateElement("radialGradient") as SVGRadialGradientElement;
        radial.Id = "myGrad";
        doc.RootElement.AppendChild(radial);

        // 3️⃣ First colour stop – offset 0 (start of the gradient)
        var stopStart = new SVGStopElementBuilder()
            .Offset(0, StopUnitType.Number)                 // offset = 0
            .AddStyle("stop-color", "red")                  // colour = red
            .Build(doc);                                    // create the SVGStopElement
        radial.AppendChild(stopStart);

        // 4️⃣ Second colour stop – offset 1 (end of the gradient)
        var stopEnd = new SVGStopElementBuilder()
            .Offset(1, StopUnitType.Number)                 // offset = 1
            .AddStyle("stop-color", "blue")                 // colour = blue
            .Build(doc);
        radial.AppendChild(stopEnd);

        // 5️⃣ Use the gradient to fill a rectangle
        var rect = doc.CreateElement("rect") as SVGRectElement;
        rect.SetAttribute("width",  "200");
        rect.SetAttribute("height", "200");
        rect.SetAttribute("fill",   "url(#myGrad)");
        doc.RootElement.AppendChild(rect);

        // 6️⃣ Save the SVG
        doc.Save("GradientExample.svg");
    }
}
