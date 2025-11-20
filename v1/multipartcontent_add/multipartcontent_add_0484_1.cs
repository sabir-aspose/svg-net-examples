using System;
using Aspose.Svg;                     // Namespace that contains MultipartContent, Content, ByteArrayContent

class Program
{
    static void Main()
    {
        // 1. Create a multipart container (default subtype “mixed”)
        MultipartContent multipart = new MultipartContent();

        // 2. Prepare some raw data that we want to send as a part
        byte[] data = System.Text.Encoding.UTF8.GetBytes("Hello Aspose.SVG!");
        Content part = new ByteArrayContent(data);   // a Content derived object

        // 3. Add the part to the multipart container
        multipart.Add(part);

        // 4. Show how many parts are now stored (enumerate the collection)
        int count = 0;
        foreach (Content c in multipart)
            count++;

        Console.WriteLine($"Multipart content contains {count} part(s).");
    }
}
