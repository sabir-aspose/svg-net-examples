using System;
using Aspose.Svg;          // Aspose.SVG namespace

class Program
{
    static void Main()
    {
        // Create a URL that already contains a query string
        var url = new Url("https://example.com/page?lang=en&mode=edit");

        // Get the IUrlSearchParams object
        IUrlSearchParams qs = url.SearchParams;

        // Read an existing parameter
        Console.WriteLine($"lang = {qs.Get("lang")}");   // → en

        // Add a new parameter
        qs.Append("theme", "dark");

        // Change an existing one (replaces all other "mode" entries)
        qs.Set("mode", "view");

        // Check if a key exists
        if (qs.Has("debug"))
            qs.Delete("debug");   // remove it if present

        // Get all values for a key (useful when the same key appears multiple times)
        foreach (var v in qs.GetAll("theme"))
            Console.WriteLine($"theme value = {v}");

        // Sort parameters alphabetically (optional)
        qs.Sort();

        // Write the updated query string back to the URL
        url.Search = qs.ToString();   // or simply use url.SearchParams later

        Console.WriteLine($"Updated URL: {url}");
    }
}
