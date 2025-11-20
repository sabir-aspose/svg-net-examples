using System;
using Aspose.Svg;
using Aspose.Svg.Dom;
using Aspose.Svg.Dom.Css;

class Program
{
    static void Main()
    {
        // 1. Load an SVG document
        var doc = new SVGDocument("sample.svg");

        // 2. Obtain the element whose style we want (e.g. an element with id="myRect")
        Element element = doc.GetElementById("myRect");
        if (element == null)
        {
            Console.WriteLine("Element with id='myRect' not found.");
            return;
        }

        // 3. Get the CSS view from the document (the document implements IViewCSS)
        IViewCSS view = (IViewCSS)doc;

        // 4. Retrieve the computed style for the element
        ICSSStyleDeclaration computedStyle = view.GetComputedStyle(element);

        // 5. Read a couple of properties from the computed style
        string fill   = computedStyle.GetPropertyValue("fill");          // e.g. "#ff0000"
        string opacity = computedStyle.GetPropertyValue("opacity");     // e.g. "0.8"
        string important = computedStyle.GetPropertyPriority("fill");   // e.g. "important" or ""

        // 6. Output the results
        Console.WriteLine($"Computed fill   : {fill}   (priority: {important})");
        Console.WriteLine($"Computed opacity: {opacity}");
    }
}
