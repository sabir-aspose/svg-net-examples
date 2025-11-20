using System;
using Aspose.Svg.Drawing;      // Numeric and its derived types

class Program
{
    static void Main()
    {
        // Two length values (pixel units).  Constructors are the usual way
        // to create concrete Numeric objects – the exact overloads are part of
        // the Aspose.SVG library.
        Length lenA = new Length(5, UnitType.Pixel);
        Length lenB = new Length(12, UnitType.Pixel);

        // Compare the two Length objects.
        int order = lenA.CompareTo(lenB);

        // Show the result.
        if (order < 0)
            Console.WriteLine($"{lenA} is smaller than {lenB}");
        else if (order == 0)
            Console.WriteLine($"{lenA} is equal to {lenB}");
        else
            Console.WriteLine($"{lenA} is larger than {lenB}");
    }
}
