using System;
using Aspose.Svg;               // namespace that contains OneOf<T1,T2,T3>

namespace OneOfDemo
{
    class Program
    {
        // A helper that returns a OneOf<string,int,DateTime>
        static OneOf<string, int, DateTime> GetValue(bool flag)
        {
            if (flag)          return "hello";          // T1
            if (DateTime.Now.Second % 2 == 0) return 42; // T2
            return DateTime.UtcNow;                     // T3
        }

        static void Main()
        {
            // Implicit conversion works – no explicit constructor call needed
            OneOf<string, int, DateTime> value = GetValue(flag: true);

            // Use Match to handle the three possible types
            string result = value.Match(
                str => $"String:  \"{str}\"",
                i   => $"Integer: {i}",
                dt  => $"DateTime: {dt:O}"
            );

            Console.WriteLine(result);
        }
    }
}
