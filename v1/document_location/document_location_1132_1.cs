using System;
using Aspose.Svg;
using Aspose.Svg.Dom;
using Aspose.Svg.Window;   // for IWindow if you need it

class Program
{
    static void Main()
    {
        // Load an SVG file (the file can be any valid SVG)
        var doc = new Document("sample.svg");

        // Get the Location object of the document
        Location loc = doc.Location;

        // Show the full URL of the loaded document
        Console.WriteLine("Document URL : " + loc.ToString());

        // Show individual parts of the URL
        Console.WriteLine("Origin       : " + loc.Origin);
        Console.WriteLine("Host         : " + loc.Host);
        Console.WriteLine("Hash (frag)  : " + loc.Hash);

        // Change the fragment identifier – this does not reload the file,
        // it only updates the URL inside the DOM (similar to navigating to #section2)
        loc.Hash = "section2";

        // Verify the change
        Console.WriteLine("New hash     : " + loc.Hash);
        Console.WriteLine("Updated URL  : " + loc.ToString());
    }
}
