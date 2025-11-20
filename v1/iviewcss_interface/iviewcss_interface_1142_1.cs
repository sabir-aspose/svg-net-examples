using System;
using Aspose.Svg;
using Aspose.Svg.Dom;
using Aspose.Svg.Dom.Css;

class Program
{
    static void Main()
    {
        // Load an SVG document
        var doc = new SVGDocument("sample.svg");

        // Find an element (e.g. a rectangle with id="myRect")
        Element rect = doc.GetElementById("myRect");
        if (rect == null)
        {
            Console.WriteLine("Element not found.");
            return;
        }

        // The document’s default view implements IViewCSS
        IViewCSS view = doc.DefaultView as IViewCSS;
        if (view == null)
        {
            Console.WriteLine("The default view does not implement IViewCSS.");
            return;
        }

        // 1️⃣ Get the whole computed style object
        var fullStyle = view.GetComputedStyle(rect);
        // (fullStyle is an IStyleDeclaration – you can query any property)
        Console.WriteLine("Computed fill: " + fullStyle.GetPropertyValue("fill"));

        // 2️⃣ Get a single computed property directly
        string fontSize = view.GetComputedStyle(rect, "font-size");
        Console.WriteLine("Computed font‑size: " + fontSize);
    }
}
