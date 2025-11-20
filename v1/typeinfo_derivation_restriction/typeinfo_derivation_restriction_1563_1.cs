using System;
using Aspose.Svg;
using Aspose.Svg.Dom;

class Program
{
    static void Main()
    {
        // Load an SVG that has an XML‑Schema attached (the schema is optional for the demo)
        SvgDocument doc = new SvgDocument("sample.svg");

        // Get any element – here we take the first <rect> we find
        SvgElement rect = doc.RootElement.GetElementsByTagName("rect")[0] as SvgElement;

        // The element exposes its schema‑type information through the TypeInfo property
        TypeInfo typeInfo = rect.TypeInfo;

        // Check whether the element’s type is derived from a base type
        // named "Shape" in the namespace "http://example.com/schema"
        bool isRestriction = typeInfo.IsDerivedFrom(
            "http://example.com/schema",   // other type namespace
            "Shape",                       // other type name
            TypeInfo.DERIVATION_RESTRICTION // derivation method we are interested in
        );

        Console.WriteLine($"Is the <rect> type derived by restriction from Shape? {isRestriction}");
        Console.WriteLine($"Actual type name: {typeInfo.TypeName}");
        Console.WriteLine($"Actual type namespace: {typeInfo.TypeNamespace}");
    }
}
