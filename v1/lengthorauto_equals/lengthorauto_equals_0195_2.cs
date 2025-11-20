using System;
using Aspose.Svg.Drawing;   // contains Length, LengthOrAuto, Unit

class Program
{
    static void Main()
    {
        // 1. Create a Length of 2 inches
        Length twoInches = Unit.FromInches(2.0);

        // 2. Wrap that Length in a LengthOrAuto (state = length)
        LengthOrAuto lengthValue = new LengthOrAuto(twoInches);

        // 3. Compare – should be true because they hold the same length
        bool isEqual = lengthValue.Equals(twoInches);
        Console.WriteLine($"LengthOrAuto equals Length? {isEqual}");   // True

        // 4. Create a LengthOrAuto that is 'auto'
        LengthOrAuto autoValue = new LengthOrAuto();   // default = auto

        // 5. Compare auto with the same Length – should be false
        bool autoEquals = autoValue.Equals(twoInches);
        Console.WriteLine($"Auto LengthOrAuto equals Length? {autoEquals}"); // False
    }
}
