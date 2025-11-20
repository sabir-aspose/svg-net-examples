using System;
using Aspose.Svg;
using Aspose.Svg.Dom;

class Program
{
    static void Main()
    {
        // 1. Load an SVG document (or create a new one)
        var doc = new SVGDocument();
        var root = doc.RootElement;                     // <svg> element

        // 2. Create a regular <g> element that will host a shadow tree
        var hostElement = doc.CreateElement("g");
        hostElement.SetAttribute("id", "myHost");
        root.AppendChild(hostElement);

        // 3. Attach an *open* shadow root to the host element
        ShadowRoot shadow = hostElement.AttachShadow(ShadowRootMode.Open);

        // 4. Verify the host of the shadow root
        Element hostFromShadow = shadow.Host;           // <-- ShadowRoot.Host
        Console.WriteLine($"Shadow root is attached to element with id: {hostFromShadow.GetAttribute("id")}");

        // 5. (optional) Add something to the shadow tree
        var rect = doc.CreateElement("rect");
        rect.SetAttribute("width", "100");
        rect.SetAttribute("height", "50");
        rect.SetAttribute("fill", "orange");
        shadow.AppendChild(rect);
    }
}
