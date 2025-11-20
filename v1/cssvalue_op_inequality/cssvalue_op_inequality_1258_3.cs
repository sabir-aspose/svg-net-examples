using System;
using Aspose.Svg.Dom.Css;   // CSSValue, CSSValueList

class Program
{
    static void Main()
    {
        // Create two CSSValue objects (CSSValueList derives from CSSValue)
        CSSValueList valueA = new CSSValueList();
        CSSValueList valueB = new CSSValueList();

        // Assign textual CSS representations
        valueA.CSSText = "10px";
        valueB.CSSText = "20px";

        // Use the overloaded != operator (CSSValue.op_Inequality)
        bool areDifferent = valueA != valueB;

        Console.WriteLine($"valueA: {valueA.CSSText}");
        Console.WriteLine($"valueB: {valueB.CSSText}");
        Console.WriteLine($"Are they different? {areDifferent}");
    }
}
