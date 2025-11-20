using System;
using Aspose.Svg.Drawing;   // LengthOrAuto, Length, Unit

class Program
{
    static void Main()
    {
        // 1️⃣ LengthOrAuto that is “auto”
        LengthOrAuto autoValue = new LengthOrAuto();   // state = auto
        Console.WriteLine($"autoValue => {autoValue.ToString()}");

        // 2️⃣ LengthOrAuto that holds a concrete length (2 inches)
        Length lengthInInches = Unit.FromInches(2.0);   // creates a Length object
        LengthOrAuto concreteValue = new LengthOrAuto(lengthInInches);
        Console.WriteLine($"concreteValue => {concreteValue.ToString()}");
    }
}
