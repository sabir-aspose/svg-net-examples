using System;
using Aspose.Svg;
using Aspose.Svg.Dom;
using Aspose.Svg.Dom.Svg;

class DeleteDataDemo
{
    static void Main()
    {
        // 1. Load an SVG document (inline SVG for the demo)
        string svgXml = @"<svg xmlns='http://www.w3.org/2000/svg' width='200' height='50'>
                            <text id='msg' x='10' y='30'>Hello Aspose.SVG!</text>
                          </svg>";
        using (SvgDocument doc = new SvgDocument())
        {
            doc.LoadSvg(svgXml);

            // 2. Locate the <text> element (inherits from CharacterData)
            SvgTextElement textNode = (SvgTextElement)doc.GetElementById("msg");

            // 3. Show the original text
            Console.WriteLine("Original: " + textNode.Data);   // Hello Aspose.SVG!

            // 4. Delete the word "Aspose."
            //    "Hello " = 6 characters, offset = 6, count = 7 (including the space after the dot)
            textNode.DeleteData(offset: 6, count: 7);

            // 5. Verify the result
            Console.WriteLine("After DeleteData: " + textNode.Data); // Hello SVG!

            // 6. (Optional) Save the modified SVG
            doc.Save("modified.svg");
        }
    }
}
