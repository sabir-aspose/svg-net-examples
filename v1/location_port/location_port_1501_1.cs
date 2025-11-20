using System;
using Aspose.Svg;
using Aspose.Svg.Window;   // contains the Location class

class Program
{
    static void Main()
    {
        // Create a Location object from an absolute URL that includes a port.
        // (The constructor that accepts a URL string is part of the API.)
        Location loc = new Location("http://example.com:8080/sample.svg");

        // ----- read the current port -----
        string currentPort = loc.Port;               // "8080"
        Console.WriteLine($"Current port: {currentPort}");

        // ----- change the port -----
        // Setting the Port property rewrites the URL and navigates to it.
        loc.Port = "9090";

        // The URL is now updated – you can see the whole URL via ToString().
        Console.WriteLine($"URL after port change: {loc.ToString()}");
        // Output: http://example.com:9090/sample.svg
    }
}
