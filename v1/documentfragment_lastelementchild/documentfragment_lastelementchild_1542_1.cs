using System;
using Aspose.Svg;
using Aspose.Svg.Dom;

class Program
{
    static void Main()
    {
        // 1️⃣ Create an empty DocumentFragment.
        DocumentFragment fragment = new DocumentFragment();

        // 2️⃣ Fill the fragment with a small SVG snippet.
        //    The snippet contains two <circle> elements.
        fragment.OuterHTML = @"
            <svg xmlns='http://www.w3.org/2000/svg'>
                <circle cx='30' cy='30' r='10' fill='red'/>
                <circle cx='70' cy='30' r='10' fill='blue'/>
            </svg>";

        // 3️⃣ How many element children does the fragment have?
        Console.WriteLine($"Child element count: {fragment.ChildElementCount}");

        // 4️⃣ Get the last element child (the blue circle).
        Element last = fragment.LastElementChild;

        // 5️⃣ Verify the result.
        if (last != null)
        {
            // The Element class inherits Node, so NodeName gives the tag name.
            Console.WriteLine($"Last element tag: {last.NodeName}");
        }
        else
        {
            Console.WriteLine("The fragment has no element children.");
        }
    }
}
