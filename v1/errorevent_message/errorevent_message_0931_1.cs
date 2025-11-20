using System;
using Aspose.Svg;
using Aspose.Svg.Dom.Events;

class Program
{
    static void Main()
    {
        try
        {
            // Attempt to load an invalid SVG file – this will throw.
            var doc = new SvgDocument("non‑existent‑file.svg");
        }
        catch (Exception ex)
        {
            // Wrap the caught exception in an ErrorEvent.
            ErrorEvent errEvent = new ErrorEvent(ex);

            // The Message property now holds the exception message.
            Console.WriteLine("ErrorEvent.Message: " + errEvent.Message);
        }
    }
}
