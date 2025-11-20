using System;
using Aspose.Svg.Drawing;   // Time lives in this namespace

class Program
{
    static void Main()
    {
        // Create two Time objects – replace the constructor arguments
        // with the appropriate values for your scenario.
        Time t1 = new Time(/* e.g. 5, TimeUnit.Second */);
        Time t2 = new Time(/* e.g. 5, TimeUnit.Second */);

        // Use the == operator (calls Time.op_Equality internally)
        bool areEqual = t1 == t2;

        Console.WriteLine($"t1 == t2 ? {areEqual}");
    }
}
