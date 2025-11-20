using System;
using System.Collections.Generic;
using Aspose.Svg;          // Aspose.Svg namespace

class Program
{
    static void Main()
    {
        // Create a few Url objects
        Url url1 = new Url("https://example.com/page1");
        Url url2 = new Url("https://example.com/page2");
        Url url3 = new Url("https://example.com/page1"); // same text as url1

        // Show the hash codes
        Console.WriteLine($"url1 hash: {url1.GetHashCode()}");
        Console.WriteLine($"url2 hash: {url2.GetHashCode()}");
        Console.WriteLine($"url3 hash: {url3.GetHashCode()}");

        // Use Url as a key in a Dictionary
        var urlDictionary = new Dictionary<Url, string>();
        urlDictionary[url1] = "First page";
        urlDictionary[url2] = "Second page";

        // Because url3 is equal to url1, it retrieves the same entry
        Console.WriteLine($"Lookup url3: {urlDictionary[url3]}");
    }
}
