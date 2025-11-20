using System;
using Aspose.Svg;          // Namespace that contains the Url class

class Program
{
    static void Main()
    {
        // 1. Create a Url instance from a full URL that already has a fragment.
        Url url = new Url("https://example.com/docs/tutorial.html#section2");

        // 2. Read the current fragment (hash) part.
        Console.WriteLine($"Original hash: {url.Hash}");   // Output: #section2

        // 3. Change the fragment to point to a different section.
        url.Hash = "#section5";

        // 4. The Href property now reflects the updated URL.
        Console.WriteLine($"Updated URL: {url.Href}");     // Output: https://example.com/docs/tutorial.html#section5

        // 5. You can also clear the fragment by assigning an empty string.
        url.Hash = string.Empty;
        Console.WriteLine($"No hash: {url.Href}");        // Output: https://example.com/docs/tutorial.html
    }
}
