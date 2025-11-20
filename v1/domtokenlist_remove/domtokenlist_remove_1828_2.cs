using System;
using Aspose.Svg;
using Aspose.Svg.Collections;   // DOMTokenList lives here

class Program
{
    static void Main()
    {
        // 1. Load an SVG document
        var doc = new SVGDocument("input.svg");

        // 2. Find the element whose class we want to modify (by id in this case)
        var element = doc.GetElementById("myRect");   // returns an Element

        // 3. Get the element's class list (DOMTokenList)
        DOMTokenList classList = element.ClassList;

        // 4. Remove the unwanted class(es)
        classList.Remove("highlight");          // remove a single class
        classList.Remove("old-state", "temp"); // remove several at once

        // 5. Save the modified SVG
        doc.Save("output.svg");
    }
}
