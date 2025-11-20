using System;
using Aspose.Svg;
using Aspose.Svg.Dom;
using Aspose.Svg.Collections;

class Program
{
    static void Main()
    {
        // Load an SVG document (replace with your own file)
        var doc = new SVGDocument("sample.svg");

        // Find an element – for example, the first <rect> element
        var rect = (SVGRectElement)doc.GetElementsByTagName("rect")[0];

        // Get the live DOMTokenList that represents the element's class attribute
        DOMTokenList classList = rect.ClassList;

        // 1. Add a new class if it is not already present
        if (!classList.Contains("highlight"))
            classList.Add("highlight");

        // 2. Replace an old class with a new one
        classList.Replace("oldClass", "newClass");

        // 3. Inspect the list
        Console.WriteLine($"Number of classes: {classList.Length}");
        Console.WriteLine("All classes: " + classList.Value);

        // 4. Save the modified SVG
        doc.Save("sample_modified.svg");
    }
}
