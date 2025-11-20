using System;
using Aspose.Svg;               // Core SVG classes
using Aspose.Svg.Dom;           // DOM types (Document, Element, …)

class Program
{
    static void Main()
    {
        // 1. Load an SVG file into an SvgDocument
        var doc = new SvgDocument("sample.svg");

        // 2. Find the first element with id="logo"
        //    (CSS selector "#logo" – the same you would use in a browser)
        Element logo = doc.QuerySelector("#logo");

        if (logo != null)
        {
            Console.WriteLine("Found element: " + logo.NodeName);

            // 3. Remove the element from the DOM (demonstrates a method that
            //    is guaranteed to exist – Remove()).
            logo.Remove();

            // 4. Save the modified SVG
            doc.Save("sample_modified.svg");
            Console.WriteLine("Element removed and file saved.");
        }
        else
        {
            Console.WriteLine("No element with id='logo' was found.");
        }
    }
}
