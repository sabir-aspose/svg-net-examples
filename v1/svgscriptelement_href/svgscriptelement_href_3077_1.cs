using System;
using Aspose.Svg;
using Aspose.Svg.Builder;

class Program
{
    static void Main()
    {
        // 1. Create a new empty SVG document
        var doc = new SVGDocument();

        // 2. Build a <script> element that references an external file
        var scriptBuilder = new SVGScriptElementBuilder()
                                .Href("https://example.com/myScript.js")   // set xlink:href
                                .Type("application/ecmascript");           // optional, set MIME type

        // 3. Append the built element to the root <svg>
        doc.RootElement.AppendChild(scriptBuilder.Build());

        // 4. Retrieve the script element back from the DOM
        var scriptElem = (SVGScriptElement)doc.RootElement.GetElementsByTagName("script")[0];

        // 5. Read the href value (the URL of the external script)
        string externalUrl = scriptElem.Href.BaseVal;   // or .AnimVal if animated
        Console.WriteLine($"Script source URL: {externalUrl}");
    }
}
