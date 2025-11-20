using System;
using Aspose.Svg.Dom;          // DOMException lives in this namespace

class AbortDemo
{
    static void Main()
    {
        try
        {
            // Simulate an abort situation – create the exception yourself
            // (in real code the library would throw it for you)
            throw new DOMException("AbortError", "The SVG processing was aborted.");
        }
        catch (DOMException ex) when (ex.Code == DOMException.ABORT_ERR)
        {
            // The caught exception is specifically an abort error
            Console.WriteLine($"Caught abort error:");
            Console.WriteLine($"  Name : {ex.Name}");
            Console.WriteLine($"  Code : {ex.Code}");   // equals DOMException.ABORT_ERR
            Console.WriteLine($"  Message : {ex.Message}");
        }
    }
}
