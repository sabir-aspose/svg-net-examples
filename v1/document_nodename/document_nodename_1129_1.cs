using System;
using Aspose.Svg;
using Aspose.Svg.Dom;

class Program
{
    static void Main()
    {
        // Load an SVG file into a Document object.
        // (The constructor that takes a file path is part of Aspose.SVG.)
        Document doc = new Document("sample.svg");

        // 1️⃣ The document node itself
        Console.WriteLine($"Document node name : {doc.NodeName}");   // → "#document"

        // 2️⃣ The root <svg> element – it is the first child of the document.
        //    Using the generic ChildNodes collection (available on Node).
        Node root = doc.ChildNodes[0];   // first child is the <svg> element
        Console.WriteLine($"Root element name : {root.NodeName}"); // → "svg"

        // 3️⃣ Any other element, e.g. the first <rect> in the document.
        Node rect = doc.GetElementsByTagName("rect")[0];
        Console.WriteLine($"First <rect> node name : {rect.NodeName}"); // → "rect"
    }
}
