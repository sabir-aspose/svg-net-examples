using System;
using System.Collections.Generic;
using Aspose.Svg;
using Aspose.Svg.Dom.Events;

class Program
{
    static void Main()
    {
        try
        {
            // Force an exception – e.g. loading a non‑existent SVG file
            var doc = new Aspose.Svg.SvgDocument("nonexistent.svg");
        }
        catch (Exception ex)
        {
            // Create an ErrorEvent from the caught exception
            ErrorEvent errEvent = new ErrorEvent(ex);

            // The line number where the error occurred (0 if unknown)
            uint line = errEvent.LineNo;

            // Additional information that is always available
            string message   = errEvent.Message;   // error message
            string fileName  = errEvent.FileName;  // file that caused the error (if any)

            Console.WriteLine($"Error: {message}");
            Console.WriteLine($"File : {fileName}");
            Console.WriteLine($"Line : {line}");
        }
    }
}
