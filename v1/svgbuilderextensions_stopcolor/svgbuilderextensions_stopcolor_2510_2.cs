using System.Drawing;               // for System.Drawing.Color
using Aspose.Svg;                    // core SVG classes
using Aspose.Svg.Builder;           // builder extensions

class Program
{
    static void Main()
    {
        // 1️⃣ Create a new SVG document
        var svg = new SVGDocument();

        // 2️⃣ Define a linear gradient (id = "myGrad")
        var gradient = svg.Defs
                          .AddLinearGradient()
                          .Id("myGrad");

        // 3️⃣ First stop – offset 0 % – red colour
        gradient.AddStop(0)                 // offset = 0
                .StopColor(Color.Red);      // <-- StopColor in action

        // 4️⃣ Second stop – offset 100 % – blue colour
        gradient.AddStop(1)                 // offset = 1 (100 %)
                .StopColor(Color.Blue);

        // 5️⃣ Draw a rectangle that uses the gradient as its fill
        svg.Root
           .AddRect()
           .X(10).Y(10).Width(200).Height(100)
           .Fill("url(#myGrad)");

        // 6️⃣ Save the SVG file
        svg.Save("gradient.svg");
    }
}
