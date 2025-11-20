using System;
using Aspose.Svg;          // Aspose.SVG namespace

class Program
{
    static void Main()
    {
        try
        {
            // Simulate a condition that the library cannot handle
            bool somethingWentWrong = true;

            if (somethingWentWrong)
                // Throw a generic Aspose.SVG PlatformException
                throw new PlatformException("An unexpected SVG processing error occurred.");
        }
        catch (PlatformException ex)   // Catches PlatformException and any derived type
        {
            Console.WriteLine("PlatformException caught:");
            Console.WriteLine($"Message : {ex.Message}");
            // You could also inspect ex.InnerException, ex.StackTrace, etc.
        }
    }
}
