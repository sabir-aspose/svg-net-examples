using System;
using Aspose.Svg;
using Aspose.Svg.Window;   // IWindow and Location live here

class Program
{
    static void Main()
    {
        // Load an SVG document (any valid SVG file)
        var svgDoc = new SvgDocument("sample.svg");

        // Obtain the window that hosts the document
        IWindow window = svgDoc.Window;

        // 1️⃣ Read the current query string
        string currentQuery = window.Location.Search;   // e.g. "?page=1"
        Console.WriteLine($"Current query: {currentQuery}");

        // 2️⃣ Change the query part of the URL
        // (the leading '?' is optional – it will be stripped automatically)
        window.Location.Search = "page=2&sort=asc";

        // 3️⃣ Verify the navigation – the whole URL is updated
        Console.WriteLine($"New full URL: {window.Location.ToString()}");
    }
}
