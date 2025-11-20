using System;
using Aspose.Svg;
using Aspose.Svg.Dom.Css;   // IMediaList lives in this namespace

class Program
{
    static void Main()
    {
        // Create an empty SVG document (no file needed for the demo)
        var doc = new SvgDocument();

        // Obtain a media list – for the purpose of the example we use the
        // Media property of a <style> element (it returns IMediaList).
        var style = new Aspose.Svg.Dom.Svg.SvgStyleElement(doc);
        doc.RootElement.AppendChild(style);
        IMediaList mediaList = style.Media;

        // Populate the list
        mediaList.AppendMedium("screen");
        mediaList.AppendMedium("print");

        // ----- Using the Item indexer -----
        string first  = mediaList[0];   // "screen"
        string second = mediaList[1];   // "print"
        string none   = mediaList[5];   // null – index out of range

        Console.WriteLine($"0: {first}");
        Console.WriteLine($"1: {second}");
        Console.WriteLine($"5: {(none ?? "null")}");
    }
}
