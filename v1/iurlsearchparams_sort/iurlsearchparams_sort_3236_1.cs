using System;
using Aspose.Svg;                 // Aspose.Svg namespace

class Program
{
    static void Main()
    {
        // 1. Create a URL that already contains an unsorted query string
        var url = new Url("https://example.com?b=2&a=1&c=3");

        // 2. Get the IUrlSearchParams object associated with the URL
        IUrlSearchParams query = url.SearchParams;

        // 3. Append an extra parameter (unsorted on purpose)
        query.Append("d", "4");

        // 4. Show the order before sorting
        Console.WriteLine("Before Sort:");
        foreach (var name in new[] { "a", "b", "c", "d" })
            Console.WriteLine($"{name} = {query.Get(name)}");

        // 5. Sort the parameters by their names
        query.Sort();

        // 6. Show the order after sorting
        Console.WriteLine("\nAfter Sort:");
        // The IUrlSearchParams implements IEnumerable<string[]>,
        // each entry is a string[2] where [0] = name, [1] = value.
        foreach (var pair in query)
            Console.WriteLine($"{pair[0]} = {pair[1]}");
    }
}
