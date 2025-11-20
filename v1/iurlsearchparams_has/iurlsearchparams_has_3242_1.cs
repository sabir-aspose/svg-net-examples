using System;
using Aspose.Svg;          // Aspose.SVG namespace

class Program
{
    static void Main()
    {
        // Create a URL with an initial query string
        var url = new Url("https://example.com/page?lang=en&mode=edit");

        // Get the IUrlSearchParams object that represents the query part
        IUrlSearchParams query = url.SearchParams;

        // Check for an existing parameter
        bool hasLang = query.Has("lang");   // true
        bool hasTheme = query.Has("theme"); // false

        Console.WriteLine($"Has 'lang' ? {hasLang}");
        Console.WriteLine($"Has 'theme'? {hasTheme}");

        // If a parameter is missing, add it
        if (!hasTheme)
        {
            query.Append("theme", "dark");
        }

        // Verify the addition
        Console.WriteLine($"After Append – Has 'theme'? {query.Has("theme")}");

        // Show the final URL string (search part is updated automatically)
        Console.WriteLine($"Final URL: {url}");
    }
}
