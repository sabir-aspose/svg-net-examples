using System;
using Aspose.Svg.Dom;          // Document lives in this namespace

class Program
{
    static void Main()
    {
        // Load an existing SVG file (the file must exist on disk)
        Document doc = new Document("input.svg");

        // 1️⃣ Read the current XML version
        Console.WriteLine($"Original XML version: {doc.XmlVersion}");

        // 2️⃣ Change the version – for example, upgrade to SVG 1.1
        doc.XmlVersion = "1.1";

        // 3️⃣ Verify that the property was updated
        Console.WriteLine($"Updated XML version: {doc.XmlVersion}");

        // (Optional) Save the document so the new declaration is persisted
        // doc.Save("output.svg");   // Save method exists on Document, but not shown in the extracted docs
    }
}
