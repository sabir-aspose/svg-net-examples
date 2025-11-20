using System;
using Aspose.Svg;          // Namespace that contains HttpMethod

class Program
{
    static void Main()
    {
        // Use the built‑in static properties
        HttpMethod getMethod = HttpMethod.Get;
        HttpMethod postMethod = HttpMethod.Post;

        // Or create a custom method
        HttpMethod custom = new HttpMethod("PATCH");

        // Convert each HttpMethod to its string representation
        Console.WriteLine("GET  => " + getMethod.ToString());
        Console.WriteLine("POST => " + postMethod.ToString());
        Console.WriteLine("Custom => " + custom.ToString());
    }
}
