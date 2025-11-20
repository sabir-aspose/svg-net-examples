using System;
using Aspose.Svg;
using Aspose.Svg.Dom.Css;

class Program
{
    static void Main()
    {
        // Create two individual CSS values.
        CSSValue v1 = new CSSValue();
        v1.CSSText = "10px";

        CSSValue v2 = new CSSValue();
        v2.CSSText = "20px";

        // Build a CSSValueList that implements ICSSValueList.
        CSSValueList list = new CSSValueList(v1, v2);

        // Use the Item indexer (list[i]) to read each value.
        for (int i = 0; i < list.Length; i++)
        {
            CSSValue item = list[i];               // <-- ICSSValueList.Item
            Console.WriteLine($"Value {i}: {item.CSSText}");
        }
    }
}
