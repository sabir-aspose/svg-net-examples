using System;
using Aspose.Svg;
using Aspose.Svg.Services;          // IUserAgentService, IRuntimeService, CSSEngineMode

// 1. Simple implementation of IUserAgentService
public class MyUserAgentService : IUserAgentService
{
    public string CharSet { get; set; } = "utf-8";

    public CSSEngineMode CSSEngineMode { get; set; } = CSSEngineMode.Standard;

    // FontsSettings is read‑only; we expose the default instance supplied by Aspose.SVG
    public Aspose.Svg.Fonts.FontsSettings FontsSettings { get; } = new Aspose.Svg.Fonts.FontsSettings();

    public string Language { get; set; } = "en-US";

    public bool ShowImagePlaceholders { get; set; } = true;
}

// 2. Use the custom service with the Aspose.SVG runtime
class Program
{
    static void Main()
    {
        // Create the runtime service (provided by Aspose.SVG)
        IRuntimeService runtime = new RuntimeService();

        // Attach our user‑agent implementation
        runtime.UserAgent = new MyUserAgentService();

        // Load an SVG document – the renderer will now use the settings above
        var document = new SvgDocument("sample.svg", runtime);

        // (Optional) Export to PNG just to prove the pipeline works
        document.Save("output.png", new SvgSaveOptions(SvgSaveFormat.Png));
        Console.WriteLine("SVG rendered with custom user‑agent settings.");
    }
}
