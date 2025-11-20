using System;
using Aspose.Svg;                 // base namespace (required by the library)
using Aspose.Svg.Builder;        // contains OneOf<T1,T2,T3>

class Program
{
    static void Main()
    {
        // 1️⃣ Create OneOf instances for each possible type
        OneOf<int, string, double> intValue   = new OneOf<int, string, double>(42);
        OneOf<int, string, double> stringValue = new OneOf<int, string, double>("hello");
        OneOf<int, string, double> doubleValue = new OneOf<int, string, double>(3.14);

        // 2️⃣ Use Match to handle the stored value safely
        Console.WriteLine(intValue.Match(
            i => $"int  : {i}",
            s => $"string: {s}",
            d => $"double: {d}"));

        Console.WriteLine(stringValue.Match(
            i => $"int  : {i}",
            s => $"string: {s}",
            d => $"double: {d}"));

        Console.WriteLine(doubleValue.Match(
            i => $"int  : {i}",
            s => $"string: {s}",
            d => $"double: {d}"));
    }
}
