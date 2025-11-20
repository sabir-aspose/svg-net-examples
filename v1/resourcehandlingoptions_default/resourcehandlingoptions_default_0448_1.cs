using System;
using Aspose.Svg;
using Aspose.Svg.Saving;

class Program
{
    static void Main()
    {
        // Load an SVG that references external images / CSS etc.
        var doc = new SvgDocument("input.svg");

        // Create save options for SVG output
        var saveOptions = new SaveOptions(SvgFileFormat.Svg);

        // Change the default resource handling to "Ignore"
        // (instead of the built‑in default "Save")
        saveOptions.ResourceHandlingOptions.Default = ResourceHandling.Ignore;

        // Save the result – external resources will be omitted
        doc.Save("output.svg", saveOptions);

        Console.WriteLine("SVG saved with resources ignored.");
    }
}
