using System;
using Aspose.Svg;          // core SVG types
using Aspose.Svg.Dom;      // DOM classes (Node, Document, …)

class Program
{
    static void Main()
    {
        // Create two independent SVG documents (each is a Node)
        Document docA = new Document();   // first SVG document
        Document docB = new Document();   // second SVG document

        // The same reference – should be true
        bool sameRef = docA.IsSameNode(docA);
        // Different objects – should be false
        bool different = docA.IsSameNode(docB);

        Console.WriteLine($"docA.IsSameNode(docA)   => {sameRef}");
        Console.WriteLine($"docA.IsSameNode(docB)   => {different}");
    }
}
