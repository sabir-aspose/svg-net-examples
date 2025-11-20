using System;
using Aspose.Svg;               // Core Aspose.SVG namespace
using Aspose.Svg.Dom;           // Contains DOMException

class Program
{
    static void Main()
    {
        try
        {
            // Attempt to load an SVG from a location that is considered insecure.
            // (In a real scenario this could be a file on a network share that the
            //  process has no permission to read, or a URL blocked by the security policy.)
            var document = new Aspose.Svg.SvgDocument("file://C:/restricted/secret.svg");
            // Further processing … (omitted)
        }
        catch (DOMException ex)               // Aspose.SVG throws DOMException on DOM errors
        {
            // Check whether the error is a security error
            if (ex.Code == DOMException.SECURITY_ERR)
            {
                Console.WriteLine("Security error: the operation is not allowed.");
                Console.WriteLine($"Message: {ex.Message}");
                Console.WriteLine($"Name   : {ex.Name}");
            }
            else
            {
                // Other DOM errors
                Console.WriteLine($"DOM error (code {ex.Code}): {ex.Message}");
            }
        }
    }
}
