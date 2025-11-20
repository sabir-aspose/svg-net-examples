using System;
using Aspose.Svg;
using Aspose.Svg.Saving;

class Program
{
    static void Main()
    {
        // Load an SVG that contains a <script> element or an external JS reference
        var document = new SvgDocument("input.svg");

        // Create SaveOptions and configure script handling
        var saveOptions = new SvgSaveOptions();
        // Discard all JavaScript – the <script> tags will be removed in the output
        saveOptions.ResourceHandlingOptions.JavaScript = ResourceHandling.Discard;

        // Save the modified SVG
        document.Save("output.svg", saveOptions);

        Console.WriteLine("SVG saved with JavaScript discarded.");
    }
}
