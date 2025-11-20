using System;
using Aspose.Svg;               // core namespace
using Aspose.Svg.Dom;           // Document class

class Program
{
    static void Main()
    {
        // Load an SVG file (replace with your own path)
        var svgPath = @"C:\Temp\sample.svg";
        Document doc = new Document(svgPath);

        // Retrieve the declared character set / encoding
        string charset = doc.Charset;   // read‑only property

        Console.WriteLine($"SVG charset: {charset}");
    }
}
