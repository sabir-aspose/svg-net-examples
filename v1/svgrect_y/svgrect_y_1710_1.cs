using System;
using Aspose.Svg.DataTypes;   // SVGRect lives in this namespace

class Program
{
    static void Main()
    {
        // Create a rectangle – the default constructor is available.
        SVGRect rect = new SVGRect();

        // (If you had access to the Y property you could set it here:
        // rect.Y = 50;   // <-- not shown in the retrieved docs)

        // Show the rectangle’s current state.
        Console.WriteLine("Rectangle: " + rect.ToString());
    }
}
