using System;
using Aspose.Svg;
using Aspose.Svg.Dom;      // for IBrowsingContext
using Aspose.Svg.Window;   // for IWindow

class Program
{
    static void Main()
    {
        // Load an SVG document (any SVG file will do)
        var doc = new SvgDocument("sample.svg");

        // Get the browsing context that the document is rendered in
        IBrowsingContext browsingContext = doc.BrowsingContext;

        // The window that belongs to this context
        IWindow currentWindow = browsingContext.Window;

        // The parent window (may be the same as currentWindow)
        IWindow parentWindow = currentWindow.Parent;

        // Show whether we are in a child context
        bool isTopLevel = ReferenceEquals(currentWindow, parentWindow);
        Console.WriteLine(isTopLevel
            ? "This SVG is a top‑level browsing context."
            : "This SVG is inside a child browsing context; its parent window was obtained.");
    }
}
