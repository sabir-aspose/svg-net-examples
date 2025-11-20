using System;
using Aspose.Svg.Net;          // Namespace that contains Content and its derived classes

class Program
{
    static void Main()
    {
        // 1. Create an HTTP‑content object from a plain string
        var content = new StringContent("Hello Aspose.SVG!");

        // 2. Serialize the content back to a string
        string serialized = content.ReadAsString();

        // 3. Use the result – here we just print it
        Console.WriteLine(serialized);
    }
}
