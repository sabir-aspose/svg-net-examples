using System;
using Aspose.Svg;                 // core Aspose.SVG namespace
using Aspose.Svg.DataTypes;      // SVGNumber, SVGNumberList, SVGSVGElement

class Program
{
    static void Main()
    {
        // 1. Create a stand‑alone SVGNumber (initial value = 0)
        SVGNumber n1 = new SVGSVGElement().CreateSVGNumber();
        n1.Value = 10;

        SVGNumber n2 = new SVGSVGElement().CreateSVGNumber();
        n2.Value = 20;

        // 2. Build a list and add the numbers
        SVGNumberList list = new SVGNumberList();
        list.AppendItem(n1);
        list.AppendItem(n2);

        // 3. Insert a third value at index 1
        SVGNumber n3 = new SVGSVGElement().CreateSVGNumber();
        n3.Value = 15;
        list.InsertItemBefore(n3, 1);

        // 4. Show the list content
        Console.WriteLine("List items: " + list.ToString());   // → "10 15 20"
        Console.WriteLine("Count: " + list.NumberOfItems);    // → 3

        // 5. Replace the second item
        SVGNumber n4 = new SVGSVGElement().CreateSVGNumber();
        n4.Value = 99;
        list.ReplaceItem(n4, 1);

        Console.WriteLine("After replace: " + list.ToString()); // → "10 99 20"
    }
}
