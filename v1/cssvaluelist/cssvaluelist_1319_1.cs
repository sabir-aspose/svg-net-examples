using System;
using Aspose.Svg;                 // Core Aspose.SVG namespace
using Aspose.Svg.Dom.Css;         // CSS classes (CSSValue, CSSValueList)

class Program
{
    static void Main()
    {
        // 1. Create a CSSValueList from a raw CSS string.
        var list = new CSSValueList();
        list.CSSText = "10px 20px 5%";   // e.g. a shorthand like margin

        // 2. Inspect the list.
        Console.WriteLine($"List contains {list.Length} values.");
        for (int i = 0; i < list.Length; i++)
        {
            CSSValue v = list[i];
            Console.WriteLine($"  Item {i}: CSSText = \"{v.CSSText}\", Type = {v.CSSValueType}");
        }

        // 3. Enumerate with foreach (IEnumerable<CSSValue> support).
        Console.WriteLine("\nEnumerating with foreach:");
        foreach (CSSValue v in list)
        {
            Console.WriteLine($"  {v.CSSText}");
        }
    }
}
