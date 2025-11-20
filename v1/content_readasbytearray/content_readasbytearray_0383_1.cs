using System;
using Aspose.Svg.Net;          // Aspose.SVG namespace

class Program
{
    static void Main()
    {
        // 1. Create some textual SVG data (any string works)
        string svgXml = "<svg xmlns='http://www.w3.org/2000/svg' width='100' height='100'></svg>";

        // 2. Wrap the string in a StringContent object (inherits from Content)
        Content content = new StringContent(svgXml);

        // 3. Serialize the content to a byte array
        byte[] bytes = content.ReadAsByteArray();

        // 4. Show the result – length and first few bytes as hex
        Console.WriteLine($"Byte array length: {bytes.Length}");
        Console.WriteLine("First 8 bytes: " + BitConverter.ToString(bytes, 0, Math.Min(8, bytes.Length)));
    }
}
