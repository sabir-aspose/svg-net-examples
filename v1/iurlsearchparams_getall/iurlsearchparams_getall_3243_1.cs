using System;
using System.Collections.Generic;
using Aspose.Svg;          // Namespace that contains Url and IUrlSearchParams

class Program
{
    static void Main()
    {
        // 1. Create a Url object with a query string that has duplicate keys
        var url = new Url("https://example.com/page?tag=svg&tag=vector&lang=en");

        // 2. Get the IUrlSearchParams associated with the Url
        IUrlSearchParams searchParams = url.SearchParams;

        // 3. Retrieve **all** values for the key "tag"
        IList<string> tagValues = searchParams.GetAll("tag");

        // 4. Print the results
        Console.WriteLine("Values for 'tag':");
        foreach (string v in tagValues)
        {
            Console.WriteLine($" - {v}");
        }

        // 5. Check a key that does not exist – the list will be empty
        IList<string> missing = searchParams.GetAll("missing");
        Console.WriteLine($"Count for 'missing': {missing.Count}");
    }
}
