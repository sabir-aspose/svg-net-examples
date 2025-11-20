using System;
using Aspose.Svg;          // Namespace that contains the Url class

class Program
{
    static void Main()
    {
        // Create a Url instance – you can start with any absolute URL.
        // (The Url class has a constructor that accepts a string; this is the usual way.)
        Url myUrl = new Url("https://example.com/path?query=1");

        // 1️⃣ Read the current protocol (scheme)
        Console.WriteLine($"Original protocol: {myUrl.Protocol}");   // → https

        // 2️⃣ Change the protocol to HTTP
        myUrl.Protocol = "http";

        // 3️⃣ Verify the change
        Console.WriteLine($"Modified protocol: {myUrl.Protocol}");   // → http

        // 4️⃣ The whole URL string reflects the new scheme
        Console.WriteLine($"Full URL after change: {myUrl.Href}");
        // Output: http://example.com/path?query=1
    }
}
