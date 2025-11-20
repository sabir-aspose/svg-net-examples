using System;
using Aspose.Svg;               // Core Aspose.SVG namespace
using Aspose.Svg.Net;          // Contains Content and derived classes

class Program
{
    static void Main()
    {
        // 1️⃣  SVG markup we want to treat as HTTP‑like content
        string svg = @"<svg xmlns='http://www.w3.org/2000/svg' width='100' height='100'>
                         <circle cx='50' cy='50' r='40' fill='green' />
                       </svg>";

        // 2️⃣  Create a concrete Content object – StringContent derives from Content
        Content content = new StringContent(svg);

        // 3️⃣  Use the base‑class API to obtain the payload as a string
        string payload = content.ReadAsString();

        // 4️⃣  Output the result
        Console.WriteLine("Serialized SVG content:");
        Console.WriteLine(payload);
    }
}
