using System;
using Aspose.Svg;
using Aspose.Svg.Dom;

class Program
{
    static void Main()
    {
        // Load an SVG file that contains a DOCTYPE with external entities.
        // (Replace the path with a real file that has such an entity.)
        var document = new Document("sample-with-entity.svg");

        // The document’s DOCTYPE may expose a collection of entities.
        // Here we obtain an entity by name – adjust the name to one that exists
        // in your SVG’s DTD (e.g. "ext").
        Entity extEntity = document.Doctype?.Entities?["ext"];

        if (extEntity != null)
        {
            // XmlVersion is non‑null only for external parsed entities.
            string xmlVersion = extEntity.XmlVersion;

            Console.WriteLine($"Entity name : {extEntity.Name}");
            Console.WriteLine($"XML version : {xmlVersion ?? "null (not an external parsed entity)"}");
        }
        else
        {
            Console.WriteLine("The requested entity was not found in the document.");
        }
    }
}
