using System;
using Aspose.Svg;
using Aspose.Svg.Dom;

class Program
{
    static void Main()
    {
        // Load a simple SVG document (replace with your own file if needed)
        var doc = new SvgDocument("sample.svg");

        // The qualified name we are looking for: <svg:path>
        // Namespace URI for SVG is "http://www.w3.org/2000/svg"
        var targetName = new QualifiedName("http://www.w3.org/2000/svg", "path");

        // Iterate over all elements in the document
        foreach (Element elem in doc.GetElementsByTagName("*"))
        {
            // Each element has a QualifiedName property (inherited from Node)
            QualifiedName elemName = elem.QualifiedName;

            // Use QualifiedName.Equals to test for equality
            if (elemName.Equals(targetName))
            {
                Console.WriteLine($"Found a <path> element with id='{elem.GetAttribute("id")}'.");
                // Example of using another property – the prefix (optional)
                Console.WriteLine($"  Prefix: '{elemName.Prefix}'");
            }
        }
    }
}
