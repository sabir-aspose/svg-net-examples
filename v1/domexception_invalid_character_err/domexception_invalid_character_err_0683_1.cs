using System;
using Aspose.Svg;
using Aspose.Svg.Dom;          // DOMException lives here

class Program
{
    static void Main()
    {
        try
        {
            // In a real scenario the library would throw the exception,
            // e.g. when creating an element with an illegal name:
            // var doc = new SvgDocument();
            // doc.CreateElement("invalid<name>");   // <-- would raise INVALID_CHARACTER_ERR

            // For the purpose of this demo we throw it ourselves:
            throw new DOMException(
                name: "InvalidCharacterError",
                message: "The element name contains an illegal character.");
        }
        catch (DOMException ex) when (ex.Code == DOMException.INVALID_CHARACTER_ERR)
        {
            // This block runs only for INVALID_CHARACTER_ERR
            Console.WriteLine($"Caught INVALID_CHARACTER_ERR: {ex.Message}");
        }
        catch (DOMException ex)
        {
            // Any other DOMException
            Console.WriteLine($"Other DOMException ({ex.Name}): {ex.Message}");
        }
    }
}
