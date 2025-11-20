using System;
using Aspose.Svg;                 // Core SVG API
using Aspose.Svg.Dom;            // DOM classes (Element, etc.)

class Program
{
    static void Main()
    {
        // 1. Load an SVG file (any valid SVG will do)
        var doc = new SvgDocument("sample.svg");

        // 2. Get the root <svg> element
        Element root = doc.RootElement;   // Element is a subclass of Node

        // 3. Read its namespace URI
        string ns = root.NamespaceURI;    // <-- Element.NamespaceURI property

        // 4. Show the result
        Console.WriteLine($"Root element: <{root.LocalName}>");
        Console.WriteLine($"Namespace URI: {(ns ?? "null")}");
    }
}
