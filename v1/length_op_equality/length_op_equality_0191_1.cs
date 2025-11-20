using System;
using Aspose.Svg.Drawing;          // Namespace that contains Length

class Program
{
    static void Main()
    {
        // In a real scenario the Length objects are usually obtained from
        // SVG element attributes, e.g. element.GetAttribute<Length>("width").
        // Here we just illustrate the comparison – replace the placeholders
        // with actual Length instances from your SVG.

        Length lengthA = GetLengthFromSvg();   // <-- your code that returns a Length
        Length lengthB = GetLengthFromSvg();   // <-- another Length

        // Equality check – this calls Length.op_Equality internally
        bool areEqual = lengthA == lengthB;

        Console.WriteLine($"Are the two lengths equal? {areEqual}");
    }

    // Placeholder method – implement the logic that extracts a Length from an SVG.
    static Length GetLengthFromSvg()
    {
        // Example stub – replace with real extraction logic.
        // For instance:
        //   var doc = new SvgDocument("example.svg");
        //   var rect = doc.RootElement.GetElementById("myRect");
        //   return rect.GetAttribute<Length>("width");
        throw new NotImplementedException();
    }
}
