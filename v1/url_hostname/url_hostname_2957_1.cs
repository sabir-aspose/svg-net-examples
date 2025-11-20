using System;
using Aspose.Svg;          // Url class
using Aspose.Svg.Net;      // UrlResolver class (optional)

class Program
{
    static void Main()
    {
        // 1️⃣ Create a Url instance from a full address
        Url url = new Url("https://oldhost.com:8080/images/logo.svg");

        // 2️⃣ Read the current hostname
        Console.WriteLine($"Original hostname : {url.Hostname}");   // oldhost.com

        // 3️⃣ Change only the hostname (keep protocol, port, path, etc.)
        url.Hostname = "newhost.org";

        // 4️⃣ The other parts are untouched – you can inspect the whole URL
        Console.WriteLine($"Modified URL      : {url.Href}");
        // Output: https://newhost.org:8080/images/logo.svg

        // --------------------------------------------------------------
        // Optional: Resolve a relative URL against the modified base URL
        UrlResolver resolver = new UrlResolver();
        Url absolute = resolver.Resolve(url.Href, "../icons/icon.svg");
        Console.WriteLine($"Resolved URL      : {absolute.Href}");
        // Output: https://newhost.org:8080/icons/icon.svg
    }
}
