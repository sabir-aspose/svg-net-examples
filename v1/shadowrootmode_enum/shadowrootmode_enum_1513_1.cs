using System;
using Aspose.Svg;               // Core namespace
using Aspose.Svg.Dom;           // DOM classes (Element, ShadowRoot, etc.)

class ShadowRootDemo
{
    static void Main()
    {
        // 1. Load an existing SVG document (or create a new one).
        //    Here we assume a simple SVG file "sample.svg" exists.
        var doc = new SvgDocument("sample.svg");

        // 2. Get the root <svg> element – it will be the host for the shadow tree.
        Element svgRoot = doc.RootElement;   // confirmed property in the DOM

        // 3. Attach a shadow root in **open** mode.
        ShadowRoot shadow = svgRoot.AttachShadow(ShadowRootMode.Open);

        // 4. Verify the mode and host.
        Console.WriteLine($"Shadow mode : {shadow.Mode}");   // prints "Open"
        Console.WriteLine($"Shadow host: {shadow.Host.TagName}"); // prints "svg"

        // 5. (Optional) Add a simple element inside the shadow tree.
        //    For demonstration we create a <rect> and append it.
        var rect = doc.CreateElement("rect");
        rect.SetAttribute("x", "10");
        rect.SetAttribute("y", "10");
        rect.SetAttribute("width", "80");
        rect.SetAttribute("height", "80");
        rect.SetAttribute("fill", "lightblue");
        shadow.AppendChild(rect);

        // 6. Save the modified SVG – the shadow tree is kept in the document.
        doc.Save("sample-with-shadow.svg");
    }
}
