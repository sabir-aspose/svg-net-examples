using System;
using Aspose.Svg;
using Aspose.Svg.Dom;

class Program
{
    static void Main()
    {
        // Load a tiny SVG document (any valid SVG will do)
        var svg = new SvgDocument();
        svg.RootElement.AppendChild(svg.CreateElement("rect"));

        try
        {
            // The document has only one child (index 0). 
            // Asking for index 5 is out of range and triggers INDEX_SIZE_ERR.
            INode invalidNode = svg.RootElement.ChildNodes[5];
            Console.WriteLine(invalidNode);   // never reached
        }
        catch (DOMException ex) when (ex.Code == DOMException.INDEX_SIZE_ERR)
        {
            // This block runs only for INDEX_SIZE_ERR
            Console.WriteLine($"Caught INDEX_SIZE_ERR: {ex.Message}");
        }
        catch (DOMException ex)
        {
            // Any other DOMException
            Console.WriteLine($"Other DOMException (code {ex.Code}): {ex.Message}");
        }
    }
}
