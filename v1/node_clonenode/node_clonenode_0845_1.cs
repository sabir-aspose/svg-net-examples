using System;
using Aspose.Svg;
using Aspose.Svg.Dom;

class Program
{
    static void Main()
    {
        // Load an existing SVG file.
        var doc = new SvgDocument("sample.svg");

        // Assume the first child of the root element is the node we want to duplicate.
        // (In a real scenario you would locate the node you need.)
        Node originalNode = doc.RootElement.FirstChild;

        // -------------------------------------------------
        // 1. Clone the node together with its whole subtree.
        // -------------------------------------------------
        Node clonedNode = originalNode.CloneNode(true);   // deep copy

        // -------------------------------------------------
        // 2. Insert the cloned node back into the document.
        //    Here we simply append it as the last child of the root.
        // -------------------------------------------------
        doc.RootElement.AppendChild(clonedNode);

        // Save the modified SVG.
        doc.Save("sample_modified.svg");
    }
}
