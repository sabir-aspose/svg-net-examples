using System;
using Aspose.Svg.Net.Headers;   // ContentDispositionHeaderValue lives here

class Program
{
    static void Main()
    {
        // 1. Create a Content‑Disposition header for a downloadable SVG file
        var disposition = new ContentDispositionHeaderValue("attachment");

        // 2. Set the disposition type, file name and part name
        disposition.DispositionType = "attachment";   // optional – already set by ctor
        disposition.FileName = "sample.svg";
        disposition.Name = "svgFile";

        // 3. Show the resulting header string
        Console.WriteLine("Header value:");
        Console.WriteLine(disposition.ToString());

        // 4. (Optional) enumerate any parameters – none are added by default
        foreach (var param in disposition.Parameters)
        {
            Console.WriteLine($"{param.Name} = {param.Value}");
        }
    }
}
