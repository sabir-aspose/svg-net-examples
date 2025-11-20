using System;
using Aspose.Svg;
using Aspose.Svg.Dom;

class Program
{
    static void Main()
    {
        // Load an SVG file that contains an entity reference.
        // (Any SVG that has an <!ENTITY …> declaration will create an Entity node.)
        var doc = new SvgDocument("sample.svg");

        // Walk through the top‑level children and look for Entity nodes.
        foreach (Node child in doc.ChildNodes)
        {
            // The NodeType property tells us the concrete type.
            // Entity nodes have a specific NodeType (ushort) defined by the library.
            if (child is Entity entity)               // safe cast – only true for Entity nodes
            {
                // NodeName returns the literal name of the node, e.g. "entity".
                Console.WriteLine($"Found an Entity node – NodeName = '{entity.NodeName}'");
            }
        }
    }
}
