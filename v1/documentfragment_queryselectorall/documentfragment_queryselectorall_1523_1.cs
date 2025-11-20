using System;
using Aspose.Svg;
using Aspose.Svg.Dom;

class Program
{
    static void Main()
    {
        // 1. Create an empty fragment.
        DocumentFragment fragment = new DocumentFragment();

        // 2. Put some SVG markup into the fragment.
        //    The OuterHTML property replaces the fragment’s content.
        fragment.OuterHTML = @"
            <svg>
                <g>
                    <rect id='r1' width='100' height='50'/>
                    <circle id='c1' cx='150' cy='75' r='30'/>
                    <rect id='r2' width='80' height='40'/>
                </g>
            </svg>";

        // 3. Select **all** <rect> elements inside the fragment.
        NodeList rects = fragment.QuerySelectorAll("rect");

        // 4. Show how many rectangles were found.
        Console.WriteLine($"Found {rects.Length} <rect> elements.");

        // 5. Iterate the result and print each rectangle’s id attribute.
        foreach (Element el in rects)
        {
            Console.WriteLine($"Rect id = {el.GetAttribute("id")}");
        }
    }
}
