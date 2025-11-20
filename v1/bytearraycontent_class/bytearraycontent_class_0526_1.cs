using System;
using System.Text;
using Aspose.Svg;          // general Aspose.SVG namespace
using Aspose.Svg.Net;     // ByteArrayContent lives here

class Program
{
    static void Main()
    {
        // 1. Prepare some raw bytes (e.g., UTF‑8 text)
        byte[] rawData = Encoding.UTF8.GetBytes("Hello from ByteArrayContent!");

        // 2. Create the ByteArrayContent instance
        ByteArrayContent content = new ByteArrayContent(rawData);

        // 3. Read the content back as a string
        string text = content.ReadAsString();

        // 4. Show the result
        Console.WriteLine(text);   // → Hello from ByteArrayContent!

        // (optional) Access a header – e.g., Content-Type if set
        // Console.WriteLine(content.Headers.ContentType);
        
        // 5. Clean up
        content.Dispose();
    }
}
