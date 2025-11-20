using System;
using Aspose.Svg.Builder;   // contains OneOf<T1,T2>

class Program
{
    static void Main()
    {
        // 1️⃣ Create a OneOf that holds a string (T1)
        OneOf<string, int> value1 = new OneOf<string, int>("Hello, OneOf!");

        // 2️⃣ Create a OneOf that holds an int (T2)
        OneOf<string, int> value2 = new OneOf<string, int>(42);

        // 3️⃣ Use Match to process the stored value
        string result1 = value1.Match(
            str => $"String value: {str}",
            i   => $"Int value: {i}");

        string result2 = value2.Match(
            str => $"String value: {str}",
            i   => $"Int value: {i}");

        Console.WriteLine(result1); // -> String value: Hello, OneOf!
        Console.WriteLine(result2); // -> Int value: 42
    }
}
