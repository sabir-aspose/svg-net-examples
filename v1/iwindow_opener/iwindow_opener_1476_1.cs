using System;
using Aspose.Svg;
using Aspose.Svg.Dom;
using Aspose.Svg.Window;

class OpenerDemo
{
    static void Main()
    {
        // Load an SVG document – the document creates a browsing context internally.
        SvgDocument doc = new SvgDocument("sample.svg");

        // Obtain the Window object that belongs to the document’s browsing context.
        IWindow thisWindow = ((IBrowsingContext)doc).Window;

        // -------------------------------------------------
        // 1. Read the opener (if the SVG was opened from another window)
        // -------------------------------------------------
        IWindow opener = thisWindow.Opener;

        if (opener != null)
        {
            // The current SVG was opened from another window – show a message there.
            opener.Alert("Hello from the child SVG!");
        }
        else
        {
            // No opener exists (e.g., the document was loaded directly).
            thisWindow.Alert("No opener window is associated with this SVG.");
        }

        // -------------------------------------------------
        // 2. Disown the opener – after this the child can no longer be accessed from the parent.
        // -------------------------------------------------
        thisWindow.Opener = null;   // break the link

        // Verify that the opener is now null.
        if (thisWindow.Opener == null)
            thisWindow.Alert("Opener has been disowned.");
    }
}
