using System;
using Aspose.Svg;
using Aspose.Svg.Dom;
using Aspose.Svg.Builder;
using Aspose.Svg.Saving;

class Program
{
    static void Main()
    {
        // 1. Create a new empty SVG document
        var doc = new SVGDocument();

        // 2. Build a <linearGradient> element
        var gradientBuilder = new SVGLinearGradientElementBuilder()
            .X1(0, LengthType.Px)          // start point (0,0)
            .Y1(0, LengthType.Px)
            .X2(200, LengthType.Px)        // end point (200,0) – X2 is the key call
            .Y2(0, LengthType.Px);

        // 3. Add two colour stops (required for a visible gradient)
        gradientBuilder.AddStop(0, "red");    // at 0%
        gradientBuilder.AddStop(1, "blue");   // at 100%

        // 4. Insert the gradient into <defs>
        var defs = doc.CreateElement("defs");
        doc.Root.AppendChild(defs);
        defs.AppendChild(gradientBuilder.Build());

        // 5. Create a rectangle that uses the gradient as fill
        var rect = doc.CreateElement("rect");
        rect.SetAttribute("x", "10");
        rect.SetAttribute("y", "10");
        rect.SetAttribute("width", "200");
        rect.SetAttribute("height", "100");
        rect.SetAttribute("fill", "url(#" + gradientBuilder.Id + ")"); // refer to the gradient
        doc.Root.AppendChild(rect);

        // 6. Save the SVG file
        doc.Save("gradient.svg", new SvgSaveOptions());
    }
}
