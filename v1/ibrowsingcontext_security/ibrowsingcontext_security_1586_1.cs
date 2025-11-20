using System;
using Aspose.Svg;
using Aspose.Svg.Dom;

class Program
{
    static void Main()
    {
        // 1. Load an SVG document (any valid SVG file)
        var document = new SvgDocument("sample.svg");

        // 2. Obtain the browsing context that the document is using.
        //    The SvgDocument implements IServiceProvider, so we can request
        //    the IBrowsingContext service from it.
        var browsingContext = (IBrowsingContext)document.GetService(typeof(IBrowsingContext));

        // 3. Read the sandbox flag.
        Sandbox securityFlag = browsingContext.Security;

        // 4. Act on the flag – here we simply write it to the console.
        Console.WriteLine($"Browsing context sandbox flag: {securityFlag}");
    }
}
