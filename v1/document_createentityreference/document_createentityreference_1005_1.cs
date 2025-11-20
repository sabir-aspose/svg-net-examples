using System;
using Aspose.Svg;
using Aspose.Svg.Dom;

class Program
{
    static void Main()
    {
        // 1. Create an empty SVG document
        Document doc = new Document();

        // 2. Create the root <svg> element and add it to the document
        Element root = doc.CreateElement("svg");
        // Insert as the first child of the document (null = append at the end)
        doc.InsertBefore(root, null);

        // 3. Suppose an entity named "myStar" is defined elsewhere in the SVG
        //    (for the demo we just create a reference – the entity itself is optional)
        EntityReference starRef = doc.CreateEntityReference("myStar");

        // 4. Insert the entity reference into the SVG tree, e.g. as a child of <svg>
        root.InsertBefore(starRef, null);

        // 5. Save the SVG (optional – just to see the result)
        doc.Save("output.svg");
        Console.WriteLine("SVG with EntityReference created.");
    }
}
