using System;
using Aspose.Svg;
using Aspose.Svg.Dom;

class Program
{
    static void Main()
    {
        // Load an SVG file that has an associated XSD schema
        var doc = new SVGDocument("sample-with-schema.svg");

        // Get the root <svg> element (any element works)
        var root = doc.RootElement;

        // Obtain the TypeInfo for that element
        TypeInfo typeInfo = root.TypeInfo;

        // Show the type name/namespace (may be null if not declared)
        Console.WriteLine($"Type name: {typeInfo.TypeName}");
        Console.WriteLine($"Type namespace: {typeInfo.TypeNamespace}");

        // Check whether this type is derived from a base type
        //   "http://www.w3.org/2000/svg" – typical SVG namespace
        //   "svg" – the base type name (example, adjust to your schema)
        bool isDerivedByExtension = typeInfo.IsDerivedFrom(
            "http://www.w3.org/2000/svg",   // other type namespace
            "svg",                         // other type name
            TypeInfo.DERIVATION_EXTENSION  // derivation method we are testing
        );

        Console.WriteLine($"Derived by extension? {isDerivedByExtension}");
    }
}
