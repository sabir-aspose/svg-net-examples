using System;
using Aspose.Svg;
using Aspose.Svg.Builder;

class Program
{
    static void Main()
    {
        // 1. Create a new empty SVG document.
        using (var document = new SvgDocument())
        {
            // 2. Get a builder for the root <svg> element.
            //    The concrete builder implements IStructuralElementBuilder.
            var rootBuilder = document.CreateElementBuilder<SvgElement>();

            // 3. Verify that the builder is a structural‑element builder.
            if (rootBuilder is IStructuralElementBuilder)
            {
                Console.WriteLine("Root builder is a structural element builder.");
            }

            // 4. Cast to ICompositeElementBuilder (inherits IStructuralElementBuilder)
            //    to add child elements.
            var compositeRoot = (ICompositeElementBuilder)rootBuilder;

            // Create a <g> (group) element.
            var groupBuilder = compositeRoot.AddChild<SvgGroupElement>();
            groupBuilder.SetAttribute("id", "myGroup");

            // Inside the group, add a rectangle.
            var rectBuilder = groupBuilder.AddChild<SvgRectElement>();
            rectBuilder
                .SetAttribute("x", "10")
                .SetAttribute("y", "20")
                .SetAttribute("width", "100")
                .SetAttribute("height", "50")
                .SetAttribute("fill", "steelblue");

            // 5. Save the SVG to disk.
            document.Save("output.svg");
        }
    }
}
