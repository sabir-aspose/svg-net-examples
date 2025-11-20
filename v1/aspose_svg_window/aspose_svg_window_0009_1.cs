using System;
using Aspose.Svg;
using Aspose.Svg.Window;   // window‑related interfaces
using Aspose.Svg.Dom;      // Document class

class Program
{
    static void Main()
    {
        // 1. Load an SVG document (replace with your own file path)
        var doc = new Document("sample.svg");

        // 2. The Document implements IWindow – obtain the window interface
        IWindow win = doc as IWindow;
        if (win == null)
        {
            Console.WriteLine("Document does not expose IWindow.");
            return;
        }

        // 3. Access window‑related members
        Console.WriteLine($"Window proxy: {win.Window}");
        Console.WriteLine($"Self proxy   : {win.Self}");

        // FrameElement is null for a top‑level document
        Console.WriteLine($"Frame element: {(win.FrameElement == null ? "none" : win.FrameElement.TagName)}");

        // 4. (Optional) Use MediaQueryList to inspect the associated document
        var mq = new MediaQueryList();
        Console.WriteLine($"MediaQueryList.Document is same as loaded doc: {ReferenceEquals(mq.Document, doc)}");
    }
}
