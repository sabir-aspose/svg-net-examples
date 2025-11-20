using System;
using System.IO;
using Aspose.Svg;          // Namespace that contains SVGDocument

class Program
{
    static void Main()
    {
        // Assume we have an SVG file on disk.
        string svgPath = @"C:\Temp\example.svg";

        // Load the SVG into an SVGDocument.
        // The second argument is the base URI – we give the file’s folder.
        using (FileStream fs = File.OpenRead(svgPath))
        {
            var doc = new SVGDocument(fs, Path.GetDirectoryName(svgPath));

            // The Referrer property tells us how the document was reached.
            // Because we loaded it from a file, it will be an empty string.
            string referrer = doc.Referrer;

            Console.WriteLine($"SVG URL      : {doc.URL}");
            Console.WriteLine($"Referrer     : {(string.IsNullOrEmpty(referrer) ? "<none>" : referrer)}");
        }
    }
}
