using System;
using Aspose.Svg;               // Core SVG classes
using Aspose.Svg.Saving;        // SVGSaveFormat enum

class Program
{
    static void Main()
    {
        // Load an existing SVG document (replace with your own file)
        var doc = new SVGDocument("input.svg");

        // Choose the desired output format
        SVGSaveFormat format = SVGSaveFormat.SVGZ;   // or SVGSaveFormat.SVG

        // Save the document using the selected format
        // The overload that accepts SVGSaveFormat determines the file type.
        doc.Save("output.svgz", format);

        Console.WriteLine($"Document saved as {format}");
    }
}
