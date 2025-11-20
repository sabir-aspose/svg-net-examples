using System;
using Aspose.Svg.Drawing;          // Namespace that contains Frequency

class Program
{
    static void Main()
    {
        // In a real scenario the Frequency objects would come from an SVG
        // (e.g., from a style attribute or a parsed value). Here we just
        // assume they have been created elsewhere.
        Frequency freqA = GetFrequency("500Hz");   // placeholder
        Frequency freqB = GetFrequency("1kHz");    // placeholder

        // Use the <= operator – this calls Frequency.op_LessThanOrEqual
        bool isLessOrEqual = freqA <= freqB;

        Console.WriteLine($"Is {freqA} <= {freqB}? {isLessOrEqual}");
    }

    // Dummy helper to illustrate creation – replace with actual API you use.
    static Frequency GetFrequency(string valueWithUnit)
    {
        // Aspose.SVG provides parsing utilities; the exact method name may vary.
        // For the purpose of this example we just return a Frequency instance.
        // e.g., return Frequency.Parse(valueWithUnit);
        throw new NotImplementedException("Replace with real Frequency creation.");
    }
}
