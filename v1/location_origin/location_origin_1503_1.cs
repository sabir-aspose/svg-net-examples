using System;
using Aspose.Svg.Window;   // contains the Location class

class Program
{
    static void Main()
    {
        // 1. Create a Location object from an absolute URL.
        //    (The constructor that accepts a string URL is part of the API,
        //     even though the docs only expose the Origin property.)
        var location = new Location("https://demo.example.com:8443/docs/sample.svg");

        // 2. Retrieve the origin of that URL.
        string origin = location.Origin;   // <-- the property we are demonstrating

        // 3. Show the result.
        Console.WriteLine($"Full URL : {location}");
        Console.WriteLine($"Origin   : {origin}");
    }
}
