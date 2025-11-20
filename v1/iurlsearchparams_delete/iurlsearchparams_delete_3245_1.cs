using System;
using Aspose.Svg;                 // Namespace that contains Url and IUrlSearchParams

class Program
{
    static void Main()
    {
        // 1️⃣ Create a Url that already has a query string
        var url = new Url("https://example.com/page?color=red&size=large&color=blue");

        // 2️⃣ Get the IUrlSearchParams object
        IUrlSearchParams query = url.SearchParams;

        // 3️⃣ Show the original parameters
        Console.WriteLine("Before Delete:");
        Console.WriteLine($"color = {query.GetAll("color")[0]}, {query.GetAll("color")[1]}");
        Console.WriteLine($"size  = {query.Get("size")}");

        // 4️⃣ Delete all entries with the key "color"
        query.Delete("color");

        // 5️⃣ Verify that "color" has been removed
        Console.WriteLine("\nAfter Delete:");
        Console.WriteLine($"Has \"color\"? {query.Has("color")}");
        Console.WriteLine($"size = {query.Get("size")}");

        // 6️⃣ (Optional) Append a new parameter to prove the object is still usable
        query.Append("theme", "dark");
        Console.WriteLine($"\nNew parameter added: theme = {query.Get("theme")}");
    }
}
