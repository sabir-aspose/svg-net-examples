using System;
using System.IO;
using Aspose.Svg;          // Aspose.SVG namespace

class Program
{
    static void Main()
    {
        // Path to a local SVG file (or any stream source)
        string svgPath = @"C:\Graphics\sample.svg";

        // Open the file as a stream
        using (FileStream stream = File.OpenRead(svgPath))
        {
            // Base URI is required – it is combined with relative references inside the SVG.
            // Here we use the file’s directory as the base.
            string baseUri = new Uri(Path.GetDirectoryName(svgPath) + Path.DirectorySeparatorChar).AbsoluteUri;

            // Load the document synchronously
            SVGDocument doc = new SVGDocument(stream, baseUri);

            // Retrieve the full document URL
            string documentUrl = doc.URL;

            Console.WriteLine("Document URL: " + documentUrl);
        }
    }
}
