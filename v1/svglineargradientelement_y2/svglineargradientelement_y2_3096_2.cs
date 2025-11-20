using System;
using Aspose.Svg;
using Aspose.Svg.Builder;
using Aspose.Svg.DataTypes;   // LengthType enum

class Program
{
    static void Main()
    {
        // 1. Create an empty SVG document.
        var doc = new SVGDocument();

        // 2. Build a linear gradient whose end‑point y‑coordinate is 120 px.
        var gradientBuilder = new SVGLinearGradientElementBuilder(doc)
                                   .Id("myGrad")          // give the gradient an id
                                   .X1(0)                 // start point (x1, y1)
                                   .Y1(0)
                                   .X2(0)                 // end point (x2, y2)
                                   .Y2(120, LengthType.Px)   // <-- the Y2 we are interested in
                                   .AddStop(0.0, "red")   // colour‑stop at 0%
                                   .AddStop(1.0, "blue"); // colour‑stop at 100%

        // 3. Build the <linearGradient> element and add it to <defs>.
        var gradient = gradientBuilder.Build();
        doc.RootElement.AppendChild(gradient);

        // 4. Create a rectangle that uses the gradient as its fill.
        var rect = doc.CreateElement("rect");
        rect.SetAttribute("x", "10");
        rect.SetAttribute("y", "10");
        rect.SetAttribute("width", "200");
        rect.SetAttribute("height", "100");
        rect.SetAttribute("fill", "url(#myGrad)");
        doc.RootElement.AppendChild(rect);

        // 5. Read back the Y2 value (the property returns SVGAnimatedLength).
        SVGAnimatedLength y2Length = gradient.Y2;
        Console.WriteLine($"Gradient end‑point Y2 = {y2Length.BaseVal.Value}{y2Length.BaseVal.UnitType}");

        // 6. Save the SVG (optional).
        doc.Save("gradient_example.svg");
    }
}
