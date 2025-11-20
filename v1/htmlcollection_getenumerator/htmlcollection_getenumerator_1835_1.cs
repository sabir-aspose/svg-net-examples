using System;
using Aspose.Svg;
using Aspose.Svg.Collections;

class Program
{
    static void Main()
    {
        // Load an SVG document (replace the path with your own file)
        var doc = new SVGDocument("sample.svg");

        // Get all <rect> elements – the method returns an HTMLCollection
        HTMLCollection rects = doc.RootElement.GetElementsByTagName("rect");

        // Obtain the enumerator explicitly
        IEnumerator<Element> enumerator = rects.GetEnumerator();

        // Walk through the collection
        while (enumerator.MoveNext())
        {
            Element elem = enumerator.Current;
            Console.WriteLine($"Rect id: {elem.GetAttribute("id")}");
        }

        // The same iteration can be written more concisely with foreach:
        // foreach (Element elem in rects) { … }
    }
}
