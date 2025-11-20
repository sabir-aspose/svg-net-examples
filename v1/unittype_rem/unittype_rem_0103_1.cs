using System;
using Aspose.Svg.Drawing;   // contains UnitType and Unit

class Program
{
    static void Main()
    {
        // 1. Get the predefined "rem" unit type
        UnitType remUnit = UnitType.Rem;

        // 2. Show its textual form – thanks to the implicit string conversion
        Console.WriteLine($"UnitType.Rem = \"{remUnit}\"");   // prints: rem

        // 3. Example of using it in a comparison (pretend we have a Unit instance)
        //    Here we create a dummy Unit just to illustrate the property.
        //    In real code you would obtain a Unit from an SVG attribute, e.g. element.FontSize.
        Unit dummy = Unit.FromCentimeters(1);   // any Unit instance
        bool isRem = dummy.UnitType == UnitType.Rem;

        Console.WriteLine($"Is the dummy unit expressed in rem? {isRem}");
    }
}
