using System;
using Aspose.Svg.Drawing;          // Unit, UnitType, Frequency

class Program
{
    static void Main()
    {
        // Create a Frequency value of 440 Hz (standard musical pitch)
        Frequency f = Unit.FromHertz(440.0);

        // Show the numeric value and its unit type
        Console.WriteLine($"Value : {f.GetValue()}");
        Console.WriteLine($"Unit  : {f.UnitType == UnitType.Hz ? "Hz" : "Other"}");

        // Convert the same value to kilohertz – the Frequency object
        // can return the value in any supported UnitType
        double kHz = f.GetValue(UnitType.KHz);
        Console.WriteLine($"Value in kHz : {kHz} kHz");
    }
}
