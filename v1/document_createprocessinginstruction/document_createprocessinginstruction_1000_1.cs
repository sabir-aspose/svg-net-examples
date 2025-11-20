using System;
using Aspose.Svg;
using Aspose.Svg.Dom;

class Program
{
    static void Main()
    {
        // 1. Create a new empty SVG document.
        Document svgDoc = new Document();

        // 2. Create the root <svg> element and insert it into the document.
        //    (InsertBefore is documented, so we use it to place the root after the PI.)
        Element root = svgDoc.CreateElement("svg");
        svgDoc.InsertBefore(root, null);   // null means “append at the end”

        // 3. Create a processing instruction that points to an external CSS file.
        //    target = "xml-stylesheet"
        //    data   = "type=\"text/css\" href=\"style.css\""
        ProcessingInstruction pi = svgDoc.CreateProcessingInstruction(
                                        "xml-stylesheet",
                                        "type=\"text/css\" href=\"style.css\"");

        // 4. Insert the PI **before** the root <svg> element.
        svgDoc.InsertBefore(pi, root);

        // 5. Save the SVG to a file (optional – shows the result).
        svgDoc.Save("output.svg");
    }
}
