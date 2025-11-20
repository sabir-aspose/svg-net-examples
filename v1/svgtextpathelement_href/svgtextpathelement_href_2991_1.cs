using System;
using Aspose.Svg;
using Aspose.Svg.Dom;

// Load an existing SVG that contains a <textPath> element
SVGDocument doc = new SVGDocument("sample.svg");

// Find the <textPath> element (e.g., by its id attribute)
SVGElement element = doc.GetElementById("myTextPath");

// Cast to the specific type
if (element is SVGTextPathElement textPath)
{
    // Retrieve the xlink:href value
    SVGAnimatedString href = textPath.Href;

    // The SVGAnimatedString holds the actual string in its BaseVal.
    // Here we simply print the object – its ToString() gives the current value.
    Console.WriteLine($"textPath references: {href}");
}
else
{
    Console.WriteLine("Element with id 'myTextPath' is not a <textPath>.");
}
