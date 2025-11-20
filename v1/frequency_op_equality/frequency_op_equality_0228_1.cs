using System;
using Aspose.Svg.Drawing;   // Frequency lives in this namespace

class Program
{
    static void Main()
    {
        // Create two Frequency objects – replace the constructor arguments
        // with the appropriate values for your scenario.
        Frequency freqA = new Frequency(10, "Hz");
        Frequency freqB = new Frequency(10, "Hz");
        Frequency freqC = new Frequency(5, "Hz");

        // Equality check – uses Frequency.op_Equality internally
        bool areEqualAB = freqA == freqB;   // true
        bool areEqualAC = freqA == freqC;   // false

        Console.WriteLine($"freqA == freqB : {areEqualAB}");
        Console.WriteLine($"freqA == freqC : {areEqualAC}");
    }
}
