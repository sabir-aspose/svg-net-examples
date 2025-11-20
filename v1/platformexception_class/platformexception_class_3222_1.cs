using System;
using Aspose.Svg;               // contains PlatformException and derived types
using Aspose.Svg.Dom;           // optional – shows a derived exception

class Program
{
    static void Main()
    {
        try
        {
            // Simulate an Aspose.SVG operation that fails.
            // In real code this could be something like:
            //   var doc = new SvgDocument("invalid.svg");
            //   doc.Render(...);
            throw new DOMException("ParsingError", "The SVG content is malformed.");
        }
        catch (PlatformException ex)               // catches any Aspose.SVG error
        {
            // Wrap the original exception with a clearer, higher‑level message.
            var wrapped = new PlatformException(
                "Failed to process the SVG document.", ex);

            Console.WriteLine("Error: " + wrapped.Message);
            Console.WriteLine("Inner error: " + wrapped.InnerException?.Message);
            Console.WriteLine("Stack trace:");
            Console.WriteLine(wrapped.StackTrace);
        }
    }
}
