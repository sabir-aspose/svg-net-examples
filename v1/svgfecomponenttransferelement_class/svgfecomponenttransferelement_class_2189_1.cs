using System;
using Aspose.Svg;
using Aspose.Svg.Filters;   // filter‑related element types
using Aspose.Svg.Dom;       // base DOM types

class ComponentTransferDemo
{
    static void Main()
    {
        // 1. Create the component‑transfer element.
        var compTransfer = new SVGFEComponentTransferElement();

        // 2. Create a child element that defines the blue channel transfer.
        var funcB = new SVGFEFuncBElement();

        // (In a real filter you would set attributes such as type, slope, etc.
        //  Those attributes are stored in the NamedNodeMap returned by the
        //  Attributes property – here we just demonstrate that the map exists.)

        // 3. Attach the child to the parent.
        compTransfer.AppendChild(funcB);

        // 4. Read some of the DOM‑like information that the class provides.
        Console.WriteLine($"Base URI          : {compTransfer.BaseURI ?? "null"}");
        Console.WriteLine($"Number of children: {compTransfer.ChildElementCount}");
        Console.WriteLine($"First child type  : {compTransfer.ChildNodes[0].GetType().Name}");

        // 5. Inspect the attribute map of the child (empty at this point).
        Console.WriteLine($"Attributes on <feFuncB> : {funcB.Attributes.Count}");
    }
}
