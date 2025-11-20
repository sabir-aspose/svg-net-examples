using System;
using Aspose.Svg;               // required by the task
using Aspose.Svg.Builder;       // where OneOf<T1,T2,T3> lives

class Program
{
    static void Main()
    {
        // OneOf can be created directly or via the implicit operators.
        OneOf<string, int, bool> value = "Hello, world!";

        // Use Match to process the stored value according to its real type.
        string description = value.Match(
            s => $"It is a string: \"{s}\"",
            i => $"It is an integer: {i}",
            b => $"It is a boolean: {b}"
        );

        Console.WriteLine(description);   // Output: It is a string: "Hello, world!"
    }
}
