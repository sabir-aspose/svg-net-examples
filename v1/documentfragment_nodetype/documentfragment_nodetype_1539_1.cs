using System;
using Aspose.Svg.Dom;      // contains DocumentFragment
// Note: the SVG document itself is not needed for this demo

class Program
{
    static void Main()
    {
        // 1. Create an empty DocumentFragment
        DocumentFragment fragment = new DocumentFragment();

        // 2. Fill the fragment with some SVG markup (using only OuterHTML, which is documented)
        fragment.OuterHTML = "<circle cx='50' cy='50' r='40' fill='red' />";

        // 3. Retrieve the node‑type code
        ushort nodeType = fragment.NodeType;

        // 4. Show the result
        Console.WriteLine($"DocumentFragment.NodeType = {nodeType}");
        // Expected output (per DOM spec) : 11
    }
}
