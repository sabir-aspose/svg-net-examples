using System;
using System.Collections.Generic;
using Aspose.Svg;
using Aspose.Svg.Dom.Css;

class Program
{
    static void Main()
    {
        // 1. Create two primitive CSS values (e.g., numbers for a dash‑array)
        CSSPrimitiveValue dash1 = new CSSPrimitiveValue();
        dash1.CSSText = "5";          // first dash length
        CSSPrimitiveValue dash2 = new CSSPrimitiveValue();
        dash2.CSSText = "3";          // second dash length

        // 2. Build a CSSValueList from the primitive values
        CSSValueList dashArray = new CSSValueList(dash1, dash2);

        // 3. Access individual items with the Item indexer
        CSSValue firstItem  = dashArray[0];   // same as dashArray.Item[0]
        CSSValue secondItem = dashArray[1];

        // 4. Show the values
        Console.WriteLine($"Item 0: {firstItem.CSSText}");
        Console.WriteLine($"Item 1: {secondItem.CSSText}");
        // Output:
        // Item 0: 5
        // Item 1: 3
    }
}
