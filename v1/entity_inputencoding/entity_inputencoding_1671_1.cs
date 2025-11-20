using System;
using Aspose.Svg;
using Aspose.Svg.Dom;

class Program
{
    static void Main()
    {
        // Load an SVG document that may contain external entities.
        SvgDocument doc = new SvgDocument("sample.svg");

        // Iterate over the direct children of the document.
        foreach (Node child in doc.ChildNodes)
        {
            // Check whether the node is an Entity.
            if (child is Entity entity)
            {
                // Entity.NodeName is the entity's name (see “Entity.NodeName” in the docs).
                string name = entity.NodeName;

                // InputEncoding is null for internal entities or when unknown.
                string encoding = entity.InputEncoding ?? "unknown";

                Console.WriteLine($"Entity '{name}' was parsed with encoding: {encoding}");
            }
        }
    }
}
