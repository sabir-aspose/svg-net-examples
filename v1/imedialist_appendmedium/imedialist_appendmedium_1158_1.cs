using System;
using Aspose.Svg;
using Aspose.Svg.Dom;
using Aspose.Svg.Dom.Css;

class Program
{
    static void Main()
    {
        // Load a simple SVG document (could be an empty one)
        var doc = new SVGDocument();
        var root = doc.RootElement;

        // Create a <style> element with an initial media list: "screen"
        var style = doc.CreateElement("style");
        style.SetAttribute("media", "screen");
        root.AppendChild(style);

        // Obtain the IMediaList that backs the "media" attribute
        // The Media attribute is exposed as a CSSMediaRule; we can get its MediaList via the CssStyleSheet.
        var cssStyleSheet = style.GetStyleSheet();               // returns CssStyleSheet
        var mediaList = cssStyleSheet.Media;                     // IMediaList

        Console.WriteLine("Original media list: " + mediaList.MediaText);
        // Output: screen

        // Append a new medium – "print". If "print" already existed it would be moved to the end.
        mediaList.AppendMedium("print");

        Console.WriteLine("After AppendMedium(\"print\"):");
        Console.WriteLine("MediaText : " + mediaList.MediaText); // "screen, print"
        Console.WriteLine("Length    : " + mediaList.Length);    // 2
        Console.WriteLine("Item[0]   : " + mediaList[0]);        // "screen"
        Console.WriteLine("Item[1]   : " + mediaList[1]);        // "print"
    }
}
