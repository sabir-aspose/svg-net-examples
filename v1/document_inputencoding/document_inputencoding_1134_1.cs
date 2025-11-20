using System;
using Aspose.Svg;                 // Aspose.SVG namespace
using Aspose.Svg.Dom;             // DOM classes (Document, etc.)

class Program
{
    static void Main()
    {
        // Path to the SVG file you want to inspect
        string svgPath = @"C:\Samples\example.svg";

        // Load the SVG document
        Document doc = new Document(svgPath);

        // Retrieve the encoding that was declared in the source file
        string encoding = doc.InputEncoding;

        // Show the result
        Console.WriteLine($"The SVG file '{svgPath}' declares encoding: {encoding}");
    }
}
