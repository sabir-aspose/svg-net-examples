using System;
using System.Text;
using Aspose.Svg.Net;          // StringContent lives here

class Program
{
    static void Main()
    {
        // 1️⃣ SVG markup stored in a string
        string svg = @"<svg width='100' height='100'>
                         <circle cx='50' cy='50' r='40' fill='orange' />
                       </svg>";

        // 2️⃣ Wrap the string in a StringContent object
        //    (you can also specify an encoding or media‑type if needed)
        var content = new StringContent(svg, Encoding.UTF8, "image/svg+xml");

        // 3️⃣ Read the content back as a string
        string serialized = content.ReadAsString();

        // 4️⃣ Show the result
        Console.WriteLine("Serialized StringContent:");
        Console.WriteLine(serialized);
    }
}
