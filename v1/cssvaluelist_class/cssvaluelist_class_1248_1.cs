using System;
using System.Collections.Generic;
using Aspose.Svg;
using Aspose.Svg.Dom.Css;

class Program
{
    static void Main()
    {
        // 1. Create a few primitive CSS values.
        // (CSSPrimitiveValue is a concrete subclass of CSSValue.)
        CSSPrimitiveValue val1 = new CSSPrimitiveValue();
        val1.CSSText = "10px";

        CSSPrimitiveValue val2 = new CSSPrimitiveValue();
        val2.CSSText = "20px";

        // 2. Build a CSSValueList from the two values.
        CSSValueList dashArray = new CSSValueList(val1, val2);

        // 3. The whole list can also be expressed as a single CSS text string.
        dashArray.CSSText = "10px, 20px";

        // 4. Inspect the list.
        Console.WriteLine($"List length: {dashArray.Length}");
        Console.WriteLine($"CSSText of list: {dashArray.CSSText}");

        // 5. Access items by index.
        Console.WriteLine($"Item[0] = {dashArray.Item[0].CSSText}");
        Console.WriteLine($"Item[1] = {dashArray.Item[1].CSSText}");

        // 6. Enumerate the values (IEnumerable<CSSValue> support).
        foreach (CSSValue v in dashArray)
        {
            Console.WriteLine($"Enumerated value: {v.CSSText}");
        }
    }
}
