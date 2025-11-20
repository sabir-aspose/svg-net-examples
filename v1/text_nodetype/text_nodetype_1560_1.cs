using System;
using System.IO;
using System.Text;
using Aspose.Svg;
using Aspose.Svg.Dom;

class Program
{
    static void Main()
    {
        // 1️⃣ A tiny SVG that contains a <text> element
        string svg = @"
        <svg xmlns='http://www.w3.org/2000/svg' width='200' height='50'>
            <text x='10' y='20'>Hello Aspose</text>
        </svg>";

        // 2️⃣ Load the SVG into an Aspose.SVG Document
        using var stream = new MemoryStream(Encoding.UTF8.GetBytes(svg));
        Document doc = new Document(stream);

        // 3️⃣ Grab the first <text> node (the document element is <svg>)
        //    GetElementsByTagName is part of the DOM API and returns a NodeList.
        var textNode = (Text)doc.DocumentElement.GetElementsByTagName("text")[0];

        // 4️⃣ Read the NodeType property – it is a ushort code.
        ushort typeCode = textNode.NodeType;

        // 5️⃣ Show the result
        Console.WriteLine($"The node is a Text node, NodeType = {typeCode}");
    }
}
