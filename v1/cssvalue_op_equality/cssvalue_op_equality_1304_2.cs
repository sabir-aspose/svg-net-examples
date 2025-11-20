using System;
using Aspose.Svg.Dom.Css;   // CSSValue, CSSValueList

class Program
{
    static void Main()
    {
        // Create two CSSValue objects (CSSValueList is a concrete subclass of CSSValue)
        CSSValueList value1 = new CSSValueList();
        value1.CSSText = "fill:#ff0000;";   // red fill

        CSSValueList value2 = new CSSValueList();
        value2.CSSText = "fill:#ff0000;";   // same red fill

        // Use the overloaded == operator – this calls CSSValue.op_Equality internally
        bool areEqual = value1 == value2;

        Console.WriteLine($"value1 == value2 ? {areEqual}");   // True

        // Change the second value and compare again
        value2.CSSText = "fill:#00ff00;";   // green fill
        bool areNowEqual = value1 == value2;

        Console.WriteLine($"After change: value1 == value2 ? {areNowEqual}"); // False
    }
}
