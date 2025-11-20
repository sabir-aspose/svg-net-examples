using System;
using Aspose.Svg;
using Aspose.Svg.Dom;

class Program
{
    static void Main()
    {
        // Load an SVG document (or create a new one)
        var doc = new SVGDocument();
        // Create a <div>‑like element that can host a shadow tree
        var host = doc.CreateElement("g");          // <g> is a container element
        doc.RootElement.AppendChild(host);

        // Attach an open shadow root to the host element
        ShadowRoot shadow = host.AttachShadow(ShadowRootMode.Open);

        // Add content to the shadow tree – a simple rectangle
        var rect = doc.CreateElement("rect");
        rect.SetAttribute("x", "10");
        rect.SetAttribute("y", "10");
        rect.SetAttribute("width", "80");
        rect.SetAttribute("height", "40");
        rect.SetAttribute("fill", "orange");
        shadow.AppendChild(rect);

        // Save the resulting SVG (the shadow tree is not rendered in the
        // static SVG output, but the API call succeeds and the structure exists)
        doc.Save("output.svg");
        Console.WriteLine("Shadow root attached and rectangle added.");
    }
}
