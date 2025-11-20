using System;
using Aspose.Svg;
using Aspose.Svg.Dom;

class Program
{
    static void Main()
    {
        // Load an SVG file (any valid SVG will do)
        var doc = new SVGDocument("sample.svg");

        // Get the root element (e.g., <svg …>)
        SVGElement root = doc.RootElement;

        // The Name property is a QualifiedName instance
        QualifiedName qName = root.Name;

        // Convert the qualified name to its string representation
        string fullName = qName.ToString();          // e.g. "svg"
        string prefix   = qName.Prefix;              // empty for the root element
        string local    = qName.LocalName;           // "svg"
        string nsUri    = qName.NamespaceURI;        // "http://www.w3.org/2000/svg"

        Console.WriteLine($"Qualified name : {fullName}");
        Console.WriteLine($"Prefix         : {prefix}");
        Console.WriteLine($"Local name     : {local}");
        Console.WriteLine($"Namespace URI  : {nsUri}");
    }
}
