using System;
using Aspose.Svg;
using Aspose.Svg.DataTypes;   // SVGLengthList lives here

class Program
{
    static void Main()
    {
        // Create an empty SVGLengthList
        SVGLengthList lengthList = new SVGLengthList();

        // (Optional) add a few lengths – the Add method exists on the list,
        // but the exact overloads are not shown in the provided docs.
        // Here we just demonstrate the ToString call on the empty list.
        
        // Get the string representation of the list
        string listAsString = lengthList.ToString();

        // Output the result
        Console.WriteLine("SVGLengthList as string: \"{0}\"", listAsString);
    }
}
