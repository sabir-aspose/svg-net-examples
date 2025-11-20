using System;
using Aspose.Svg;
using Aspose.Svg.Dom;
using Aspose.Svg.Dom.Svg;
using Aspose.Svg.Builder;

class Program
{
    static void Main()
    {
        // 1. Create a new SVG document
        var doc = new SVGDocument();

        // 2. <defs> container for reusable definitions
        var defs = doc.CreateElement<SVGDefsElement>();
        doc.Root.AppendChild(defs);

        // 3. First gradient – the one we will reference later
        var baseGrad = new SVGLinearGradientElementBuilder()
                           .Id("baseGrad")               // <linearGradient id="baseGrad">
                           .X1("0%").Y1("0%")
                           .X2("100%").Y2("0%")
                           .AddStop("0%", "red")
                           .AddStop("100%", "blue")
                           .Build(doc);
        defs.AppendChild(baseGrad);

        // 4. Second gradient – references the first one via xlink:href
        var refGrad = new SVGLinearGradientElementBuilder()
                          .Id("refGrad")
                          .Href("#baseGrad")            // <linearGradient href="#baseGrad">
                          .Build(doc);
        defs.AppendChild(refGrad);

        // 5. Use the referenced gradient on a rectangle
        var rect = doc.CreateElement<SVGRectElement>();
        rect.SetAttribute("x", "10");
        rect.SetAttribute("y", "10");
        rect.SetAttribute("width", "180");
        rect.SetAttribute("height", "80");
        rect.SetAttribute("fill", "url(#refGrad)"); // uses the referenced gradient
        doc.Root.AppendChild(rect);

        // 6. Save the SVG
        doc.Save("gradient-reference.svg");
        Console.WriteLine("SVG saved.");
    }
}
