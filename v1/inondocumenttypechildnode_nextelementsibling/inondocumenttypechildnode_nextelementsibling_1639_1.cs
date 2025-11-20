using System;
using Aspose.Svg;               // Core namespace
using Aspose.Svg.Dom;           // DOM classes

class Program
{
    static void Main()
    {
        // 1. Load a tiny SVG document that contains three <rect> elements.
        const string svgXml = @"
        <svg xmlns='http://www.w3.org/2000/svg' width='200' height='100'>
            <rect id='r1' x='10'  y='10' width='30' height='30' fill='red'/>
            <rect id='r2' x='60'  y='10' width='30' height='30' fill='green'/>
            <rect id='r3' x='110' y='10' width='30' height='30' fill='blue'/>
        </svg>";

        // Parse the SVG string into a DOM document.
        SvgDocument doc = new SvgDocument();
        doc.LoadSvg(svgXml);

        // 2. Grab the first <rect> element (id = r1).
        Element firstRect = doc.RootElement.GetElementsByTagName("rect")[0] as Element;

        // 3. Use NextElementSibling to obtain the element that follows it.
        Element nextRect = firstRect.NextElementSibling;   // <-- INonDocumentTypeChildNode.NextElementSibling

        // 4. Show the result.
        if (nextRect != null)
        {
            // The sibling is also a <rect>; we can read its "id" attribute.
            Console.WriteLine($"The element after '{firstRect.GetAttribute("id")}' is '{nextRect.GetAttribute("id")}'.");
        }
        else
        {
            Console.WriteLine("No following element sibling was found.");
        }
    }
}
