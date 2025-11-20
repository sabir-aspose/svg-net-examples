using System;
using Aspose.Svg;
using Aspose.Svg.DataTypes;   // SVGNumberList lives here

class Program
{
    static void Main()
    {
        // Create a new SVGNumberList and fill it with a few numbers.
        // (SVGNumberList implements IList<SVGNumber>, so we can use Add.)
        SVGNumberList numbers = new SVGNumberList();
        numbers.Add(new SVGNumber(5));
        numbers.Add(new SVGNumber(10));
        numbers.Add(new SVGNumber(15));

        // Get the string representation of the list.
        string listAsString = numbers.ToString();

        // Output: "5 10 15"
        Console.WriteLine("SVGNumberList as string: " + listAsString);
    }
}
