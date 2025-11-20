using System;
using Aspose.Svg;
using Aspose.Svg.Services;   // contains IUserAgentService
using Aspose.Svg.Rendering; // for SvgRenderer (optional)

class Program
{
    static void Main()
    {
        // 1. Create a default configuration (holds the user‑agent service)
        var config = new Configuration();

        // 2. Obtain the user‑agent service from the configuration
        IUserAgentService ua = config.UserAgentService;

        // 3. Access the FontsSettings object
        FontsSettings fonts = ua.FontsSettings;

        // 4. Add a folder that contains the fonts you want to use
        //    (replace with a real path on your machine)
        fonts.SetFontsLookupFolder(@"C:\MyFonts");

        // 5. (Optional) Verify the folders that are now registered
        string[] folders = fonts.GetFontsLookupFolders();
        Console.WriteLine("Font lookup folders:");
        foreach (var f in folders)
            Console.WriteLine($"  {f}");

        // 6. Load and render an SVG – the renderer will now use the fonts from the folder above
        var document = new SvgDocument(@"example.svg", config);
        var renderer = new SvgRenderer();
        renderer.Render(document, "output.png");
    }
}
