using Aspose.Svg;                 // SVG document handling
using Aspose.Svg.Builder;         // MaskBuilder and RepeatStyle

class Program
{
    static void Main()
    {
        // 1. Create an empty SVG document
        var doc = new SvgDocument();

        // 2. Build a mask and set its repeat style to “repeat only horizontally”
        var maskBuilder = new MaskBuilder()
            .RepeatStyle(RepeatStyle.RepeatX);   // ← use the enum here

        // 3. Add the mask to the document (the builder returns the mask node)
        doc.RootNode.AppendChild(maskBuilder.Build());

        // 4. Save the SVG – you will see the mask element with repeat‑style="repeat-x"
        doc.Save("mask-with-repeat-x.svg");
    }
}
