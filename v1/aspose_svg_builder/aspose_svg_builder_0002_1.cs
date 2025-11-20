using System;
using Aspose.Svg;
using Aspose.Svg.Builder;   // <-- builder namespace

class Program
{
    static void Main()
    {
        // 1. Create a TransformBuilder (default constructor)
        var transformBuilder = new TransformBuilder();

        // 2. Build the transform attribute string.
        //    With only the default constructor the result is an empty string,
        //    but the pattern is the same when you later add matrix/rotate/etc.
        string transformAttr = transformBuilder.Build();

        // 3. Show the result (or you could assign it to an SVG element later)
        Console.WriteLine($"Transform attribute: \"{transformAttr}\"");
    }
}
