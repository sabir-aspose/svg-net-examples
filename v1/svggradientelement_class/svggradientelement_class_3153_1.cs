using System;
using Aspose.Svg;                     // Core Aspose.SVG namespace
using Aspose.Svg.Dom;                 // DOM classes (SVGElement, etc.)
using Aspose.Svg.Dom.Svg;             // Gradient element classes

class GradientDemo
{
    static void Main()
    {
        // 1. Create an empty SVG document (root <svg> element is added automatically)
        var doc = new SVGDocument();

        // 2. Create a <linearGradient> element – it derives from SVGGradientElement
        var linearGrad = new SVGLinearGradientElement();

        // 3. Give the gradient an id so it can be referenced later
        linearGrad.Attributes.SetNamedItem("id", doc.CreateAttribute("id"));
        linearGrad.Attributes["id"].Value = "myGradient";

        // 4. Add a single <stop> child (required for a usable gradient)
        var stop = doc.CreateElement("stop");
        stop.Attributes.SetNamedItem("offset", doc.CreateAttribute("offset"));
        stop.Attributes["offset"].Value = "0%";
        stop.Attributes.SetNamedItem("stop-color", doc.CreateAttribute("stop-color"));
        stop.Attributes["stop-color"].Value = "red";
        linearGrad.AppendChild(stop);

        // 5. Inspect the generic SVGGradientElement members
        Console.WriteLine($"Base URI            : {linearGrad.BaseURI ?? "(none)"}");
        Console.WriteLine($"Number of <stop>    : {linearGrad.ChildElementCount}");
        Console.WriteLine($"Total child nodes   : {linearGrad.ChildNodes.Length}");

        // 6. Add the gradient to the <defs> section of the document
        var defs = doc.CreateElement("defs");
        defs.AppendChild(linearGrad);
        doc.DocumentElement.AppendChild(defs);

        // 7. Save the SVG (optional – just to see the result)
        doc.Save("gradient_demo.svg");
    }
}
