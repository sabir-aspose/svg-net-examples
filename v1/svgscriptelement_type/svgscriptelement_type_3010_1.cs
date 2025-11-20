using System;
using Aspose.Svg;
using Aspose.Svg.Builder;

class Program
{
    static void Main()
    {
        // 1️⃣ Create a new SVG document
        var svgDoc = new SVGDocument();

        // 2️⃣ Build a <script> element and set its 'type' attribute
        var scriptBuilder = new SVGScriptElementBuilder()
                                .Type("text/javascript")   // <-- sets the attribute
                                .Href("myScript.js");       // optional: external script file

        // The builder returns the concrete SVGScriptElement instance
        SVGScriptElement scriptElement = scriptBuilder.Build();

        // Add the script element to the root <svg> node
        svgDoc.RootElement.AppendChild(scriptElement);

        // 3️⃣ Access the Type property directly
        Console.WriteLine($"Initial type: {scriptElement.Type}");

        // Change the scripting language at runtime
        scriptElement.Type = "application/ecmascript";
        Console.WriteLine($"Updated type: {scriptElement.Type}");

        // (optional) Save the SVG file
        svgDoc.Save("output.svg");
    }
}
