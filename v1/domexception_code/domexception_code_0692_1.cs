using System;
using Aspose.Svg;               // Core namespace
using Aspose.Svg.Dom;           // Contains DOMException

class Program
{
    static void Main()
    {
        try
        {
            // Simulate an error that would normally be thrown by the SVG API.
            // Here we create the exception ourselves for demonstration.
            throw new DOMException("NotFoundError", "The requested node does not exist.");
        }
        catch (DOMException ex)
        {
            // Historic numeric code – 0 because the name does not map to a constant.
            ushort code = ex.Code;

            // Human‑readable name and message.
            string name    = ex.Name;
            string message = ex.Message;

            Console.WriteLine($"DOMException caught:");
            Console.WriteLine($"  Code   = {code}");
            Console.WriteLine($"  Name   = {name}");
            Console.WriteLine($"  Message= {message}");
        }
    }
}
