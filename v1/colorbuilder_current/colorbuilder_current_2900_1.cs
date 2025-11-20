using System;
using Aspose.Svg;
using Aspose.Svg.Builder;   // contains ColorBuilder

class Program
{
    static void Main()
    {
        // Create a new ColorBuilder
        var colorBuilder = new ColorBuilder();

        // Set the colour to the CSS keyword "currentColor"
        // (method returns the same builder, enabling chaining)
        string cssColor = colorBuilder
                            .Current()   // <-- sets to "currentColor"
                            .Build();    // builds the string representation

        // cssColor now holds the literal "currentColor"
        Console.WriteLine($"The generated colour string is: {cssColor}");
        // Output: The generated colour string is: currentColor
    }
}
