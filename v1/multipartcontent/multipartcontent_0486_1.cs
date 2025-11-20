using System;
using Aspose.Svg.Net;          // Namespace that contains MultipartContent and Content

class Program
{
    static void Main()
    {
        // 1. Create an empty multipart container (default subtype is "mixed")
        MultipartContent multipart = new MultipartContent();

        // 2. Create a simple content part – here we use the base Content class.
        //    In a real scenario you would use a derived type such as StringContent,
        //    ByteArrayContent, etc. (those types are part of Aspose.SVG's HTTP model).
        Content part1 = new Content();               // placeholder content
        Content part2 = new Content();               // another placeholder

        // 3. Add the parts to the multipart container
        multipart.Add(part1);
        multipart.Add(part2);

        // 4. Iterate over the added parts (demonstrates GetEnumerator)
        Console.WriteLine("Multipart contains the following parts:");
        foreach (Content c in multipart)
        {
            Console.WriteLine($" - Part type: {c.GetType().Name}");
        }

        // 5. (Optional) Inspect the multipart headers
        Console.WriteLine($"Content-Type header: {multipart.Headers.ContentType}");
    }
}
