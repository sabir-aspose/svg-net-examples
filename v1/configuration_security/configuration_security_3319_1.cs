using System;
using Aspose.Svg;               // Core namespace
using Aspose.Svg.Dom;           // For IBrowsingContext (optional)

class Program
{
    static void Main()
    {
        // 1. Create a configuration object
        Configuration cfg = Configuration.Create();

        // 2. Restrict the SVG content:
        //    – block any script execution
        //    – block form controls
        //    – block external resources (images, fonts, etc.)
        cfg.Security = Sandbox.BlockScripts |
                       Sandbox.BlockForms |
                       Sandbox.BlockExternalResources;

        // 3. (Optional) Show the applied sandbox flags via the browsing context
        //    (only possible after a document is loaded, shown here for illustration)
        // var document = new SvgDocument(cfg);
        // IBrowsingContext ctx = document.DefaultView;
        // Console.WriteLine($"Active sandbox: {ctx.Security}");

        Console.WriteLine("Configuration security sandbox applied.");
    }
}
