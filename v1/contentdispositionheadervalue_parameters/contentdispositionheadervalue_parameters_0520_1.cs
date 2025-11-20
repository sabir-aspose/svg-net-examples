using System;
using System.Collections.Generic;
using Aspose.Svg;
using Aspose.Svg.Net.Headers;   // contains ContentDispositionHeaderValue & NameValueHeaderValue

class Program
{
    static void Main()
    {
        // Create a disposition of type "attachment"
        var disposition = new ContentDispositionHeaderValue("attachment");

        // Add parameters (name‑value pairs) to the disposition
        disposition.Parameters.Add(new NameValueHeaderValue("filename", "example.svg"));
        disposition.Parameters.Add(new NameValueHeaderValue("creation-date", "Tue, 12 Oct 2025 10:00:00 GMT"));

        // Show the full header string
        Console.WriteLine(disposition.ToString());
        // Output:
        // attachment; filename=example.svg; creation-date=Tue, 12 Oct 2025 10:00:00 GMT
    }
}
