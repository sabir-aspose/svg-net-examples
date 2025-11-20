using System;
using Aspose.Svg.Net.Headers;   // Namespace that contains NameValueHeaderValue

class Program
{
    static void Main()
    {
        // Create a header value – for example a generic custom header
        var header = new NameValueHeaderValue
        {
            Name  = "X-My-Header",
            Value = "DemoValue"
        };

        // Get the string representation
        string headerText = header.ToString();

        // Show the result
        Console.WriteLine("Header as string: " + headerText);
    }
}
