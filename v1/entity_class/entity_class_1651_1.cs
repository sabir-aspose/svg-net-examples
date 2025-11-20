using System;
using Aspose.Svg;
using Aspose.Svg.Dom;

class Program
{
    static void Main()
    {
        // 1. Load an existing SVG document (must contain a DTD with <!ENTITY myEntity ...>)
        Document doc = new Document("input.svg");

        // 2. Create an EntityReference node for the entity named "myEntity"
        EntityReference entityRef = doc.CreateEntityReference("myEntity");

        // 3. If the entity is known, its children are already populated.
        //    Here we simply print the text of the first child (if any).
        if (entityRef.FirstChild != null)
        {
            Console.WriteLine("EntityReference first child value: " + entityRef.FirstChild.NodeValue);
        }
        else
        {
            Console.WriteLine("Entity \"myEntity\" is not defined in the document DTD.");
        }

        // 4. Append the reference to the root <svg> element.
        doc.DocumentElement.AppendChild(entityRef);

        // 5. Save the modified SVG.
        doc.Save("output.svg");
    }
}
