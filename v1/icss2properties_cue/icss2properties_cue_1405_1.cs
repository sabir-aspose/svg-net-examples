using System;
using Aspose.Svg;
using Aspose.Svg.Dom;
using Aspose.Svg.Dom.Css;   // contains ICSS2Properties

class Program
{
    static void Main()
    {
        // 1. Load an SVG document (or create a new one)
        SvgDocument doc = new SvgDocument();
        doc.LoadSvg("sample.svg");               // existing file – replace with your path

        // 2. Get the first <text> element (any element that has a style)
        SvgElement textElem = doc.RootElement.GetElementsByTagName("text")[0];

        // 3. The Style property implements ICSS2Properties
        ICSS2Properties cssProps = textElem.Style;

        // 4. Read the current cue value (if any)
        Console.WriteLine("Current cue: " + cssProps.Cue);

        // 5. Set a new cue – this will be written to the element's style attribute
        cssProps.Cue = "url('ding.wav')";

        // 6. Save the modified SVG
        doc.Save("sample_modified.svg");
        Console.WriteLine("Cue property updated and SVG saved.");
    }
}
