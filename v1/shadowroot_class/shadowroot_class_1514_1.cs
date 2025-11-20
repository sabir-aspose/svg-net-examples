using System;
using Aspose.Svg;
using Aspose.Svg.Dom;

class ShadowRootDemo
{
    static void Main()
    {
        // Load an SVG document (any simple SVG will do)
        var doc = new SVGDocument("sample.svg");

        // Get the first <g> element – it will become the host of the shadow tree
        Element host = doc.RootElement.GetElementsByTagName("g")[0] as Element;

        // Create a shadow root in "open" mode and attach it to the host element
        ShadowRoot shadow = host.AttachShadow(ShadowRootMode.Open);

        // Verify the mode and the host
        Console.WriteLine($"Shadow mode : {shadow.Mode}");          // → Open
        Console.WriteLine($"Shadow host tag: {shadow.Host.TagName}"); // → g

        // (Optional) Add a simple rectangle to the shadow tree
        Element rect = doc.CreateElement("rect");
        rect.SetAttribute("x", "10");
        rect.SetAttribute("y", "10");
        rect.SetAttribute("width", "80");
        rect.SetAttribute("height", "40");
        rect.SetAttribute("fill", "orange");
        shadow.AppendChild(rect);

        // Save the modified SVG
        doc.Save("sample-with-shadow.svg");
    }
}
