using System;
using Aspose.Svg;
using Aspose.Svg.Dom.Events;

class Program
{
    static void Main()
    {
        // Simulate an error that will be wrapped in an ErrorEvent
        Exception simulatedEx = new InvalidOperationException("Something went wrong while processing SVG.");

        // Create the ErrorEvent using the constructor that accepts an Exception
        ErrorEvent errEvent = new ErrorEvent(simulatedEx);

        // Access the Error property – it returns the original exception object
        object errorObj = errEvent.Error;

        // Safely cast back to Exception to read details
        if (errorObj is Exception ex)
        {
            Console.WriteLine($"Error type : {ex.GetType().Name}");
            Console.WriteLine($"Message    : {ex.Message}");
        }
        else
        {
            Console.WriteLine("No error information available.");
        }
    }
}
