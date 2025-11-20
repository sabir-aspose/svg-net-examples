using System;
using Aspose.Svg;          // Namespace that contains HttpMethod

class Program
{
    static void Main()
    {
        // Built‑in GET method supplied by Aspose.SVG
        HttpMethod builtInGet = HttpMethod.Get;

        // Create a HttpMethod from a string (explicit conversion)
        HttpMethod customGet = (HttpMethod)"GET";

        // Compare the two instances with the == operator (op_Equality)
        bool areEqual = builtInGet == customGet;

        Console.WriteLine($"builtInGet == customGet ? {areEqual}");
        // Output: builtInGet == customGet ? True
    }
}
