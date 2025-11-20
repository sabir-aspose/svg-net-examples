using System;
using Aspose.Svg;
using Aspose.Svg.Dom;

class Program
{
    static void Main()
    {
        // 1. Create an empty SVG document
        Document doc = new Document();

        // 2. Create a <circle> element
        Element circle = doc.CreateElement("circle");

        // 3. Create and attach attributes (cx, cy, r, fill)
        Attr cx = doc.CreateAttribute("cx");
        cx.Value = "50";
        circle.Attributes.SetNamedItem(cx);

        Attr cy = doc.CreateAttribute("cy");
        cy.Value = "50";
        circle.Attributes.SetNamedItem(cy);

        Attr r = doc.CreateAttribute("r");
        r.Value = "40";
        circle.Attributes.SetNamedItem(r);

        Attr fill = doc.CreateAttribute("fill");
        fill.Value = "orange";
        circle.Attributes.SetNamedItem(fill);

        // 4. Insert the new element as the first child of the document
        //    (InsertBefore with a null reference inserts at the end)
        doc.InsertBefore(circle, null);

        // 5. Save the SVG to a file – you will see the generated <circle>
        doc.Save("generated.svg");

        Console.WriteLine("SVG file created with a <circle> element.");
    }
}
