using System;
using Aspose.Svg;
using Aspose.Svg.Dom;
using Aspose.Svg.Collections;

class Program
{
    static void Main()
    {
        // Load a simple SVG document (replace with your own file if needed)
        var doc = new SvgDocument();
        var rect = doc.CreateElement("rect");
        rect.SetAttribute("class", "big red highlighted");
        doc.RootElement.AppendChild(rect);

        // Get the live DOMTokenList that represents the "class" attribute
        DOMTokenList classList = rect.ClassList;   // Element.ClassList property

        // Use GetEnumerator() directly (you could also use foreach)
        IEnumerator<string> enumerator = classList.GetEnumerator();

        Console.WriteLine("Class tokens on the <rect> element:");
        while (enumerator.MoveNext())
        {
            string token = enumerator.Current;
            Console.WriteLine($"- {token}");
        }

        // Example of using the enumerator to check for a token
        bool hasRed = classList.Contains("red");
        Console.WriteLine($"\nContains \"red\"? {hasRed}");
    }
}
