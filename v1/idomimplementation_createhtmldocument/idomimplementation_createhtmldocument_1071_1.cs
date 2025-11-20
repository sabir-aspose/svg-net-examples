using System;
using Aspose.Svg;
using Aspose.Svg.Dom;

class Program
{
    static void Main()
    {
        // 1. Obtain a DOMImplementation object.
        //    Aspose.SVG provides a concrete implementation called DOMImplementation.
        IDOMImplementation domImpl = new DOMImplementation();

        // 2. Create a new HTML document with a title.
        Document htmlDoc = domImpl.CreateHTMLDocument("Hello Aspose.SVG");

        // 3. Add a simple paragraph to the body.
        Element p = htmlDoc.CreateElement("p");
        p.TextContent = "This document was created with IDOMImplementation.CreateHTMLDocument.";
        htmlDoc.Body.AppendChild(p);

        // 4. Serialize the document to a string (or to a file).
        string html = htmlDoc.OuterHtml;   // OuterHtml is the whole HTML markup.
        Console.WriteLine(html);
    }
}
