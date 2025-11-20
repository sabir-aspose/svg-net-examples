using System;
using Aspose.Svg;
using Aspose.Svg.Dom;

class Program
{
    static void Main()
    {
        // Load an SVG document
        var doc = new SVGDocument("sample.svg");

        // Get the root <svg> element
        var root = doc.RootElement;               // type: SvgElement
        var typeInfo = root.TypeInfo;              // TypeInfo for the element

        // Namespace and name of the SVG element type we want to compare with
        const string svgNs   = "http://www.w3.org/2000/svg";
        const string svgName = "svg";

        // Derivation method flag – 0 means “no special conditions”
        ulong derivationMethod = 0;

        bool isDerived = typeInfo.IsDerivedFrom(svgNs, svgName, derivationMethod);

        Console.WriteLine($"Root element is derived from {svgNs}:{svgName} ? {isDerived}");
    }
}
