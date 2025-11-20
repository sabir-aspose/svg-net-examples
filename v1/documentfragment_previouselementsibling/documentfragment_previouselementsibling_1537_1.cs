using System;
using Aspose.Svg;
using Aspose.Svg.Dom;

class Program
{
    static void Main()
    {
        // Load an existing SVG file
        var svgDoc = new SVGDocument("sample.svg");
        var root   = svgDoc.RootElement;               // <svg> element

        // Create a fragment that contains two simple shapes
        var fragment = new DocumentFragment();
        fragment.InnerHTML = @"
            <rect id='r1' width='80' height='80' fill='red'/>
            <circle id='c2' cx='120' cy='40' r='30' fill='green'/>";

        // Append the fragment as the last child of <svg>
        root.AppendChild(fragment);

        // The fragment now has a previous sibling – the element that was
        // the last child of <svg> before we appended the fragment.
        Element previous = fragment.PreviousElementSibling;

        if (previous != null)
        {
            Console.WriteLine($"Previous sibling tag: {previous.NodeName}");
        }
        else
        {
            Console.WriteLine("The fragment has no previous element sibling.");
        }
    }
}
