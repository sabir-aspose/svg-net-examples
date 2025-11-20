using System;
using System.Net;
using Aspose.Svg.Net;          // Aspose.SVG for .NET namespace

class Program
{
    static void Main()
    {
        // 1. Create a fresh CookieContainer (you could reuse an existing one)
        var cookies = new CookieContainer();

        // 2. Build a RequestMessage for the SVG resource you want to load
        var request = new RequestMessage("https://example.com/image.svg")
        {
            // 3. Attach the CookieContainer to the request
            CookieContainer = cookies,

            // optional – set HTTP method, timeout, etc.
            Method = HttpMethod.Get
        };

        // 4. (Illustrative) Show that the container is attached
        Console.WriteLine("CookieContainer attached: " + (request.CookieContainer != null));

        // 5. After the request is processed by Aspose.SVG (e.g., via a loader),
        //    any cookies returned by the server will be stored in 'cookies'.
        //    You can inspect them like this:
        foreach (Cookie c in cookies.GetCookies(new Uri("https://example.com")))
        {
            Console.WriteLine($"{c.Name} = {c.Value}");
        }
    }
}
