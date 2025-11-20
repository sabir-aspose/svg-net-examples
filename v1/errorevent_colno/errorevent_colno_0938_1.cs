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
            // Simulate a script error – divide by zero
            int x = 0;
            int y = 10 / x;
        }
        catch (Exception ex)
        {
            // Create an ErrorEvent from the caught exception
            ErrorEvent errEvent = new ErrorEvent(ex);

            // The column number where the error was detected (default = 0)
            uint column = errEvent.ColNo;

            Console.WriteLine($"Error type : {errEvent.GetType().Name}");
            Console.WriteLine($"Column number of the error: {column}");
            Console.WriteLine($"Original exception message: {ex.Message}");
        }
    }
}
