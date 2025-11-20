using System;
using System.Text;
using Aspose.Svg.Net;          // namespace that contains ByteArrayContent

class Program
{
    static void Main()
    {
        // 1. Prepare some data – here a simple UTF‑8 string.
        string original = "Hello Aspose.SVG!";
        byte[] data = Encoding.UTF8.GetBytes(original);

        // 2. Create ByteArrayContent from the byte array.
        using (ByteArrayContent content = new ByteArrayContent(data))
        {
            // 3. Read the content back as a string.
            string roundTrip = content.ReadAsString();

            // 4. Show the result.
            Console.WriteLine($"Original : {original}");
            Console.WriteLine($"Round‑trip: {roundTrip}");
        }
    }
}
