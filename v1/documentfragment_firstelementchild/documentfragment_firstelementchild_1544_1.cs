using System;
using Aspose.Svg;
using Aspose.Svg.Dom;

class Program
{
    static void Main()
    {
        // 1. Create a new empty DocumentFragment
        DocumentFragment fragment = new DocumentFragment();

        // 2. Fill the fragment with a few SVG elements via InnerHTML
        fragment.InnerHTML = @"
            <rect id='r1' x='10' y='10' width='80' height='40' fill='orange'/>
            <circle id='c1' cx='150' cy='30' r='20' fill='green'/>";

        // 3. Get the first element child (the <rect> node)
        Element first = fragment.FirstElementChild;

        // 4. Verify that we really got an element and read an attribute
        if (first != null)
        {
            Console.WriteLine($"First element tag: {first.NodeName}");
            Console.WriteLine($"Id attribute: {first.GetAttribute("id")}");
        }
        else
        {
            Console.WriteLine("The fragment contains no element children.");
        }
    }
}
