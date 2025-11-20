using System;
using Aspose.Svg.Net.Headers;   // ContentDispositionHeaderValue lives here

class Program
{
    static void Main()
    {
        // Create two header values with the same data
        var header1 = new ContentDispositionHeaderValue("attachment")
        {
            FileName = "image.svg",
            Name = "myImage"
        };

        var header2 = new ContentDispositionHeaderValue("attachment")
        {
            FileName = "image.svg",
            Name = "myImage"
        };

        // Compare them with Equals
        bool areEqual = header1.Equals(header2);

        Console.WriteLine($"Headers are equal: {areEqual}");
        // Output: Headers are equal: True
    }
}
