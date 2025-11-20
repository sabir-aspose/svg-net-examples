using System;
using Aspose.Svg;               // Core SVG API
using Aspose.Svg.Dom;           // DOM objects (Element, TypeInfo, …)

class Program
{
    static void Main()
    {
        // 1. Load an SVG document.
        var doc = new SVGDocument("sample.svg");

        // 2. Get the first element in the document (for demo purposes).
        //    Any element (e.g., <rect>, <circle>, custom element) works.
        var element = doc.RootElement.FirstChild as Element;
        if (element == null)
        {
            Console.WriteLine("No element found.");
            return;
        }

        // 3. Obtain the TypeInfo associated with that element.
        TypeInfo typeInfo = element.TypeInfo;   // TypeInfo is provided by the DOM.

        // 4. Read the type name (and optionally the namespace).
        string typeName      = typeInfo.TypeName;      // e.g., "rect"
        string typeNamespace = typeInfo.TypeNamespace; // e.g., "http://www.w3.org/2000/svg"

        // 5. Output the information.
        Console.WriteLine($"Element tag : <{element.TagName}>");
        Console.WriteLine($"Declared type name      : {typeName ?? "<unknown>"}");
        Console.WriteLine($"Declared type namespace : {typeNamespace ?? "<none>"}");
    }
}
