using System;
using Aspose.Svg;          // Namespace that contains the Url class

class Program
{
    static void Main()
    {
        // 1. Create a Url instance from an absolute URL
        Url url = new Url("https://example.com:8080/path/to/resource?query=123#section");

        // 2. Optionally change a component
        url.Pathname = "/new/path";
        url.Protocol = "http";

        // 3. Get the JSON representation of the Url object
        string json = url.ToJson();

        // 4. Output the JSON string
        Console.WriteLine("Url as JSON:");
        Console.WriteLine(json);
    }
}
