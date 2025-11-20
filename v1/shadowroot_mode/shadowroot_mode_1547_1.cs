using System;
using Aspose.Svg;
using Aspose.Svg.Dom;

class Program
{
    static void Main()
    {
        // Load (or create) an SVG document.
        var doc = new SvgDocument();
        // Create a <g> element that will host the shadow tree.
        var host = doc.CreateElement("g");
        doc.RootElement.AppendChild(host);

        // Attach a shadow root in **open** mode.
        ShadowRoot shadow = host.AttachShadow(ShadowRootMode.Open);

        // Verify the mode of the created shadow root.
        Console.WriteLine($"Shadow root mode: {shadow.Mode}");   // prints "Open"

        // Add a simple element inside the shadow tree.
        var rect = doc.CreateElement("rect");
        rect.SetAttribute("width", "100");
        rect.SetAttribute("height", "50");
        rect.SetAttribute("fill", "orange");
        shadow.AppendChild(rect);

        // Because the mode is Open we can retrieve the shadow root again.
        ShadowRoot retrieved = host.ShadowRoot;
        Console.WriteLine($"Retrieved mode matches: {retrieved?.Mode == ShadowRootMode.Open}");
    }
}
