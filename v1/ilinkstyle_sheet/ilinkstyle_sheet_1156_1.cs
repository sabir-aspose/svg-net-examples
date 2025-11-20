using System;
using Aspose.Svg;
using Aspose.Svg.Dom;
using Aspose.Svg.Dom.Css;   // ILinkStyle, IStyleSheet

class Program
{
    static void Main()
    {
        // Load an SVG that contains a <style> element or a <link> to an external CSS file
        var doc = new SVGDocument("sample.svg");

        // Find the first element that can link a style sheet
        // (HTMLStyleElement, HTMLLinkElement or ProcessingInstruction)
        IElement styleNode = null;
        foreach (var node in doc.GetElementsByTagName("style"))
        {
            styleNode = node;
            break;
        }

        if (styleNode == null)
        {
            Console.WriteLine("No <style> element found.");
            return;
        }

        // Cast the node to ILinkStyle – this interface is guaranteed for linking nodes
        if (styleNode is ILinkStyle linkStyle)
        {
            // Retrieve the associated style sheet
            IStyleSheet sheet = linkStyle.Sheet;

            // Example: print basic information about the sheet
            Console.WriteLine($"Sheet type : {sheet.Type}");
            Console.WriteLine($"Sheet href : {sheet.Href ?? "(inline)"}");
            Console.WriteLine($"Disabled   : {sheet.Disabled}");
        }
        else
        {
            Console.WriteLine("The node does not implement ILinkStyle.");
        }
    }
}
