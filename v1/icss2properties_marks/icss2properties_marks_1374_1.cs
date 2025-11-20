using System;
using Aspose.Svg;
using Aspose.Svg.Dom;
using Aspose.Svg.Dom.Css;          // contains ICSS2Properties

class Program
{
    static void Main()
    {
        // 1. Load an existing SVG file (or create a new one)
        SvgDocument doc = new SvgDocument();
        doc.Load("input.svg");

        // 2. Find the first <text> element – any element that can have a style works
        SvgText textElement = doc.RootElement.GetElementsByTagName("text")[0] as SvgText;

        // 3. The Style object of the element implements ICSS2Properties
        ICSS2Properties css = textElement.Style as ICSS2Properties;

        // 4. Read the current marks value (if any)
        Console.WriteLine("Current marks: " + css?.Marks);

        // 5. Set the marks property to "marks"
        if (css != null)
        {
            css.Marks = "marks";          // ← this is the API we are demonstrating
        }

        // 6. Save the modified SVG
        doc.Save("output.svg");
    }
}
