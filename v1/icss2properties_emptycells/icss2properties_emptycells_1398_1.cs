using System;
using Aspose.Svg;
using Aspose.Svg.Dom;
using Aspose.Svg.Dom.Css;   // ICSS2Properties lives here

class Program
{
    static void Main()
    {
        // Load an existing SVG (or create a new one)
        var doc = new SVGDocument("table.svg");   // assume the file contains a <table> element

        // Find the first <td> element (any element that can have a style)
        var td = doc.RootElement.GetElementsByTagName("td")[0] as SVGElement;
        if (td == null) return;

        // The Style object implements ICSS2Properties
        var css = td.Style as ICSS2Properties;
        if (css != null)
        {
            // Hide empty cells for this element
            css.EmptyCells = "hide";
        }

        // Save the modified SVG
        doc.Save("table_modified.svg");
    }
}
