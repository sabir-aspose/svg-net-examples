using System;
using Aspose.Svg;
using Aspose.Svg.Saving;

class Program
{
    static void Main()
    {
        // Load an SVG that may contain page references (e.g. <use xlink:href="page2.svg">)
        var doc = new SvgDocument("input.svg");

        // Create save options and limit the handling depth to 1
        var saveOpts = new SaveOptions();
        saveOpts.ResourceHandlingOptions.MaxHandlingDepth = 1;   // try -1 for “all pages”

        // Save the result – only resources up to the specified depth are processed
        doc.Save("output.svg", saveOpts);

        Console.WriteLine("Saved with MaxHandlingDepth = 1");
    }
}
