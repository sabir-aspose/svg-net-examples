using System;
using Aspose.Svg;
using Aspose.Svg.Dom;

class Program
{
    static void Main()
    {
        // Load an SVG document that has an associated XSD schema
        SvgDocument doc = new SvgDocument("sample-with-schema.svg");

        // Get any element that is schema‑typed (e.g., the first <rect>)
        SvgElement element = doc.RootElement.GetElementsByTagName("rect")[0] as SvgElement;

        // The element exposes its TypeInfo (the schema‑type information)
        TypeInfo typeInfo = element.TypeInfo;

        // Ask the schema whether this element’s type is derived by LIST
        // from a base type named "myBaseType" in the XML‑Schema namespace.
        bool derivedByList = typeInfo.IsDerivedFrom(
            "http://www.w3.org/2001/XMLSchema", // type namespace
            "myBaseType",                       // type name
            TypeInfo.DERIVATION_LIST);          // derivation method

        Console.WriteLine($"Derived by list? {derivedByList}");
    }
}
