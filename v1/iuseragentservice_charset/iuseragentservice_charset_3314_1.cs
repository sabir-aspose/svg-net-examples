using System;
using Aspose.Svg;                 // Core SVG API
using Aspose.Svg.Services;       // IUserAgentService definition

class Program
{
    static void Main()
    {
        // 1. Load an SVG file (or create a new document)
        var doc = new SvgDocument("input.svg");

        // 2. Access the user‑agent service that the document uses
        //    (the property is called UserAgent in the SvgDocument class)
        IUserAgentService ua = doc.UserAgent;

        // 3. Set the character set that the document should be interpreted with
        ua.CharSet = "UTF-8";

        // 4. Save the document – the charset information will be honoured
        doc.Save("output.svg");

        Console.WriteLine($"CharSet set to: {ua.CharSet}");
    }
}
