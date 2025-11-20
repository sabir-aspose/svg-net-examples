using System;
using Aspose.Svg;                 // Core namespace
using Aspose.Svg.Dom;             // DOM classes (SvgDocument, DocumentType, Entity)

class Program
{
    static void Main()
    {
        // 1. Load an SVG document from disk.
        var svgPath = "sample.svg";
        SvgDocument doc = new SvgDocument(svgPath);

        // 2. The document type (<!DOCTYPE …>) may contain entity declarations.
        //    If there is no DOCTYPE the property is null.
        DocumentType docType = doc.Doctype;
        if (docType == null)
        {
            Console.WriteLine("No DOCTYPE – no entities to inspect.");
            return;
        }

        // 3. Iterate over the entities defined in the DOCTYPE.
        //    The Entities collection is part of the standard DOM; each entry is an Entity.
        foreach (Entity entity in docType.Entities)
        {
            // 4. Read the system identifier.
            string sysId = entity.SystemId;   // <-- the property we are interested in

            Console.WriteLine($"Entity name: {entity.NodeName}");
            Console.WriteLine($"  SystemId: {(sysId ?? "<none>")}");
        }
    }
}
