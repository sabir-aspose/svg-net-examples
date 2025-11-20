using System;
using Aspose.Svg.DataTypes;   // SVGNumber lives in this namespace

class Program
{
    static void Main()
    {
        // Create an SVGNumber and assign a value (the Value property is part of SVGNumber)
        SVGNumber number = new SVGNumber();
        number.Value = 42.5;               // numeric value stored in the instance

        // Convert the number to its string form
        string text = number.ToString();

        // Show the result
        Console.WriteLine($"The SVGNumber is: {text}");
        // Output: The SVGNumber is: 42.5
    }
}
