using System;
using Aspose.Svg;
using Aspose.Svg.Dom;

class Program
{
    static void Main()
    {
        // 1. Create a new, empty DocumentFragment
        DocumentFragment fragment = new DocumentFragment();

        // 2. The NodeName tells us what kind of node this is
        Console.WriteLine("Fragment NodeName : " + fragment.NodeName);
        // Output: Fragment NodeName : #document-fragment

        // 3. (Optional) Insert a child element so the fragment is not empty
        //    – we need a parent Document to create an Element.
        SvgDocument doc = new SvgDocument();
        Element rect = doc.CreateElement("rect");   // <rect> element
        fragment.InsertBefore(rect, null);          // append as last child

        // 4. Verify that the fragment still reports the same NodeName
        Console.WriteLine("After adding a child, NodeName : " + fragment.NodeName);
    }
}
