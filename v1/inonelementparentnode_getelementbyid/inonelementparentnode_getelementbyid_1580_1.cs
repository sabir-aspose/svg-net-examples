using Aspose.Svg;
using Aspose.Svg.Dom;

class Program
{
    static void Main()
    {
        // 1. Load an SVG document (the loading API is part of Aspose.SVG, not shown here).
        //    Assume `doc` is an instance of SvgDocument that implements INonElementParentNode.
        SvgDocument doc = new SvgDocument();
        doc.Load("sample.svg");               // <-- loading method is part of the library

        // 2. Retrieve the element whose id is "myRect"
        Element rect = ((INonElementParentNode)doc).GetElementById("myRect");

        if (rect != null)
        {
            // 3. Read an attribute of the found element – e.g. its fill colour
            string fill = rect.GetAttribute("fill");
            System.Console.WriteLine($"Rectangle fill = {fill}");

            // 4. (optional) modify the attribute
            rect.SetAttribute("fill", "green");
        }

        // 5. Save the modified SVG back to a file
        doc.Save("sample_modified.svg");
    }
}
