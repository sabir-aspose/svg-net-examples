using Aspose.Svg;                 // core Aspose.SVG namespace
using Aspose.Svg.Dom;             // DOM classes (Document, SVGGElement, …)

class Program
{
    static void Main()
    {
        // 1. Create an empty SVG document
        Document doc = new Document();

        // 2. Build a <g> element and set a transform attribute
        SVGGElementBuilder groupBuilder = new SVGGElementBuilder();
        groupBuilder.Attribute("transform", "translate(50,50)");   // any valid SVG attribute
        SVGGElement group = groupBuilder.Build(doc);               // creates the <g> node

        // 3. Append the group to the root <svg> element
        doc.RootElement.AppendChild(group);

        // (optional) Inspect the group – e.g., number of children (currently 0)
        int childCount = group.ChildElementCount;   // 0

        // 4. Save the resulting SVG
        doc.Save("grouped.svg");
    }
}
