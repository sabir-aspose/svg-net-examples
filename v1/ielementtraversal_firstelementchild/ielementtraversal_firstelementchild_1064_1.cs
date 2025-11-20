using System;
using Aspose.Svg;
using Aspose.Svg.Dom;
using Aspose.Svg.Dom.Traversal;

class Program
{
    static void Main()
    {
        // Load an SVG file – the Document object implements IParentNode/IElementTraversal
        Document svgDoc = new Document("sample.svg");

        // 1️⃣ Get the first top‑level element of the document (normally the <svg> element)
        Element rootElement = svgDoc.FirstElementChild;

        if (rootElement == null)
        {
            Console.WriteLine("The document does not contain any element nodes.");
            return;
        }

        // 2️⃣ Cast the element to IElementTraversal to use the traversal API
        IElementTraversal traversal = (IElementTraversal)rootElement;

        // 3️⃣ Retrieve the first child element of the root element
        Element firstChild = traversal.FirstElementChild;

        if (firstChild != null)
        {
            Console.WriteLine("The root element has a child element.");
            // You can now work with 'firstChild' (e.g., inspect its attributes, modify it, etc.)
        }
        else
        {
            Console.WriteLine("The root element has no child elements.");
        }
    }
}
