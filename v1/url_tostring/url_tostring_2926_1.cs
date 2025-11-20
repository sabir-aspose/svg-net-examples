using System;
using Aspose.Svg;          // <-- Aspose.Svg namespace

class Program
{
    static void Main()
    {
        // 1. Create a Url object from a base address
        Url url = new Url("https://example.com");

        // 2. Change individual parts of the URL
        url.Protocol = "http";          // change scheme
        url.Host = "www.my‑site.org";   // set host
        url.Pathname = "/images/logo.svg";
        url.Hash = "section2";

        // 3. Get the full textual representation
        string fullUrl = url.ToString();   // same as url.Href

        Console.WriteLine("Full URL: " + fullUrl);
        // Output:
        // Full URL: http://www.my-site.org/images/logo.svg#section2
    }
}
