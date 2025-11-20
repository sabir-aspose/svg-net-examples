using System;
using Aspose.Svg;
using Aspose.Svg.Dom.Events;

class Program
{
    static void Main()
    {
        try
        {
            // Attempt to load an SVG that does not exist – this will throw.
            var doc = new Aspose.Svg.SvgDocument("nonexistent.svg");
        }
        catch (Exception ex)
        {
            // Wrap the caught exception into an ErrorEvent.
            ErrorEvent errEvent = new ErrorEvent(ex);

            // The FileName property tells where the error originated.
            // In this simple case it will be an empty string because no script URL is known.
            Console.WriteLine($"Error message : {errEvent.Message}");
            Console.WriteLine($"File name     : \"{errEvent.FileName}\"");
            Console.WriteLine($"Line number   : {errEvent.LineNo}");
            Console.WriteLine($"Column number : {errEvent.ColNo}");
        }
    }
}
