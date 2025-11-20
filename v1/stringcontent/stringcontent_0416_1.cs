using System;
using System.Text;
using Aspose.Svg.Net;          // Aspose.SVG namespace

class Program
{
    static void Main()
    {
        // 1️⃣ Some SVG markup that we want to treat as HTTP content
        string svgMarkup = "<svg xmlns='http://www.w3.org/2000/svg' width='100' height='100'></svg>";

        // 2️⃣ Wrap the string in a StringContent object.
        //    Encoding.UTF8 and a media type are optional but shown for completeness.
        var content = new StringContent(svgMarkup, Encoding.UTF8, "image/svg+xml");

        // 3️⃣ Serialize the content back to a string.
        string serialized = content.ReadAsString();

        // 4️⃣ Output the result.
        Console.WriteLine("Serialized StringContent:");
        Console.WriteLine(serialized);
    }
}
