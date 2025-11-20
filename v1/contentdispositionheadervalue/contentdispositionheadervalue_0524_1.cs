using System;
using Aspose.Svg.Net.Headers;   // namespace that contains ContentDispositionHeaderValue

class Program
{
    static void Main()
    {
        // Create a Content‑Disposition header for a file download
        var disposition = new ContentDispositionHeaderValue("attachment")
        {
            // The type of disposition (attachment = force download)
            DispositionType = "attachment",
            // Suggested file name for the client
            FileName = "sample.svg",
            // Optional name for a multipart body part
            Name = "mySvg"
        };

        // Add an extra parameter (e.g., creation date)
        disposition.Parameters.Add(
            new NameValueHeaderValue("creation-date", DateTime.UtcNow.ToString("R")));

        // The header string that can be sent in an HTTP response
        Console.WriteLine(disposition.ToString());
        // Output example:
        // attachment; filename=sample.svg; name=mySvg; creation-date=Tue, 12 Oct 2025 08:15:30 GMT
    }
}
