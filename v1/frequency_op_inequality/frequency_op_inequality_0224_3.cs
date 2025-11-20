using System;
using Aspose.Svg;
using Aspose.Svg.Drawing;   // Frequency lives in this namespace

class Program
{
    static void Main()
    {
        // Create two Frequency objects.
        // (The actual constructors / factory methods depend on your version of Aspose.SVG.
        //  Replace the placeholders with the appropriate way to obtain Frequency values.)
        Frequency freq1 = new Frequency(50, FrequencyUnit.Hertz);   // example
        Frequency freq2 = new Frequency(100, FrequencyUnit.Hertz);  // example

        // Use the != operator (calls Frequency.op_Inequality internally)
        bool areDifferent = freq1 != freq2;

        Console.WriteLine($"freq1 != freq2 ? {areDifferent}");
        // Output: freq1 != freq2 ? True
    }
}
