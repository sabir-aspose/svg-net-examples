using System;
using Aspose.Svg;               // Aspose.Svg.Net namespace

class Program
{
    static void Main()
    {
        // Create a request message (the class exists in the API)
        var request = new RequestMessage();

        // Tell the request to use the HTTP GET method
        request.Method = HttpMethod.Get;

        // Show that the method has been set
        Console.WriteLine("Request method is: " + request.Method);
        // If you need to compare it:
        bool isGet = request.Method.Equals(HttpMethod.Get);
        Console.WriteLine("Is GET? " + isGet);
    }
}
