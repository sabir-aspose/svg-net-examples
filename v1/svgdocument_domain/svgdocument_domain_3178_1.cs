using System;
using Aspose.Svg;          // Aspose.SVG namespace

class Program
{
    static void Main()
    {
        // Load an SVG from a remote URL
        // (the constructor that accepts a string address is documented)
        var svgDoc = new SVGDocument("https://www.example.com/images/sample.svg");

        // Retrieve the domain that served the document
        string domain = svgDoc.Domain;   // read‑only property

        // Show the result
        Console.WriteLine($"Document domain: {(string.IsNullOrEmpty(domain) ? "<none>" : domain)}");
    }
}
