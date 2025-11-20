using System;
using Aspose.Svg;
using Aspose.Svg.Dom;
using Aspose.Svg.Collections;

class ReplaceItemDemo
{
    static void Main()
    {
        // 1. Load an SVG document
        var doc = new SVGDocument("input.svg");

        // 2. Get the root <svg> element
        var root = doc.RootElement;

        // 3. Ensure the element has a stroke‑dasharray attribute.
        //    If it does not exist, create one with a few values.
        if (!root.HasAttribute("stroke-dasharray"))
        {
            // Create a number list: 5 10 15
            var dashList = new SVGNumberList();
            dashList.AppendItem(5);
            dashList.AppendItem(10);
            dashList.AppendItem(15);
            root.SetAttribute("stroke-dasharray", dashList);
        }

        // 4. Retrieve the dash‑array list (it is an SVGNumberList,
        //    which derives from SVGListBase<double>)
        var dashArray = (SVGNumberList)root.GetAttribute("stroke-dasharray").Value;

        Console.WriteLine("Original dash array:");
        for (ulong i = 0; i < dashArray.NumberOfItems; i++)
            Console.Write($"{dashArray.GetItem(i)} ");

        // 5. Replace the second item (index 1) with a new value (20)
        dashArray.ReplaceItem(20, 1);

        Console.WriteLine("\nAfter ReplaceItem:");
        for (ulong i = 0; i < dashArray.NumberOfItems; i++)
            Console.Write($"{dashArray.GetItem(i)} ");

        // 6. Save the modified SVG
        doc.Save("output.svg");
    }
}
