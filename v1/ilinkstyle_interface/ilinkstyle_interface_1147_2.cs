using System;
using Aspose.Svg;
using Aspose.Svg.Dom;
using Aspose.Svg.Dom.Css;   // contains ILinkStyle

class Program
{
    static void Main()
    {
        // Load an SVG document that contains an inline <style> element.
        var doc = new SVGDocument("example.svg");

        // Find the first <style> element in the document.
        // (Any IElement that can link a style sheet – <link>, <style>, etc. – works.)
        var styleElement = doc.RootElement.GetElementsByTagName("style")[0] as IElement;

        // Cast the element to ILinkStyle to gain access to the linked style sheet.
        if (styleElement is ILinkStyle linkStyle)
        {
            // Retrieve the associated style sheet.
            var styleSheet = linkStyle.Sheet;

            // For demonstration, output the number of CSS rules (if any).
            // The IStyleSheet interface is part of Aspose.Svg.Dom.Css;
            // here we just show that the sheet object is reachable.
            Console.WriteLine($"Style sheet obtained: {styleSheet?.GetType().Name ?? "null"}");
        }
        else
        {
            Console.WriteLine("The element does not implement ILinkStyle.");
        }
    }
}
