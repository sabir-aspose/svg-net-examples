using System;
using Aspose.Svg;
using Aspose.Svg.Dom;
using Aspose.Svg.Dom.Svg;          // contains SVGCursorElement
using Aspose.Svg.Dom.Svg;          // for SVGStringList

class Program
{
    static void Main()
    {
        // 1. Load an SVG document that contains a <cursor> element.
        //    (Replace "sample.svg" with the path to your SVG file.)
        using (var document = new SVGDocument("sample.svg"))
        {
            // 2. Find the first <cursor> element.
            //    The DOM API works like standard XML DOM – we can use GetElementsByTagName.
            var cursorNodes = document.GetElementsByTagName("cursor");
            if (cursorNodes.Length == 0)
            {
                Console.WriteLine("No <cursor> element found.");
                return;
            }

            var cursor = (SVGCursorElement)cursorNodes[0];

            // 3. Read cursor‑specific information.
            //    a) SystemLanguage list
            SVGStringList languages = cursor.SystemLanguage;
            Console.WriteLine("System languages defined for this cursor:");
            foreach (var lang in languages)
                Console.WriteLine($"  - {lang}");

            //    b) The URI that points to the cursor image (href attribute)
            string href = cursor.Href?.Value;   // ISVGURIReference provides the Href property
            Console.WriteLine($"Cursor image URI: {href}");

            // 4. (Optional) Add a new language to the SystemLanguage list.
            //    The SVGStringList returned by SystemLanguage is live – changes affect the DOM.
            languages.Add("fr");   // add French as an additional language
            Console.WriteLine("Added 'fr' to SystemLanguage.");

            // Save the modified SVG (optional)
            document.Save("sample_modified.svg");
        }
    }
}
