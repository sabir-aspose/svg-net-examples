using System;
using Aspose.Svg;
using Aspose.Svg.Dom;

class Program
{
    static void Main()
    {
        // 1. Create an empty SVG document.
        //    Document implements DOMObject, so it can be used wherever a DOMObject is expected.
        Document svgDoc = new Document();

        // 2. Cast the document to DOMObject to access GetPlatformType().
        DOMObject domObj = (DOMObject)svgDoc;

        // 3. Retrieve the ECMAScript object type name.
        string platformType = domObj.GetPlatformType();

        // 4. Output the result.
        Console.WriteLine($"DOMObject platform type: {platformType}");
    }
}
