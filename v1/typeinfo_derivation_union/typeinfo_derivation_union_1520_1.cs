using System;
using Aspose.Svg;                // Core SVG API
using Aspose.Svg.Dom;            // TypeInfo, DOM objects

class Program
{
    static void Main()
    {
        // 1. Load an SVG that has an associated XSD (the XSD is referenced inside the SVG)
        SvgDocument doc = new SvgDocument("sample-with-schema.svg");

        // 2. Pick an element whose type is defined in the schema
        SvgElement element = doc.RootElement;               // for demo – any element works

        // 3. Obtain the TypeInfo for that element (provided by the DOM)
        TypeInfo typeInfo = element.TypeInfo;

        // 4. Ask whether the element’s type is derived from a specific union type
        bool isUnionDerived = typeInfo.IsDerivedFrom(
            "http://www.w3.org/2001/XMLSchema",   // namespace of the XSD type
            "MyUnionSimpleType",                  // name of the union type in the XSD
            TypeInfo.DERIVATION_UNION);           // ← the constant we are demonstrating

        Console.WriteLine($"Derived by union? {isUnionDerived}");
    }
}
