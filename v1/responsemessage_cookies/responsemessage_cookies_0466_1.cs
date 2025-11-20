using System;
using System.Net;
using Aspose.Svg.Net;          // Aspose.SVG for .NET namespace

class Program
{
    static void Main()
    {
        // 1. Create a response message (e.g. with status 200 OK)
        var response = new ResponseMessage(System.Net.HttpStatusCode.OK);

        // 2. Fill the Cookies collection with a couple of cookies
        var cookies = new CookieCollection();
        cookies.Add(new Cookie("session", "abc123", "/", "example.com"));
        cookies.Add(new Cookie("theme", "dark", "/", "example.com"));
        response.Cookies = cookies;               // <-- the property we are demonstrating

        // 3. Read and display the cookies that are stored in the response
        Console.WriteLine("Cookies returned by the server:");
        foreach (Cookie c in response.Cookies)
        {
            Console.WriteLine($"  {c.Name} = {c.Value}  (Domain={c.Domain})");
        }

        // (optional) Dispose when finished
        response.Dispose();
    }
}
