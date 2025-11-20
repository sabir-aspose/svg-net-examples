using System;
using Aspose.Svg.Builder;   // OneOf<T1,T2> lives in Aspose.Svg.Builder

class Program
{
    static void Main()
    {
        // Create a OneOf that holds an int
        OneOf<int, string> number = new OneOf<int, string>(42);

        // Create a OneOf that holds a string
        OneOf<int, string> text = new OneOf<int, string>("Hello");

        // Use Match to process the value safely
        string result1 = number.Match(
            i => $"It is an integer: {i}",
            s => $"It is a string: {s}"
        );

        string result2 = text.Match(
            i => $"It is an integer: {i}",
            s => $"It is a string: {s}"
        );

        Console.WriteLine(result1); // Output: It is an integer: 42
        Console.WriteLine(result2); // Output: It is a string: Hello
    }
}
