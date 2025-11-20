using System;
using Aspose.Svg.Net.Headers;   // namespace that contains ContentDispositionHeaderValue

class Program
{
    static void Main()
    {
        // Create a Content‑Disposition header for an attachment
        var disposition = new ContentDispositionHeaderValue("attachment");

        // Set the name of the body part (e.g., the form field name)
        disposition.Name = "profileImage";

        // Optionally set a file name that will be suggested to the client
        disposition.FileName = "avatar.png";

        // Show the full header string
        Console.WriteLine(disposition.ToString());
        // Output: attachment; name=profileImage; filename=avatar.png
    }
}
