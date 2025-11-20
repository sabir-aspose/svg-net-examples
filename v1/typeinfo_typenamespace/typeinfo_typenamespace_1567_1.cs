using System;
using Aspose.Svg;
using Aspose.Svg.Dom;

class Program
{
    static void Main()
    {
        // Load an SVG file (replace with your own path)
        var doc = new SVGDocument("sample.svg");

        // Get the root <svg> element
        SVGElement root = doc.RootElement;

        // Every DOM node has a TypeInfo object
        TypeInfo typeInfo = root.TypeInfo;

        // Retrieve the namespace of the declared type (may be null)
        string ns = typeInfo.TypeNamespace;

        Console.WriteLine("Element: <{0}>", root.TagName);
        Console.WriteLine("Type name: {0}", typeInfo.TypeName ?? "null");
        Console.WriteLine("Type namespace: {0}", ns ?? "null");
    }
}
