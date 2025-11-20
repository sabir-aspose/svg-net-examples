using System;
using Aspose.Svg;
using Aspose.Svg.Dom;

class ShadowRootDemo
{
    static void Main()
    {
        // 1. Load an SVG document (any simple SVG will do)
        var doc = new SVGDocument("sample.svg");

        // 2. Pick an element that will host the shadow tree.
        //    Here we take the first <g> element; adjust the selector as needed.
        Element hostElement = doc.RootElement.GetElementsByTagName("g")[0];

        // 3. Attach an open shadow root to the host element.
        ShadowRoot shadow = hostElement.AttachShadow(ShadowRootMode.Open);

        // (Optional) – you could now add nodes to 'shadow' (e.g. another <rect>),
        // but the example focuses only on the API usage that is documented.

        // 4. Retrieve the shadow root via the Element.ShadowRoot property.
        ShadowRoot retrieved = hostElement.ShadowRoot;   // not null because mode is Open

        // 5. Show some information about the shadow tree.
        Console.WriteLine($"Shadow mode : {retrieved.Mode}");   // prints "Open"
        Console.WriteLine($"Host tag    : {retrieved.Host.TagName}"); // prints the host's tag, e.g. "g"
    }
}
