using System;
using Aspose.Svg;               // Core namespace
using Aspose.Svg.Dom;           // DOM classes (DocumentFragment, Text, etc)

class Program
{
    static void Main()
    {
        // 1. Create an empty DocumentFragment
        DocumentFragment fragment = new DocumentFragment();

        // 2. Initially the fragment has no children – TextContent is empty
        Console.WriteLine("Initial TextContent: '{0}'", fragment.TextContent ?? "<null>");

        // 3. Set TextContent – this replaces any children with a single Text node
        fragment.TextContent = "Hello Aspose.SVG!";

        // 4. Read back the value – the getter concatenates the text of the fragment
        Console.WriteLine("After set   TextContent: '{0}'", fragment.TextContent);

        // 5. Demonstrate that the fragment now contains one Text node
        //    (the NodeList is live, so ChildNodes[0] is the created Text node)
        Console.WriteLine("Number of child nodes: {0}", fragment.ChildElementCount); // 0 because Text node is not an element
        Console.WriteLine("First child node type: {0}", fragment.ChildNodes[0].NodeType);
    }
}
