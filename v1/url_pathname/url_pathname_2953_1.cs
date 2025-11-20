using System;
using Aspose.Svg;          // Core SVG classes
using Aspose.Svg.Net;      // UrlResolver utility

class Program
{
    static void Main()
    {
        // 1️⃣ Create a Url object from an absolute address
        Url url = new Url("https://example.com/images/logo.svg?size=large");

        // 2️⃣ Read the current path
        Console.WriteLine("Original Pathname : " + url.Pathname);   // /images/logo.svg

        // 3️⃣ Change only the path – keep host, protocol, query unchanged
        url.Pathname = "/assets/icons/app-icon.svg";

        // 4️⃣ Verify the whole URL after the change
        Console.WriteLine("Modified URL      : " + url.Href);        // https://example.com/assets/icons/app-icon.svg?size=large

        // --------------------------------------------------------------
        // 5️⃣ Resolve a relative URL against a base URL using UrlResolver
        UrlResolver resolver = new UrlResolver();
        Url absolute = resolver.Resolve("https://example.com/docs/", "../styles/main.css");

        Console.WriteLine("Resolved Pathname : " + absolute.Pathname); // /styles/main.css
        Console.WriteLine("Resolved URL      : " + absolute.Href);     // https://example.com/styles/main.css
    }
}
