using System;
using Aspose.Svg;
using Aspose.Svg.Builder;          // PaintBuilder lives here
using Aspose.Svg.Dom;              // basic DOM classes

class PaintNoneDemo
{
    static void Main()
    {
        // 1. Create an empty SVG document
        var doc = new SVGDocument();

        // 2. Add a rectangle (200×100) to the document
        var rect = doc.CreateElement("rect");
        rect.SetAttribute("x", "10");
        rect.SetAttribute("y", "10");
        rect.SetAttribute("width", "200");
        rect.SetAttribute("height", "100");

        // 3. Use PaintBuilder.None() → “none” and assign it to the fill attribute
        string noFill = new PaintBuilder()
                            .None()          // set paint to 'none'
                            .Build();        // get the string value

        rect.SetAttribute("fill", noFill);   // rectangle will not be filled
        rect.SetAttribute("stroke", "black"); // but we still give it a stroke

        // 4. Append the rectangle to the SVG root
        doc.RootElement.AppendChild(rect);

        // 5. Save the SVG (or render it, etc.)
        doc.Save("rectangle_no_fill.svg");
        Console.WriteLine("SVG saved – rectangle has fill='none'.");
    }
}
