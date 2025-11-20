using System;
using Aspose.Svg;
using Aspose.Svg.Dom;
using Aspose.Svg.Window;

class Program
{
    static void Main()
    {
        // 1. Load an SVG document – the document creates its own browsing context.
        SvgDocument svg = new SvgDocument("sample.svg");

        // 2. Obtain the browsing context that the document lives in.
        //    (SvgDocument implements IBrowsingContext via the BrowsingContext property.)
        IBrowsingContext ctx = svg.BrowsingContext;

        // 3. Get the window proxy.
        IWindow win = ctx.Window;

        // 4. Use a window‑level API – show a modal alert.
        win.Alert("SVG document loaded successfully.");

        // 5. (Optional) Access the document through the window.
        Document doc = win.Document;
        Console.WriteLine($"Root element: <{doc.DocumentElement.TagName}>");
    }
}
