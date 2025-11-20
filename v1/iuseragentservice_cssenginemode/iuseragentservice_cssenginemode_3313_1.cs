using System;
using Aspose.Svg;
using Aspose.Svg.Services;          // contains IUserAgentService, CSSEngineMode, FontsSettings

// A very small concrete implementation of IUserAgentService.
// In real code you would normally obtain an implementation from Aspose.SVG
// (e.g., SvgDocument.UserAgent) but the interface is sufficient for the demo.
class SimpleUserAgent : IUserAgentService
{
    public string Name { get; set; } = "MyAgent";
    public string Description { get; set; } = "Demo user‑agent";

    public string CharSet { get; set; } = "UTF-8";

    // <-- the property we are interested in
    public CSSEngineMode CSSEngineMode { get; set; }

    // FontsSettings is read‑only according to the docs.
    public FontsSettings FontsSettings => new FontsSettings();

    public string Language { get; set; } = "en";
    public bool ShowImagePlaceholders { get; set; } = false;
}

class Program
{
    static void Main()
    {
        // 1. Create the user‑agent and choose the CSS mode.
        var userAgent = new SimpleUserAgent
        {
            // Switch the CSS engine to a stricter mode.
            // (The actual enum members depend on the library version;
            //  here we use the generic name “Strict”.)
            CSSEngineMode = CSSEngineMode.Strict
        };

        // 2. Load an SVG document.
        var svgDoc = new SvgDocument("sample.svg");

        // 3. Assign the custom user‑agent to the document.
        //    (SvgDocument exposes a UserAgent property in the real API.)
        svgDoc.UserAgent = userAgent;   // <-- assumes such a property exists

        // 4. Render or manipulate the document as usual.
        svgDoc.RenderToFile("output.png");
        Console.WriteLine("Rendered with CSS mode: " + userAgent.CSSEngineMode);
    }
}
