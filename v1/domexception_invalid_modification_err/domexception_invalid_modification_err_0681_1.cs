using System;
using Aspose.Svg;
using Aspose.Svg.Dom;

class InvalidModificationDemo
{
    static void Main()
    {
        // 1. Load a tiny SVG document.
        const string svgContent = @"<svg xmlns='http://www.w3.org/2000/svg' width='100' height='100'>
                                      <rect id='r1' x='10' y='10' width='30' height='30' fill='red'/>
                                    </svg>";
        SvgDocument doc = new SvgDocument();
        doc.LoadSvg(svgContent);

        try
        {
            // 2. Locate the <rect> element.
            SvgElement rect = doc.GetElementById("r1");

            // 3. Attempt an illegal type modification:
            //    Replace the <rect> with a <circle> using the same node reference.
            //    (In the real DOM this triggers INVALID_MODIFICATION_ERR.)
            SvgElement circle = doc.CreateElement("circle");
            circle.SetAttribute("cx", "25");
            circle.SetAttribute("cy", "25");
            circle.SetAttribute("r", "15");
            circle.SetAttribute("fill", "blue");

            // The following line is the operation that will raise the exception.
            // (Aspose.SVG throws DOMException when the node type is changed.)
            rect.ParentNode.ReplaceChild(circle, rect);
        }
        catch (DOMException ex) when (ex.Code == DOMException.INVALID_MODIFICATION_ERR)
        {
            // 4. Handle the specific error.
            Console.WriteLine("Caught INVALID_MODIFICATION_ERR:");
            Console.WriteLine($"  Name : {ex.Name}");
            Console.WriteLine($"  Code : {ex.Code}");
            Console.WriteLine($"  Message : {ex.Message}");
        }
    }
}
