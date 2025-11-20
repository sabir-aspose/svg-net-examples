using System;
using Aspose.Svg;
using Aspose.Svg.Dom;
using Aspose.Svg.Dom.Svg;

class Program
{
    static void Main()
    {
        // 1. Create an empty SVG document
        var doc = new SVGDocument();

        // 2. Define a linear gradient (id = "myGrad")
        var grad = (SVGLinearGradientElement)doc.CreateElementNS(SVGNamespace.SVG, "linearGradient");
        grad.SetAttribute("id", "myGrad");
        grad.SetAttribute("x1", "0%");
        grad.SetAttribute("y1", "0%");
        grad.SetAttribute("x2", "100%");
        grad.SetAttribute("y2", "0%");

        // 3. Set the spread method to “pad”
        //    SpreadMethod is an SVGAnimatedEnumeration – we set its BaseVal.
        grad.SpreadMethod.BaseVal = SVGGradientElement.SVG_SPREADMETHOD_PAD;

        // 4. Add two colour stops
        var stop1 = (SVGStopElement)doc.CreateElementNS(SVGNamespace.SVG, "stop");
        stop1.SetAttribute("offset", "0%");
        stop1.SetAttribute("stop-color", "red");
        grad.AppendChild(stop1);

        var stop2 = (SVGStopElement)doc.CreateElementNS(SVGNamespace.SVG, "stop");
        stop2.SetAttribute("offset", "100%");
        stop2.SetAttribute("stop-color", "blue");
        grad.AppendChild(stop2);

        // 5. Add the gradient to <defs>
        var defs = (SVGDefsElement)doc.CreateElementNS(SVGNamespace.SVG, "defs");
        defs.AppendChild(grad);
        doc.RootElement.AppendChild(defs);

        // 6. Draw a rectangle that uses the gradient
        var rect = (SVGRectElement)doc.CreateElementNS(SVGNamespace.SVG, "rect");
        rect.SetAttribute("x", "10");
        rect.SetAttribute("y", "10");
        rect.SetAttribute("width", "200");
        rect.SetAttribute("height", "100");
        rect.SetAttribute("fill", "url(#myGrad)");
        doc.RootElement.AppendChild(rect);

        // 7. Save the SVG (or render it)
        doc.Save("gradient_pad.svg");
        Console.WriteLine("SVG with pad spread method saved.");
    }
}
