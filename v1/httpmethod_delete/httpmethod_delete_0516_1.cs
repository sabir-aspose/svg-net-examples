using System;
using Aspose.Svg.Net;          // Namespace that contains HttpMethod

class Program
{
    static void Main()
    {
        // Obtain the predefined DELETE HttpMethod instance
        HttpMethod deleteMethod = HttpMethod.Delete;

        // Show its string representation (the underlying method name)
        Console.WriteLine($"HttpMethod being used: {deleteMethod}");
        // Output: HttpMethod being used: DELETE
    }
}
