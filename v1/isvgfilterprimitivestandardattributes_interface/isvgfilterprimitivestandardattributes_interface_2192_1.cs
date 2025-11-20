using System;
using Aspose.Svg;
using Aspose.Svg.Filters;          // filter‑primitive classes

class Program
{
    static void Main()
    {
        // 1. Create an empty SVG document.
        var doc = new SVGDocument();

        // 2. Create a <filter> element and add it to <defs>.
        var defs = doc.CreateElement("defs");
        doc.Root.AppendChild(defs);

        var filter = (SVGFilterElement)doc.CreateElement("filter");
        filter.SetAttribute("id", "myFilter");
        defs.AppendChild(filter);

        // 3. Create a filter primitive that implements ISVGFilterPrimitiveStandardAttributes.
        var blend = (SVGFEBlendElement)doc.CreateElement("feBlend");
        blend.SetAttribute("in", "SourceGraphic");
        blend.SetAttribute("in2", "BackgroundImage");
        blend.SetAttribute("mode", "multiply");
        blend.SetAttribute("result", "blended");   // sets the 'result' attribute
        filter.AppendChild(blend);

        // 4. Access the common attributes via the interface.
        var stdAttrs = (ISVGFilterPrimitiveStandardAttributes)blend;

        Console.WriteLine($"Result name : {stdAttrs.Result.AnimatedValue}");
        Console.WriteLine($"X position  : {stdAttrs.X.AnimatedValue.Value}");
        Console.WriteLine($"Y position  : {stdAttrs.Y.AnimatedValue.Value}");
        Console.WriteLine($"Width       : {stdAttrs.Width.AnimatedValue.Value}");
        Console.WriteLine($"Height      : {stdAttrs.Height.AnimatedValue.Value}");
    }
}
