using System;
using Aspose.Svg.Net.Headers;   // contains ContentDispositionHeaderValue

class Program
{
    static void Main()
    {
        // Create a Content‑Disposition header for an attachment
        var disposition = new ContentDispositionHeaderValue("attachment");

        // Set the filename that the receiver should use
        disposition.FileName = "logo.svg";

        // Optional: display the full header value
        Console.WriteLine(disposition.ToString());
        // Output: attachment; filename=logo.svg
    }
}
