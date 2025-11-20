using System;
using Aspose.Svg;          // Aspose.SVG namespace

class Program
{
    static void Main()
    {
        // A URL that already contains a query string.
        // (The Url class can be created from a string – this is the usual way.)
        var url = new Url("https://example.com?color=red&size=large&color=blue");

        // Get the mutable collection of query‑string parameters.
        IUrlSearchParams query = url.SearchParams;

        // Show the original values for the key "color".
        Console.WriteLine("Before Set:");
        foreach (var v in query.GetAll("color"))
            Console.WriteLine($"  color = {v}");   // red, blue

        // Replace the first "color" value with "green" and delete the rest.
        query.Set("color", "green");

        // After Set there is only one "color" entry.
        Console.WriteLine("\nAfter Set:");
        Console.WriteLine($"  Get(\"color\")   = {query.Get("color")}");   // green
        Console.WriteLine($"  Has(\"color\")   = {query.Has("color")}");   // True
        Console.WriteLine("  GetAll(\"color\") = " + string.Join(", ", query.GetAll("color"))); // green
    }
}
