using System;
using Aspose.Svg.Dom;          // QualifiedName lives in this namespace

class Program
{
    static void Main()
    {
        // Build a qualified name for the SVG <rect> element:
        //   prefix   = "svg"
        //   local    = "rect"
        //   namespace = "http://www.w3.org/2000/svg"
        var qName = new QualifiedName(
            name: "svg:rect",
            localName: "rect",
            prefix: "svg",
            namespaceUri: "http://www.w3.org/2000/svg");

        // Inspect its parts
        Console.WriteLine($"Name        : {qName.Name}");
        Console.WriteLine($"LocalName   : {qName.LocalName}");
        Console.WriteLine($"Prefix      : {qName.Prefix}");
        Console.WriteLine($"NamespaceURI: {qName.NamespaceURI}");

        // Use the overridden ToString()
        Console.WriteLine($"ToString()  : {qName}");

        // Equality check – create another instance with the same data
        var same = new QualifiedName(
            name: "svg:rect",
            localName: "rect",
            prefix: "svg",
            namespaceUri: "http://www.w3.org/2000/svg");

        Console.WriteLine($"Equals(same) : {qName.Equals(same)}");
        Console.WriteLine($"HashCode     : {qName.GetHashCode()}");
    }
}
