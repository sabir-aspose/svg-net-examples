using System;
using Aspose.Svg;                 // Aspose.SVG namespace

class Program
{
    static void Main()
    {
        // Create a URL that contains a query string
        var url = new Url("https://example.com/page?lang=en&theme=dark&lang=fr");

        // Get the IUrlSearchParams object associated with the URL
        IUrlSearchParams query = url.SearchParams;

        // Retrieve the first value for the key "lang"
        string firstLang = query.Get("lang");   // → "en"

        // Retrieve a value that does not exist – returns null
        string missing = query.Get("missing"); // → null

        Console.WriteLine($"First 'lang' value : {firstLang}");
        Console.WriteLine($"Missing key result: {(missing ?? "null")}");
    }
}
