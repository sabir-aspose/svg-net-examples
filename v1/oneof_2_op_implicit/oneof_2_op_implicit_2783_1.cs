using System;
using Aspose.Svg.Builder;   // contains OneOf<T1,T2>

class Program
{
    static void Main()
    {
        // Implicit conversion from string (T1) to OneOf<string,int>
        OneOf<string, int> text = "Hello, OneOf!";
        // Implicit conversion from int (T2) to OneOf<string,int>
        OneOf<string, int> number = 2025;

        // The values are stored inside the OneOf instance.
        // You can retrieve them by using the constructors (explicit) or by pattern‑matching.
        Console.WriteLine($"text holds a string:  {text}");
        Console.WriteLine($"number holds an int:   {number}");
    }
}
