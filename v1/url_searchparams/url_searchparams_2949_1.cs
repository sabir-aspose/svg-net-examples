using System;
using Aspose.Svg;               // Namespace that contains Url and IUrlSearchParams

class Program
{
    static void Main()
    {
        // 1️⃣ Create a Url instance from a string that already has a query part
        Url url = new Url("https://example.com/page?lang=en&mode=edit");

        // 2️⃣ Get the IUrlSearchParams object
        IUrlSearchParams query = url.SearchParams;

        // 3️⃣ Read existing parameters
        Console.WriteLine("lang = " + query.Get("lang"));   // en
        Console.WriteLine("mode = " + query.Get("mode"));   // edit

        // 4️⃣ Add a new parameter
        query.Append("theme", "dark");

        // 5️⃣ Change an existing parameter (replaces the first occurrence and removes duplicates)
        query.Set("mode", "view");

        // 6️⃣ Check for a parameter
        if (query.Has("debug"))
            query.Delete("debug");   // remove it if present

        // 7️⃣ Sort parameters alphabetically by name (optional)
        query.Sort();

        // 8️⃣ Build the final URL string (the Search property reflects the query part)
        Console.WriteLine("Full URL: " + url.Protocol + "://" + url.Host + url.Pathname + url.Search);
        // Example output: https://example.com/page?lang=en&mode=view&theme=dark
    }
}
