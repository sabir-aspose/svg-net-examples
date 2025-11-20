using System;
using Aspose.Svg;          // Aspose.SVG namespace
using Aspose.Svg.Dom;      // for Url class

class Program
{
    static void Main()
    {
        // Create a URL – the query part is initially empty
        var url = new Url("https://example.com/page");

        // Get the IUrlSearchParams object that manipulates the query string
        IUrlSearchParams query = url.SearchParams;

        // Append several parameters
        query.Append("lang", "en");
        query.Append("page", "5");
        query.Append("lang", "fr");   // same name, new value is added

        // The Url.Search property now reflects the built query string
        Console.WriteLine(url.Search);   // output: "?lang=en&page=5&lang=fr"

        // You can read a single value (first occurrence) …
        Console.WriteLine(query.Get("lang"));   // output: "en"

        // …or check for existence
        Console.WriteLine(query.Has("page"));   // output: True
    }
}
