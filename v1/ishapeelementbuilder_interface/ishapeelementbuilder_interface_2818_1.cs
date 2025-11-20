using System;
using System.Collections.Generic;
using Aspose.Svg;
using Aspose.Svg.Builder;

namespace ShapeBuilderDemo
{
    // Simple implementation of IShapeElementBuilder that builds a <rect> element.
    class RectangleBuilder : IShapeElementBuilder
    {
        // The list of configuration actions (attribute setters, style changes, …)
        public IList<Action<SVGElement>> Configurations { get; } =
            new List<Action<SVGElement>>();

        // Build the element, apply all configurations and return it.
        public SVGElement BuildElement(Document doc)
        {
            // Create a generic <rect> element.
            SVGElement rect = doc.CreateElement("rect");

            // Apply every configuration action that the user added.
            foreach (var cfg in Configurations)
                cfg(rect);

            return rect;
        }
    }

    class Program
    {
        static void Main()
        {
            // 1. Create an empty SVG document.
            Document svgDoc = new Document();

            // 2. Instantiate the rectangle builder.
            IShapeElementBuilder rectBuilder = new RectangleBuilder();

            // 3. Add configuration actions – these set the required attributes.
            rectBuilder.Configurations.Add(e => e.SetAttribute("x", "20"));
            rectBuilder.Configurations.Add(e => e.SetAttribute("y", "30"));
            rectBuilder.Configurations.Add(e => e.SetAttribute("width", "150"));
            rectBuilder.Configurations.Add(e => e.SetAttribute("height", "80"));
            rectBuilder.Configurations.Add(e => e.SetAttribute("fill", "steelblue"));

            // 4. Build the <rect> element and attach it to the document root.
            SVGElement rect = rectBuilder.BuildElement(svgDoc);
            svgDoc.Root.AppendChild(rect);

            // 5. Save the result.
            svgDoc.Save("rectangle.svg");
        }
    }
}
