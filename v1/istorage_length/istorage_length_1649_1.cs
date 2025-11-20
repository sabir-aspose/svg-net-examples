using System;
using Aspose.Svg;
using Aspose.Svg.Drawing;   // contains Unit, Length, LengthOrAuto

class Program
{
    static void Main()
    {
        // Create a Length of 2.5 inches using the Unit helper.
        Length lengthInInches = Unit.FromInches(2.5);

        // Implicitly convert Length to LengthOrAuto (required by many SVG properties).
        LengthOrAuto lengthOrAuto = lengthInInches;   // uses LengthOrAuto.op_Implicit

        // Example: set the width of an SVG rectangle (the property name is illustrative).
        // In real code you would obtain a concrete SVG element that has a Width property of type LengthOrAuto.
        var rect = new Aspose.Svg.SvgDocument().CreateElement("rect");
        // Assuming the element exposes a Width property of type LengthOrAuto:
        // rect.Width = lengthOrAuto;   // <-- uncomment when such a property exists

        // For demonstration, just output the length value and its unit.
        Console.WriteLine($"Length value: {lengthInInches.Value}");
        Console.WriteLine($"Length unit : {lengthInInches.Unit}");
    }
}
