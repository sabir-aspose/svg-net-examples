using System;
using Aspose.Svg;               // Aspose.Svg namespace

class Program
{
    static void Main()
    {
        // 1. Create a Url instance from a base address
        Url url = new Url("https://example.com/path/page.html");

        // 2. Set the whole query string at once
        url.Search = "?lang=en&theme=dark";
        Console.WriteLine(url.Href);   // https://example.com/path/page.html?lang=en&theme=dark

        // 3. Manipulate individual query parameters via SearchParams
        IUrlSearchParams qs = url.SearchParams;

        // Append a new parameter
        qs.Append("page", "5");

        // Change an existing parameter
        qs.Set("theme", "light");

        // Remove a parameter
        qs.Delete("lang");

        // The Url object reflects the changes automatically
        Console.WriteLine(url.Href);   // https://example.com/path/page.html?theme=light&page=5
    }
}
