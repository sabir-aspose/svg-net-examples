using System;
using Aspose.Svg;
using Aspose.Svg.Dom;
using Aspose.Svg.Rendering;

class Program
{
    static void Main()
    {
        // Load an SVG document (any SVG that has a schema attached)
        var doc = new SVGDocument("sample-with-schema.svg");

        // Get the first element in the document (for demo purposes)
        var element = doc.RootElement.FirstChild as Element;
        if (element == null) return;

        // Obtain the TypeInfo associated with the element
        TypeInfo typeInfo = element.TypeInfo;   // <-- TypeInfo is exposed by Element

        // Show the declared type name and namespace
        Console.WriteLine($"Type name:      {typeInfo.TypeName}");
        Console.WriteLine($"Type namespace: {typeInfo.TypeNamespace}");

        // Example: check whether this type is derived from "http://www.w3.org/2000/svg" "svg"
        const ulong derivationMethod = 0; // 0 = any derivation method (as defined by the API)
        bool derived = typeInfo.IsDerivedFrom(
            "http://www.w3.org/2000/svg",
            "svg",
            derivationMethod);

        Console.WriteLine($"Is derived from svg? {derived}");

        // (Optional) Get the underlying ECMAScript type object
        Type platformType = typeInfo.GetPlatformType();
        Console.WriteLine($"ECMAScript type: {platformType}");
    }
}
