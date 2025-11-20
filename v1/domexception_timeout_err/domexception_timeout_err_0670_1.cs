using System;
using Aspose.Svg.Dom;      // DOMException
using Aspose.Svg.Net;      // RequestMessage (shows where a timeout can originate)

class Program
{
    static void Main()
    {
        try
        {
            // Create a request and force an extremely short timeout.
            var request = new RequestMessage();
            request.Timeout = TimeSpan.FromMilliseconds(1);   // 1 ms → will timeout

            // In a real scenario you would now send the request, e.g.
            // var response = request.Send(...);
            // For this demo we simulate the timeout by throwing the exception ourselves.
            throw new DOMException("TimeoutError", "The operation timed out.");
        }
        catch (DOMException ex) when (ex.Code == DOMException.TIMEOUT_ERR)
        {
            Console.WriteLine($"Caught a timeout DOMException: {ex.Message}");
        }
    }
}
