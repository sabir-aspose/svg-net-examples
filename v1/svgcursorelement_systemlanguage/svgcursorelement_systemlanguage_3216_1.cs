using System;
using Aspose.Svg;                     // Core Aspose.SVG namespace
using Aspose.Svg.Dom;                 // DOM classes (SVGDocument, SVGCursorElement)

class Program
{
    static void Main()
    {
        // 1. Load an SVG file that contains a <cursor> element.
        var doc = new SVGDocument("cursor-example.svg");

        // 2. Find the first <cursor> element in the document.
        //    (You can also use XPath or other selectors if needed.)
        var cursor = (SVGCursorElement)doc.GetElementsByTagName("cursor")[0];

        // 3. Read the systemLanguage list.
        SVGStringList languages = cursor.SystemLanguage;

        // 4. Output the languages (if any) to the console.
        Console.WriteLine("systemLanguage values for the <cursor> element:");
        foreach (string lang in languages)
        {
            Console.WriteLine($"- {lang}");
        }
    }
}
