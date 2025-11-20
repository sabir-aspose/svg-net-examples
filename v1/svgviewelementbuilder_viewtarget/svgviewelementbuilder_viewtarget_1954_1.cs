using Aspose.Svg;
using Aspose.Svg.Builder;

class Program
{
    static void Main()
    {
        // 1. Create an empty SVG document
        Document svgDoc = new Document();

        // 2. Build a <view> element that targets two existing elements
        //    (e.g. a <rect id="r1"> and a <circle id="c1"> that you will add later)
        SVGViewElement view = new SVGViewElementBuilder()
                                  .ViewTarget("r1", "c1")               // <-- sets viewTarget
                                  .Attribute("viewBox", "0 0 200 200") // optional other attributes
                                  .BuildElement(svgDoc);                // creates the element

        // 3. Insert the view into the document (root element is always present)
        svgDoc.RootElement.AppendChild(view);

        // 4. Save the SVG file
        svgDoc.Save("output.svg");
    }
}
