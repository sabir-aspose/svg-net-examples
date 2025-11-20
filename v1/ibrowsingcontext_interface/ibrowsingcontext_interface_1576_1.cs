using System;
using Aspose.Svg;               // Core namespace
using Aspose.Svg.Dom;           // IBrowsingContext lives here
using Aspose.Svg.Dom.Css;       // for possible CSS services (optional)

class Program
{
    static void Main()
    {
        // Assume we have a concrete browsing context implementation.
        // In real code you obtain it from Aspose.SVG APIs that create a document,
        // e.g. SvgDocument.Load(...).BrowsingContext, but the concrete type is not
        // required for this illustration – we only need the interface.
        using (IBrowsingContext context = CreateBrowsingContext())
        {
            // 1. Current document displayed in this context
            var doc = context.ActiveDocument;
            Console.WriteLine($"Document root element: {doc?.Root?.TagName}");

            // 2. DOM implementation used to create nodes
            var domImpl = context.DOMImplementation;
            Console.WriteLine($"DOMImplementation supports SVG: {domImpl.HasFeature("SVG", "1.1")}");

            // 3. Network services – useful for loading external images, fonts, etc.
            var network = context.Network;
            Console.WriteLine($"Network is online: {network.IsOnline}");

            // 4. Parent context (null for top‑level windows)
            var parent = context.Parent;
            Console.WriteLine($"Has parent context: {parent != null}");

            // 5. Security flag (sandboxed or not)
            var isSandboxed = context.Security;
            Console.WriteLine($"Sandboxed: {isSandboxed}");

            // 6. Window proxy – gives access to timers, animation frames, etc.
            var window = context.Window;
            Console.WriteLine($"Window inner width: {window.InnerWidth}");
        }
    }

    // -----------------------------------------------------------------
    // Helper that creates a concrete browsing context.
    // In a real application you would obtain this from Aspose.SVG
    // (e.g., SvgDocument.Load(...).BrowsingContext).  Here we use a
    // placeholder implementation that simply returns a mock object.
    // -----------------------------------------------------------------
    private static IBrowsingContext CreateBrowsingContext()
    {
        // The Aspose.SVG library provides a default implementation called
        // BrowsingContext (internal).  For demonstration we return a
        // simple stub that satisfies the interface.
        return new StubBrowsingContext();
    }
}

// ---------------------------------------------------------------------
// Very small stub implementation – only for compile‑time illustration.
// ---------------------------------------------------------------------
class StubBrowsingContext : IBrowsingContext
{
    public IDocument ActiveDocument => new SvgDocument();          // empty document
    public IDOMImplementation DOMImplementation => new DOMImplementation();
    public INetwork Network => new StubNetwork();
    public IBrowsingContext Parent => null;
    public bool Security => false;
    public IWindow Window => new StubWindow();

    public void Dispose() { /* release resources if any */ }

    // IServiceProvider implementation – not used in this example
    public object GetService(Type serviceType) => null;
}

// Minimal supporting stubs (only members used above)
class StubNetwork : INetwork
{
    public bool IsOnline => true;
}
class StubWindow : IWindow
{
    public double InnerWidth => 1024;
}
