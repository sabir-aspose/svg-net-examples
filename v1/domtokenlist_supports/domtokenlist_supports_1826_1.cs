using System;
using Aspose.Svg;
using Aspose.Svg.Dom;
using Aspose.Svg.Collections;

class Program
{
    static void Main()
    {
        // Load a simple SVG document
        var doc = new SVGDocument("sample.svg");

        // Get the first <rect> element (any element works)
        var rect = (Element)doc.RootElement.GetElementsByTagName("rect")[0];

        // The live DOMTokenList that represents the "class" attribute
        DOMTokenList classList = rect.ClassList;

        // Token we want to verify
        string tokenToCheck = "highlight";

        // Does the "class" attribute support this token?
        bool isSupported = classList.Supports(tokenToCheck);

        Console.WriteLine($"Token \"{tokenToCheck}\" supported? {isSupported}");

        // Optional – add the token only if it is supported
        if (isSupported && !classList.Contains(tokenToCheck))
            classList.Add(tokenToCheck);

        // Save the modified SVG (if you added the token)
        doc.Save("sample_modified.svg");
    }
}
