using System;
using Aspose.Svg.Net.Headers;   // Header classes
using Aspose.Svg;               // Core Aspose.SVG namespace (if needed)

class Program
{
    static void Main()
    {
        // Create a header with an initial disposition type
        var disposition = new ContentDispositionHeaderValue("attachment");

        // Change the disposition type – e.g., make the content inline
        disposition.DispositionType = "inline";

        // Optionally set a file name that will be suggested to the client
        disposition.FileName = "sample.svg";

        // Show the resulting header value
        Console.WriteLine(disposition.ToString());
        // Output: inline; filename=sample.svg
    }
}
