using System;
using Aspose.Svg.Net.Headers;   // namespace that contains ContentDispositionHeaderValue

class Program
{
    static void Main()
    {
        // Create a Content‑Disposition header for an attachment
        var disposition = new ContentDispositionHeaderValue("attachment");

        // Optional: set additional fields
        disposition.FileName = "logo.svg";
        disposition.Name     = "logo";

        // Get the header as a string
        string headerValue = disposition.ToString();

        // Show the result
        Console.WriteLine("Content‑Disposition: " + headerValue);
    }
}
