using System;
using Aspose.Svg;
using Aspose.Svg.Builder;          // contains the SpreadMethod extension

class Program
{
    static void Main()
    {
        // 1️⃣ Create an empty SVG document
        var doc = new SvgDocument();

        // 2️⃣ Build a linear gradient and set spreadMethod = "repeat"
        var gradBuilder = doc.RootElement
            .CreateLinearGradientBuilder()
            .Id("myGrad")                     // give the gradient an id
            .Stop(0,   "red")                 // first colour‑stop
            .Stop(1,   "blue")                // second colour‑stop
            .SpreadMethod(SpreadMethod.Repeat); // ← uses SVG_SPREADMETHOD_REPEAT internally

        // Build the gradient element and add it to the document
        SVGGradientElement gradient = gradBuilder.Build();

        // 3️⃣ Verify the value that was written
        Console.WriteLine($"SpreadMethod = {gradient.SpreadMethod.ToString()}");
        // Expected output: "repeat"

        // 4️⃣ Use the gradient to fill a rectangle
        doc.RootElement
            .CreateRectangleBuilder()
            .X(0).Y(0).Width(200).Height(100)
            .Fill("url(#myGrad)")
            .Build();

        // 5️⃣ Save the SVG file
        doc.Save("gradient_repeat.svg");
    }
}
