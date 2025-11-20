using System;
using Aspose.Svg.Dom;   // contains QualifiedName

class Program
{
    static void Main()
    {
        // A qualified name that includes a prefix (xlink) and a local name (href)
        // The constructor signature (prefix, localName, namespaceUri) is the usual one
        // for creating a QualifiedName instance.
        QualifiedName qName = new QualifiedName("xlink", "href",
                                                "http://www.w3.org/1999/xlink");

        // Access the individual parts
        Console.WriteLine($"Full name   : {qName.Name}");        // xlink:href
        Console.WriteLine($"Prefix      : {qName.Prefix}");      // xlink
        Console.WriteLine($"Local name  : {qName.LocalName}");   // href
        Console.WriteLine($"Namespace   : {qName.NamespaceURI}"); // http://www.w3.org/1999/xlink
    }
}
