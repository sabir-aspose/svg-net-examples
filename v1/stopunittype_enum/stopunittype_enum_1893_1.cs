using System;
using Aspose.Svg;
using Aspose.Svg.Builder;   // contains StopUnitType

class Program
{
    static void Main()
    {
        // Choose how the offset will be written.
        // Here we want a 30 % offset for the first colour stop.
        StopUnitType offsetUnit = StopUnitType.Percentage;

        // The numeric value that goes with the chosen unit.
        double offsetValue = 30;   // interpreted as 30% because of offsetUnit

        // In a real gradient builder you would pass these two values to the
        // method that creates a colour stop, e.g.:
        // gradientBuilder.AddStop(offsetValue, offsetUnit, "#FF0000");
        // (The actual builder method name is not shown in the documentation.)

        Console.WriteLine($"Offset = {offsetValue}{(offsetUnit == StopUnitType.Percentage ? "%" : "")}");
    }
}
