using System;
using Aspose.Svg;                     // Core namespace
using Aspose.Svg.Dom;                 // DOM classes
using Aspose.Svg.Dom.Css;             // ICSS2Properties

class Program
{
    static void Main()
    {
        // Load an existing SVG file (or create a new one)
        var doc = new SvgDocument("input.svg");

        // Get the first <text> element – any element that supports style works
        var textElement = doc.RootElement.GetElementsByTagName("text")[0] as SvgElement;

        // The Style property implements ICSS2Properties, so we can set SpeakHeader
        var style = textElement.Style as ICSS2Properties;
        style.SpeakHeader = "Chapter 1 – Introduction";

        // Save the modified SVG
        doc.Save("output.svg");
        Console.WriteLine("SpeakHeader applied and SVG saved.");
    }
}
