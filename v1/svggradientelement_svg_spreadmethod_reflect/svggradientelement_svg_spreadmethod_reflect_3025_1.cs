using System;
using Aspose.Svg;
using Aspose.Svg.Dom;
using Aspose.Svg.Dom.Svg;

class ReflectGradientDemo
{
    static void Main()
    {
        // 1. Create a new SVG document
        var doc = new SVGDocument();

        // 2. Create a <defs> section to hold the gradient
        var defs = doc.CreateElementNS(SVGNamespace.SVG, "defs");
        doc.RootElement.AppendChild(defs);

        // 3. Build a linear gradient
        var linearGrad = (SVGLinearGradientElement)doc.CreateElementNS(
            SVGNamespace.SVG, "linearGradient");

        //   – give it an id so we can reference it later
        linearGrad.SetAttribute("id", "myGrad");

        //   – set the reflect spread method using the constant
        //     (SVGAnimatedEnumeration exposes a BaseVal property that holds the ushort value)
        linearGrad.SpreadMethod.BaseVal = SVGGradientElement.SVG_SPREADMETHOD_REFLECT;

        //   – define two colour stops
        var stop1 = doc.CreateElementNS(SVGNamespace.SVG, "stop");
        stop1.SetAttribute("offset", "0%");
        stop1.SetAttribute("stop-color", "red");
        linearGrad.AppendChild(stop1);

        var stop2 = doc.CreateElementNS(SVGNamespace.SVG, "stop");
        stop2.SetAttribute("offset", "100%");
        stop2.SetAttribute("stop-color", "blue");
        linearGrad.AppendChild(stop2);

        // 4. Add the gradient to <defs>
        defs.AppendChild(linearGrad);

        // 5. Create a rectangle that uses the gradient as its fill
        var rect = (SVGRectElement)doc.CreateElementNS(SVGNamespace.SVG, "rect");
        rect.SetAttribute("x", "10");
        rect.SetAttribute("y", "10");
        rect.SetAttribute("width", "200");
        rect.SetAttribute("height", "100");
        rect.SetAttribute("fill", "url(#myGrad)");
        doc.RootElement.AppendChild(rect);

        // 6. Save the SVG – you’ll see the gradient reflected beyond its stops
        doc.Save("reflect-gradient.svg");
    }
}
