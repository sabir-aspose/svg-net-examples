using Aspose.Svg;
using Aspose.Svg.Builder;
using Aspose.Svg.Dom.Svg;

class Program
{
    static void Main()
    {
        // 1️⃣ Create a new SVG document
        var doc = new SVGDocument();

        // 2️⃣ Build a linear gradient and set spreadMethod = repeat
        var gradient = doc.RootElement
            .CreateLinearGradientBuilder()
            .SpreadMethod(SpreadMethod.Repeat)   // ← pad, reflect or repeat
            .Stop(0f,   "red")                    // first colour stop
            .Stop(1f,   "blue")                   // last colour stop
            .Build();                             // creates <linearGradient>

        // 3️⃣ Use the gradient as a fill for a rectangle
        doc.RootElement
            .CreateRectBuilder()
            .X(10).Y(10).Width(200).Height(100)
            .Fill($"url(#{gradient.Id})")        // reference the gradient by id
            .Build();

        // 4️⃣ Save the SVG file
        doc.Save("gradient_spreadmethod.svg");
    }
}
