using System;
using Aspose.Svg;               // Core SVG API
using Aspose.Svg.Dom;           // DOM classes (SVGDocument, Entity, etc.)

class Program
{
    static void Main()
    {
        // Load an SVG file that references an external DTD with entities
        var svgPath = "sample.svg";
        var document = new SVGDocument(svgPath);

        // The document type (<!DOCTYPE …>) may contain a collection of entities
        var docType = document.Doctype;
        if (docType?.Entities?.Length > 0)
        {
            // Take the first entity (for demo purposes)
            Entity entity = docType.Entities[0];

            // XmlEncoding is non‑null only for external parsed entities
            string xmlEncoding = entity.XmlEncoding;

            Console.WriteLine($"Entity name   : {entity.NodeName}");
            Console.WriteLine($"XmlEncoding   : {xmlEncoding ?? "null"}");
        }
        else
        {
            Console.WriteLine("No external parsed entities are present in the SVG.");
        }
    }
}
