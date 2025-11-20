using System;
using Aspose.Svg.Builder;   // OneOf<T1,T2,T3> lives in this namespace

class Program
{
    static void Main()
    {
        // Implicitly create OneOf values from three different types
        OneOf<string, int, double> value1 = "Aspose";
        OneOf<string, int, double> value2 = 2025;
        OneOf<string, int, double> value3 = 3.1415;

        // Use Match to handle the underlying type
        Console.WriteLine(Describe(value1)); // prints: Text: Aspose
        Console.WriteLine(Describe(value2)); // prints: Number: 2025
        Console.WriteLine(Describe(value3)); // prints: Real: 3.1415
    }

    // Helper that extracts the stored value using OneOf<T1,T2,T3>.Match
    static string Describe(OneOf<string, int, double> item)
    {
        return item.Match(
            str => $"Text: {str}",
            i   => $"Number: {i}",
            d   => $"Real: {d}"
        );
    }
}
