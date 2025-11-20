using Aspose.Svg;
using Aspose.Svg.Builder;

class Program
{
    static void Main()
    {
        // 1. Create a new <feMergeNode> builder – the element is empty at this point.
        var mergeNodeBuilder = new SVGFEMergeNodeElementBuilder();

        // 2. (Optional) Attach a small script to the node.
        //    The AddScript method accepts a string that will be placed inside a <script> child.
        mergeNodeBuilder.AddScript("/* no‑op script – just for demonstration */");

        // 3. The builder can now be added to an <feMerge> element (not shown here,
        //    because only the constructor and AddScript are documented in the provided context).
        //    Example usage inside a full filter would look like:
        //        var mergeBuilder = new SVGFEmergeElementBuilder();
        //        mergeBuilder.AddChild(mergeNodeBuilder);
        //        filterBuilder.AddChild(mergeBuilder);
        //
        //    The above calls are typical for the Aspose.SVG builder pattern,
        //    but they are not listed in the supplied documentation.

        // 4. (Optional) Save the SVG document if you have attached the node to a filter.
        //    Here we just demonstrate that the builder can be instantiated without error.
        System.Console.WriteLine("SVGFEMergeNodeElementBuilder created successfully.");
    }
}
