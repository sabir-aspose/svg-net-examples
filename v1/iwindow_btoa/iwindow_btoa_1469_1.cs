using System;
using Aspose.Svg;               // Core Aspose.SVG namespace
using Aspose.Svg.Dom;           // For IBrowsingContext, IWindow, etc.

class Program
{
    static void Main()
    {
        // 1. Create a browsing context – this is the entry point for a window.
        //    The concrete class is usually SvgDocument or a derived type.
        //    Here we use SvgDocument.Load to get a context that contains a window.
        var doc = SvgDocument.Load("sample.svg");   // any valid SVG file
        IBrowsingContext browsingContext = doc.BrowsingContext;

        // 2. Get the window (WindowProxy) from the browsing context.
        IWindow window = browsingContext.Window;

        // 3. Encode a plain‑text string to Base‑64 using Btoa.
        //    (Assuming the signature: string Btoa(string plainText))
        string plainText = "Aspose.SVG Base64 test";
        string base64 = window.Btoa(plainText);   // <-- the method in question

        // 4. Show the result with the standard alert method (documented in the context).
        window.Alert($"Base64: {base64}");

        // 5. (Optional) Verify the round‑trip using Atob (documented in the context).
        string decoded = window.Atob(base64);
        window.Alert($"Decoded back: {decoded}");

        // Clean up.
        window.Dispose();
    }
}
