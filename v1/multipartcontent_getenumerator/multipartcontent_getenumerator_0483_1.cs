using System;
using System.Collections.Generic;
using Aspose.Svg.Net;          // Namespace that contains MultipartContent and Content

class Program
{
    static void Main()
    {
        // 1. Create a multipart container.
        var multipart = new MultipartContent();

        // 2. Add some content objects.
        //    (In a real scenario you would add concrete Content‑derived objects,
        //     e.g. new StringContent("text"), but the API only requires a Content instance.)
        // multipart.Add(new StringContent("first part"));
        // multipart.Add(new StringContent("second part"));
        // For this demo we simply leave the collection empty – the focus is on GetEnumerator.

        // 3. Obtain the enumerator explicitly.
        IEnumerator<Content> enumerator = multipart.GetEnumerator();

        // 4. Walk through the collection.
        while (enumerator.MoveNext())
        {
            Content item = enumerator.Current;
            Console.WriteLine($"Found content of type: {item.GetType().Name}");
        }

        // 5. (Optional) The same can be written with foreach, which calls GetEnumerator() internally:
        // foreach (Content item in multipart)
        //     Console.WriteLine(item.GetType().Name);
    }
}
