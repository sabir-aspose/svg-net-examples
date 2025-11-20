using System;
using Aspose.Svg;               // Core Aspose.SVG namespace
using Aspose.Svg.Dom;           // DOM classes (Node, Element, …)

class Program
{
    static void Main()
    {
        // Load an SVG file (replace with your own path)
        var svgDoc = new SvgDocument("sample.svg");

        // The document’s root element (<svg …>)
        Element root = svgDoc.RootElement;

        // Get the namespace URI of the root element
        string nsUri = root.NamespaceURI;

        // Show the result
        Console.WriteLine("Root element: <{0}>", root.LocalName);
        Console.WriteLine("Namespace URI: {0}", nsUri ?? "(none)");

        // Optional: check whether it is the default SVG namespace
        bool isDefault = root.IsDefaultNamespace("http://www.w3.org/2000/svg");
        Console.WriteLine("Is default SVG namespace? {0}", isDefault);
    }
}
