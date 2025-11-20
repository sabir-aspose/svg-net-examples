using Aspose.Svg;
using Aspose.Svg.Dom;
using Aspose.Svg.Dom.Traversal;

class TreeWalkerDemo
{
    static void Main()
    {
        // Load an SVG document.
        SvgDocument doc = new SvgDocument("sample.svg");

        // The root element of the SVG (the <svg> node).
        Node root = doc.RootElement;

        // Create a TreeWalker that sees every node (whatToShow = ShowAll, no filter).
        // The exact overload may differ – the important part is that we obtain an ITreeWalker.
        ITreeWalker walker = doc.CreateTreeWalker(root, NodeFilter.ShowAll, null);

        // -------------------------------------------------
        // 1. Move to the first visible child of <svg>.
        Node child = walker.FirstChild();          // e.g. a <g> or <path>
        System.Console.WriteLine($"First child: {child?.NodeName}");

        // 2. Now move back to the parent (the <svg> element) using ParentNode().
        Node parent = walker.ParentNode();         // returns the <svg> node again
        System.Console.WriteLine($"Returned to parent: {parent?.NodeName}");

        // 3. If we call ParentNode() once more we are already at the root,
        //    so the method returns null and the position does not change.
        Node noParent = walker.ParentNode();       
        System.Console.WriteLine($"No further parent: {(noParent == null ? "null" : noParent.NodeName)}");
    }
}
