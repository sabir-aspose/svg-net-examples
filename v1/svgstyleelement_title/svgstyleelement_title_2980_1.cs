using System;
using Aspose.Svg;
using Aspose.Svg.Builder;

class Program
{
    static void Main()
    {
        // 1. Create a new SVG document.
        var doc = new SVGDocument();

        // 2. Build a <style> element, give it a title and a simple rule.
        var styleBuilder = new SVGStyleElementBuilder()
                               .Title("Main stylesheet")          // set the title attribute
                               .Type("text/css")                  // optional: set the type attribute
                               .AddRule("rect", rule =>           // add a CSS rule
                               {
                                   rule.AddProperty("fill", "steelblue");
                               });

        // 3. Append the built style element to the root <svg>.
        doc.RootElement.AppendChild(styleBuilder.Build());

        // 4. Retrieve the style element back from the DOM.
        var styleElement = (SVGStyleElement)doc.RootElement.GetElementsByTagName("style")[0];

        // 5. Read the title attribute via the property.
        Console.WriteLine($"Style title: {styleElement.Title}");

        // 6. Change the title at runtime.
        styleElement.Title = "Updated stylesheet title";
        Console.WriteLine($"New title: {styleElement.Title}");

        // (Optional) Save the SVG to verify the attribute is written.
        doc.Save("output.svg");
    }
}
