using System;
using Aspose.Svg;
using Aspose.Svg.Dom;

class Program
{
    static void Main()
    {
        // Load an SVG document
        var doc = new Document("sample.svg");          // any valid SVG file
        // The document itself implements IParentNode
        IParentNode root = doc;                        // root <svg> element

        // 1. Basic information about element children
        Console.WriteLine($"Element children count: {root.ChildElementCount}");
        Console.WriteLine($"First child tag: {root.FirstElementChild?.TagName}");
        Console.WriteLine($"Last child tag : {root.LastElementChild?.TagName}");

        // 2. Iterate over direct element children
        foreach (Element child in root.Children)
        {
            Console.WriteLine($"Direct child: <{child.TagName}>");
        }

        // 3. Find the first <circle> anywhere in the SVG
        Element firstCircle = root.QuerySelector("circle");
        Console.WriteLine(firstCircle != null
            ? $"Found a circle with id = {firstCircle.GetAttribute("id")}"
            : "No <circle> element found.");

        // 4. Get all <rect> elements that have class="highlight"
        var highlightedRects = root.QuerySelectorAll("rect.highlight");
        foreach (Element rect in highlightedRects)
        {
            Console.WriteLine($"Highlighted rect id: {rect.GetAttribute("id")}");
        }
    }
}
